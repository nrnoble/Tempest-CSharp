# 2026-12-15 Enemy-Firing Statistical Reporting Correction

## A. Executive disposition

**COMPLETE**

The paired statistical aggregation now uses the gameplay seed pair as the
bootstrap resampling unit, calculates the mean of the selected paired
differences for each replicate, sorts bootstrap means before percentile
lookup, and reports explicit Variant B minus Variant A metadata.

No gameplay, firing telemetry, or original pilot observations were changed.

## B. Root cause

The original implementation resampled the 20 seed-level paired differences
with `Random(0x5EED)` and did use paired differences as the unit, but it passed
the unsorted bootstrap replicate array to the percentile helper. That helper
assumed an already ordered array, so its lower and upper percentile values were
not calculated from sorted bootstrap means.

The pilot's JSON was also produced with Variant A as 27.34375 Hz and Variant B
as 20 Hz, reversing the desired pilot orientation. It did not identify the
variant direction explicitly in the paired result metadata.

## C. Implementation

Changed only
[HeadlessPlayerMilestone4Tests.cs](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone4Tests.cs):

- Added `VariantAId`, `VariantBId`, and `DifferenceDirection` metadata.
- Added a shared paired-difference statistics result.
- Moved paired seed statistics into `CalculatePairedDifferenceStatistics`.
- Sorted bootstrap replicate means before 2.5% and 97.5% percentile lookup.
- Preserved arbitrary variant order while making every result direction explicit
  as `VariantB-Minus-VariantA`.
- Added zero-pair, single/all-zero, missing-denominator, positive, negative,
  reproducibility, and fixed-pilot fixture coverage.

No production gameplay or firing source was modified.

## D. Corrected results

Using 27.34375 Hz minus 20 Hz, 10,000 bootstrap replicates, seed `0x5EED`,
and linear interpolation over sorted replicate means:

### Tankers

- Mean: `+13.6225857476` percentage points
- Median: `+13.3928571429` percentage points
- Sample standard deviation: `10.2783543764` percentage points
- IQR: `13.1818181818` percentage points
- 95% bootstrap interval: `+9.2424044705` to `+18.0065566378`
  percentage points

### Spikers

- Mean: `+14.2583678791` percentage points
- Median: `+17.6470588235` percentage points
- Sample standard deviation: `24.6837659939` percentage points
- IQR: `23.7896807140` percentage points
- 95% bootstrap interval: `+3.4232825407` to `+24.5121210392`
  percentage points

### Level 1 Flippers

The original successful-shot totals were identical: 247 shots at 20 Hz and
247 shots at 27.34375 Hz. The retained eligible firing decisions were 2,284
and 2,729 respectively. This difference demonstrates that successful-shot
totals alone do not establish scheduler independence. Scheduler opportunities,
eligible decisions, random checks, projectile allocations, distributions, and
trajectories remain distinct measurements.

## E. Original data preservation

The immutable original pilot JSON remains at:

`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

It was not overwritten, deleted, regenerated, or used as input to gameplay
reruns. A separate corrected derived summary is at:

`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot-corrected-summary.json`

The corrected summary retains the original 20-seed manifest and explicitly
states that no gameplay simulations were rerun.

## F. Validation

- Focused statistical class:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~HeadlessPlayerMilestone4Tests" --blame-hang-timeout 5m --no-restore`
  - **PASS:** 18 passed, 0 failed, 0 skipped.
- Existing Headless aggregation classes:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~HeadlessPlayerMilestone3Tests|FullyQualifiedName~HeadlessPlayerMilestone4Tests|FullyQualifiedName~HeadlessPlayerMilestone5Tests" --blame-hang-timeout 5m --no-restore`
  - **PASS:** 44 passed, 0 failed, 0 skipped.
- Release build:
  `dotnet build TempestCSharp.slnx -c Release --no-restore`
  - **PASS:** 0 warnings, 0 errors.
- Diff check:
  `git diff --check`
  - **PASS:** no whitespace errors.

Final diff review confirmed the only task source/test change is
`HeadlessPlayerMilestone4Tests.cs`. The pre-existing `.gitignore` modification
and unrelated untracked files were preserved.

## G. Remaining limitations

The bootstrap intervals are descriptive seed-pair uncertainty estimates. They
do not establish arcade significance, C#/MAME equivalence, or a firing-cadence
selection. The corrected report does not increase the pilot sample.

## H. Next recommendation

Await Neal's review of the corrected reporting and derived summary before
any further experiment. The next only if authorized is a separately predeclared
pilot sensitivity study, not a rerun or expansion of this 20-pair sample.

## I. Repository status

- Production gameplay: unchanged.
- Firing telemetry: unchanged.
- Shared firing scheduler: unchanged.
- Accepted recordings and durable gameplay specifications: unchanged.
- Original pilot JSON: unchanged.
- Commit: not created.
- Push: not performed.
- Staging: not performed.

Paired prompt:
[2026-12-15-enemy-firing-statistical-reporting-correction-prompt.md](../Prompts/2026-12-15-enemy-firing-statistical-reporting-correction-prompt.md)

# 2026-12-15 Enemy-Firing Statistical Reporting Correction Formal Closeout

## A. Executive disposition

**COMPLETE**

The accepted statistical reporting correction is implemented and fresh
automated validation passed. Durable documentation records the correction,
preserves the original 80-run evidence, and keeps the pilot separate from
arcade-fidelity claims.

## B. Accepted correction

The bootstrap root cause was that replicate means were unsorted before the
percentile helper assumed ordered input. The implementation now resamples the
20 gameplay seed pairs with replacement, calculates a mean paired difference
for each replicate, sorts replicate means, and calculates the 2.5% and 97.5%
percentiles. Variant metadata and `VariantB-Minus-VariantA` direction are
explicit and preserve arbitrary variant order.

No production gameplay or firing source was changed.

## C. Corrected statistical results

Comparison: **27.34375 Hz minus 20 Hz**

### Tankers

- Mean paired difference: `+13.6225857476` percentage points
- Median: `+13.3928571429` percentage points
- Standard deviation: `10.2783543764` percentage points
- IQR: `13.1818181818` percentage points
- Corrected 95% bootstrap interval: `+9.2424044705` to
  `+18.0065566378` percentage points

### Spikers

- Mean paired difference: `+14.2583678791` percentage points
- Median: `+17.6470588235` percentage points
- Standard deviation: `24.6837659939` percentage points
- IQR: `23.7896807140` percentage points
- Corrected 95% bootstrap interval: `+3.4232825407` to
  `+24.5121210392` percentage points

### Level 1 Flippers

The original successful-shot totals were identical at 247 shots at 20 Hz and
247 shots at 27.34375 Hz. The recorded post-delay eligible decisions were
2,284 and 2,729, respectively. Equal success totals do not establish that
ordinary Flippers bypass or are independent of the shared firing-opportunity
phase. Opportunity scheduling, random checks, projectile allocation,
trajectories, distributions, and successful shots remain distinct.

## D. Fresh validation

- Statistical correction tests:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~HeadlessPlayerMilestone4Tests" --blame-hang-timeout 5m --no-restore`
  - PASS: 18 passed, 0 failed, 0 skipped.
- Relevant aggregation tests:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~HeadlessPlayerMilestone3Tests|FullyQualifiedName~HeadlessPlayerMilestone4Tests|FullyQualifiedName~HeadlessPlayerMilestone5Tests" --blame-hang-timeout 5m --no-restore`
  - PASS: 44 passed, 0 failed, 0 skipped.
- Release build:
  `dotnet build TempestCSharp.slnx -c Release --no-restore`
  - PASS: 0 warnings, 0 errors.
- Repository whitespace check:
  `git diff --check`
  - PASS: no whitespace errors.

No interactive game, MAME process, or additional gameplay simulation was run.

## E. Data preservation

The immutable original pilot JSON remains at:
`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

The corrected derived summary remains at:
`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot-corrected-summary.json`

Neither file was overwritten, deleted, or regenerated. No transient
session-state file was staged.

## F. Documentation

Updated:

- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Preserved the original pilot, consistency-audit, and reporting-correction
prompts/reports as historical evidence. Added this closeout report and saved
this formal-closeout prompt under `AI-Logs/Prompts/`.

## G. Git closeout

- Starting HEAD: `f4dd07dd33c25ab7dff388e3f096753389a9b709`
- Branch: `master`
- Remote/upstream: `origin/master` on `origin`
- Primary accepted-implementation commit:
  `268e51bfd06b53e1bd90dda69cf7f9603584e51a`
- Push confirmation: `git push origin master` succeeded:
  `f4dd07d..268e51b master -> master`
- Committed file inventory: the 12 authorized statistical correction,
  documentation, prompt, and report files listed in the staged review.

Pre-existing `.gitignore`, `.cursor/`, screenshots, TestResults,
protected TEMP/UserData material, unrelated AI logs, and session-state files
remain outside the accepted checkpoint unless separately authorized.

## H. Deferred work

- Separately scoped Level 7 enemy-preservation sensitivity study
- Larger statistical sampling, only if later justified
- Exact MAME runtime timing investigation
- Pulsar/Fuseball ROM flag interpretation
- Broader adaptive Test Player enemy awareness
- Visible adaptive gameplay
- Machine-learning attract-mode exploration

## I. Remaining limitations

The bootstrap intervals describe seed-pair uncertainty in the C# pilot only.
They do not establish arcade significance, exact MAME cadence, C#/MAME
equivalence, or a recommended default-frequency change. The no-rerun rule was
preserved.

Paired prompts:
- [2026-12-15-headless-test-player-enemy-firing-statistical-pilot-prompt.md](../Prompts/2026-12-15-headless-test-player-enemy-firing-statistical-pilot-prompt.md)
- [2026-12-15-headless-test-player-enemy-firing-statistical-pilot-consistency-audit-prompt.md](../Prompts/2026-12-15-headless-test-player-enemy-firing-statistical-pilot-consistency-audit-prompt.md)
- [2026-12-15-enemy-firing-statistical-reporting-correction-prompt.md](../Prompts/2026-12-15-enemy-firing-statistical-reporting-correction-prompt.md)
- [2026-12-15-enemy-firing-statistical-reporting-closeout-prompt.md](../Prompts/2026-12-15-enemy-firing-statistical-reporting-closeout-prompt.md)

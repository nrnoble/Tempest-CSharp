# Retired Campaign Playback Production Closeout

## Executive summary

The Level 1-16 campaign recording and its historical checkpoint profile are
retired from active automated regression testing. The original recording and
profile are preserved unchanged, and their historical mismatch is no longer a
closeout blocker. The active CampaignProfile test surface was reduced to
generic malformed/unsupported profile JSON validation; the former recording,
checkpoint-profile, and profile-identity tests were removed.

## Starting Git state

- Branch: `master`
- HEAD: `1dd21014e189a25c1fb04a82ac60eff900ba97ea`
- Upstream: `origin/master`
- The worktree contained substantial pre-existing tracked modifications and
  untracked prompts, reports, CSVs, test results, screenshots, and `.cursor/`
  material. Unrelated work was preserved and was not staged or reset.
- Existing work in progress included the shared enemy-firing implementation,
  its tests, documentation, and the Headless Test Player work.

## Obsolete dependencies retired

The retired automated dependencies were:

- `CampaignProfileTests.ProfileLoadsAndRecognizesAcceptedVersion`
- `CampaignProfileTests.DifferentFieldReportsFirstCheckpointAndLastPassing`
- `CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`

The last test was the direct Level 1-16 recording/profile oracle. It loaded
`TEMP/GameplayRecordings/lvl1-16.json`, replayed it, and compared every
checkpoint to `tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`.
`ProfileRejectsMalformedOrUnsupportedJson` remains active as generic profile
validation and does not use the retired artifacts.

No retired recording or profile test remains discoverable under
`tests/` or `src/`.

## Historical artifacts

- `TEMP/GameplayRecordings/lvl1-16.json`: preserved unchanged.
- `tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`: preserved unchanged.
- No protected recording or checkpoint expectation was edited, regenerated,
  moved, or replaced.
- The historical Level 1 ExitZoom frame-635 mismatch is not a closeout blocker.

## Project instruction and documentation updates

Updated:

- `.github/copilot-instructions.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `Tempest Headless Test Player Design Plan.md`
- `tests/Tempest.Game.Tests/CampaignProfileTests.cs`

The current guidance now states that both retired files remain historical,
are no longer regression oracles, and must not block future milestones. It
also preserves the general requirement to investigate genuine regressions and
to use future replacement baselines only after separate acceptance.

## Fresh build and test results

### Release build

**PASS:** `dotnet build .\TempestCSharp.slnx -c Release --no-restore --verbosity minimal`

- 0 warnings
- 0 errors

### Relevant focused tests

**PARTIAL:** 269 passed, 7 failed, 0 skipped.

The relevant filter covered campaign-profile, firing-governor, gameplay
recording, debug-controller, and headless-player classes. The campaign-profile
tests no longer reached the retired recording or profile.

The 7 failures were:

- one generated A/B seed pairing assertion;
- three Tanker/Spiker/unknown-attribution identity assertions;
- three existing protected-recording overwrite guards.

These failures did not involve the retired campaign artifacts.

### Full current suite

**FAIL:** 2846 passed, 22 failed, 0 skipped.

The full suite did not execute the retired campaign test or its recording/
profile dependencies. The failures include known Level 15, Level 16, Level 26,
Level 200, mixed-life-cycle, Level 7, pilot, and recording-guard areas. They
are recorded as unresolved pre-existing worktree failures, not as evidence that
retirement is defective.

## Manual acceptance

Neal has already manually accepted the shared enemy-firing changes. This
milestone does not retune firing, alter enemy movement, change gameplay
configuration, or launch interactive gameplay. Manual acceptance remains
preserved as previously established.

## Commit and push

- Closeout commit: `8f99fdb5a8d3a32e5944f98d284b7e5e72a5dc7c` (full hash
  verified from local HEAD before the verification follow-up).
- Commit subject:
  `Retire obsolete campaign playback regression and close enemy-firing milestone`
- Push command: `git push origin master`
- Push result:
  `1dd2101..8f99fdb master -> master`
- Branch/upstream: `master` tracking `origin/master`.
- The closeout commit was successfully pushed. A verification follow-up commit
  records this final report update.
- No interactive gameplay was launched.

## Final disposition

**PARTIAL / CLOSEOUT RETIREMENT IMPLEMENTED:** the obsolete campaign
regression dependencies have been removed and durable guidance has been
updated. The 22 unrelated full-suite failures remain documented and require
separate work. The Level 1-16 historical mismatch is explicitly retired as a
blocker.

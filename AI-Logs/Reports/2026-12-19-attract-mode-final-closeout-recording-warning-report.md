# Tempest Attract-Mode Final Closeout Report

## Disposition

**COMPLETE**

## Executive summary

The accepted arcade-style attract milestone was completed with a strict
recording-content baseline policy. The intentionally replaced Level 7
recording is the accepted baseline. Content-only changes now produce visible
warnings, while invalid or functionally incompatible recordings remain hard
failures.

## Accepted functionality

- Demonstration order: Levels 7, 1, 2, 5, repeating.
- Natural recorded playback endpoints.
- 15-tick black transitions and 700-tick leaderboard presentation.
- ROM-informed animated vector TEMPEST title with natural completion.
- 180-tick/three-second final white-title hold.
- Red PRESS START vector overlay during attract demonstrations.
- Silent attract audio, Start interruption, normal gameplay isolation, and
  post-game return to attract.
- Neal's manual acceptance is complete; no further interactive acceptance was
  requested or performed.

## Recording warning implementation

`AttractDemonstrationCatalog` now owns a manifest containing required
filename/order, expected starting level/lives, an accepted SHA-256
fingerprint, and informational seed/duration. Fingerprints hash normalized
UTF-8 JSON content, preserving stability across Git LF and Windows CRLF
checkouts while detecting meaningful recording metadata or frame changes.

Manifest mismatches return warning records and runtime startup writes them to
standard error. The focused validation test reports warnings through
`ITestOutputHelper`. Functional parsing, startup compatibility,
initialization, positive duration, order, level, lives, playback, and natural
endpoint checks remain mandatory. Fingerprints are not updated automatically.

The accepted Level 7 baseline is:

- SHA-256:
  `1AEECF2EC2EF084544E6B92C2DB69B48BA3DAC3D2519AD26596318193319714E`
- Starting level/lives: 7 / 5
- Informational seed/duration: 992,046,536 / 2,147 ticks

The Level 1, 2, and 5 fingerprints and accepted content were preserved.

## Automated validation

- Focused attract tests: **PASS — 70/70**
- Relevant recording/presentation regressions: **PASS — 283/283**
- Fresh non-incremental Release build: **PASS — 0 warnings, 0 errors**
- `git diff --check`: **PASS**
- Full solution suite: **PARTIAL relative to closeout** — 2,954 passed, 23
  failed. The failures are in pre-existing unrelated Level 2/3/7/15/16/26/200,
  firing-timing, headless-player, and simulation tests associated with the
  mixed worktree. No attract test failed.

Focused tests cover matching baseline, warning-only compatible changes,
missing/malformed/incompatible/wrong-level/wrong-order records,
initialization failure, playback-step failure, and full natural endpoints.

## Durable documentation

Updated:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

The durable records distinguish ROM-backed title geometry/animation from the
project-selected recording order, host presentation translation, hold timing,
PRESS START overlay, fingerprint policy, and completed manual acceptance.

## Starting and remaining repository state

Work began from `master` tracking `origin/master` at
`e1f04997964006fc0b27361e049d8bd27dd701a9`, with substantial unrelated
tracked and untracked firing, headless-player, MAME, diagnostic, AI-Log, and
test-result material. Shared `Program.cs` and durable documents contain mixed
unrelated edits, so final staging must use reviewed selective hunks.

## Git actions

The authorized milestone was selectively staged and reviewed. The main commit is:

- `53e1bb302e1ee79a96f0795ef97d00ff5098e67e`
- `Complete arcade-style attract mode and recording validation`

The exact command `git push origin master` succeeded:

`e1f0499..53e1bb3  master -> master`

Post-push verification fetched `origin/master`, confirmed local `HEAD` and
`origin/master` were both `53e1bb302e1ee79a96f0795ef97d00ff5098e67e`, confirmed
the configured upstream `origin/master`, confirmed an empty index, and measured
the HEAD/upstream divergence as `0 0`. The pre-existing unrelated tracked and
untracked work remained unstaged and untouched.

## Manual acceptance and next step

Manual acceptance: **COMPLETE — PASS (Neal, 2026-12-19)**.

No interactive game launch was performed. Selective staging review, commit,
push, and contemporaneous post-push verification are complete.

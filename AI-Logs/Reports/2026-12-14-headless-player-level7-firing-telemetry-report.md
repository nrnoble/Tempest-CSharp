# Milestone 5 — Level 7 Headless Player and Firing Telemetry

**Status: PARTIAL / BLOCKED**

**Completion token:** `TEMPEST-END-HEADLESS-PLAYER-LEVEL7-FIRING-TELEMETRY`

## Executive summary

Implemented a state-driven adaptive headless player for production Level 7 and
passive, source-authoritative Tanker/Spiker firing and lifetime telemetry.
Focused validation passed. The full test run then failed the immutable campaign
profile at its first Level 3 / ExitZoom checkpoint, so work stopped at the
required profile gate. The profile was not regenerated or modified; the
candidate is not accepted.

## Starting state and authority

- Branch: `master`; HEAD:
  `282992d4dee502192f92279a7fd30c0eb929cbd2` (the specified firing
  checkpoint); upstream `origin/master`; one commit ahead.
- Pre-existing tracked edits to `.gitignore` and
  `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`
  were preserved. Existing untracked work and assets were not staged,
  overwritten, or cleaned.
- Level 7 production configuration was confirmed to use
  `FlippersTankersAndSpikers`, the production ledger, and its Level 7 Spiker
  firing policy. The existing Level 7 Tanker and Spiker firing paths were
  used; no alternate firing algorithm or cadence was introduced.
- Current default firing cadence remains **27.34375 Hz**. This milestone did
  not conduct firing-frequency calibration.

## Scope and implementation

- Extended the existing adaptive snapshot and harness with a Level 7
  completion/survival-oriented policy. It reacts to current enemies,
  projectiles, spikes, topology, player position, and player-fire availability,
  and emits only ordinary `PlayerInput`.
- The representative scenario uses seeds 4225 and 1981, a 12,000-tick bound,
  normal mortality, no invincibility diagnostic, and Super Zapper disabled.
- Added an opt-in internal telemetry seam at successful projectile allocation
  and known Tanker/Spiker lifetime transitions. It records no rejected
  attempts, does not assign projectile ownership, and is not read by the player
  policy.
- Added actor-specific firing histories with deterministic physical-instance
  IDs, separate gameplay/obligation identities, lifetime generations, firing
  ticks and intervals, projectile correlation, cadence metadata, and explicit
  termination/unknown classifications. Histories are carried in fixed-seed,
  randomized, and A/B telemetry results.
- Added bounded tests for same-lane independent attribution, repeat shots,
  projectile removal, capacity-rejected attempts, Spiker reserve/re-entry,
  unknown attribution, and telemetry passivity.

### Representative Level 7 observations

The bounded scenario test passed for both fixed seeds under normal mortality,
with Super Zapper disabled and the configured cadence asserted at 27.34375 Hz.
It verifies both species produce confirmed shots and repeat-fire histories,
with no unknown-attribution shots. Detailed per-seed counts were emitted during
an earlier verbose iteration but were not present in the final minimal-verbosity
test output, so they are not reported here as final-candidate results.

Observed termination categories include player-shot destruction, Spiker
return-to-reserve, Tanker natural cargo release, player-death reconstruction
interruption, and GameOver. Super Zapper destruction, rim arrival, and successful
level completion were not exercised by these primary runs.

## Changed files

- [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs)
- [EnemyActorTelemetry.cs](../../src/Tempest.Game/Debug/EnemyActorTelemetry.cs)
- [HeadlessLevel1PlayerTests.cs](../../tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs)
- [HeadlessPlayerMilestone3Tests.cs](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs)
- [HeadlessPlayerMilestone4Tests.cs](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone4Tests.cs)
- [HeadlessPlayerMilestone5Tests.cs](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs)
- [Milestone prompt](../Prompts/2026-12-14-headless-player-level7-firing-telemetry-prompt.md)

## Validation

- **PASS** — Focused Milestones 3–5, adaptive-player, Level 1/7 production,
  firing, input, and playback regression filter: **188 passed, 0 failed**.
- **PASS** — Fixed-seed observation-enabled/disabled Level 7 probe: matching
  per-step random-call counts and sampled gameplay frames across 1,200 ticks;
  firing events were captured when observation was enabled.
- **PASS** — Capacity-rejected Tanker attempt did not produce a firing event or
  reload delay; actor-attribution, persistent historical shot, and re-entry
  tests passed.
- **FAIL / STOP GATE** — Full test project: **2,787 passed, 10 failed**.
  The first failing gate was
  `CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`:
  first mismatch **Level 3 / ExitZoom**, expected recording frame **2643** was
  missing; last passing checkpoint **Level 3 / Playing**. This is an immutable
  accepted-profile mismatch. Per project instructions, no investigation,
  regeneration, or further validation was performed after this result.
- The remaining nine failures were in Level 15 Fuseball/identity tests,
  Level 6 arcade Flipper firing tests, and two Level 26 cargo reconstruction
  cases. They were not investigated or attributed to this milestone.
- A fresh non-incremental Release build and `git diff --check` were **not run**
  because the campaign-profile failure requires stopping.

The full-suite failure output contained no separate final telemetry payload;
the first/last checkpoint and missing-frame diagnostic above are the complete
available failure evidence. Protected recording inputs were not edited.

## Manual acceptance and remaining work

No interactive game was launched. Manual gameplay acceptance remains pending
and is blocked until the Level 3 campaign-profile mismatch is resolved through
separately authorized investigation. This candidate does not change firing
cadence or claim gameplay-fidelity acceptance.

## Git disposition

Final observed status: `master...origin/master [ahead 1]`; tracked modifications
remain in `.gitignore`, the pre-existing firing checkpoint report, and
`TempestGame.cs`. The new telemetry source, headless-player test files, and
current prompt/report are untracked, alongside unrelated pre-existing
untracked materials and `tests/Tempest.Game.Tests/TestResults/`. No files were
staged. No commit or push was made. Existing recordings and assets were
preserved. The candidate changes remain in the worktree for review.

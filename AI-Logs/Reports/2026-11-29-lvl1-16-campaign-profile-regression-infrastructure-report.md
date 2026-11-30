# Campaign Profile Regression Infrastructure

Date: 2026-11-29

Status: **PASS - candidate infrastructure completed; no gameplay or recording change**

## 1. Executive summary

Added a compact versioned campaign-profile oracle for the accepted
`lvl1-16.json` recording. The profile contains 32 semantic entry/exit
checkpoints across Levels 1-16 plus exact final telemetry. Normal tests load
and compare state read-only and stop at the first mismatch.

## 2. Prompt preflight

The standalone completion token was present exactly once:
`TEMPEST-END-LVL1-16-CAMPAIGN-PROFILE-REGRESSION-INFRASTRUCTURE-COMPLETE`.
The milestone is testing/profile infrastructure, not gameplay implementation.
Levels 1-19 remain frozen, the Level 20 candidate is unchanged, Level 21+
remains untouched, the source recording remains unchanged, and commit/push
were not authorized.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked candidate work and untracked work were present.
- Protected TEMP, UserData, Videos, ROM/reference material, and private
  scratchpads were preserved.

## 4. Authority/current checkpoint

The required current instructions, development notes, behavior spec, authority
freshness report, and Level 20 rollback report were inspected. The current
checkpoint remains: Levels 1-19 accepted, Level 20 candidate only, Level 20
maximum-height/retreat unresolved, Levels 1-16 recording restored, and Level
21+ unsupported.

## 5. Source recording identity

Protected source: `TEMP/GameplayRecordings/lvl1-16.json`

## 6. Prerequisite accepted playback result

**PASS**

- 35,350/35,350 frames consumed
- `RecordingCompleted`
- displayed Level 17
- state `Playing`
- score 134039
- lives 9
- no remaining active enemies

## 7. Profile purpose

The profile localizes deterministic campaign regressions at meaningful
Level/phase boundaries rather than snapshotting every tick or actor.

## 8. Profile schema

The JSON schema is version 1 and contains:

- `profileVersion`
- `recordingIdentity`
- `recordingExpectedFrameCount`
- `baselineFinalState`
- `checkpoints[]`

Each checkpoint has stable level, phase, frame, and selected integrated state
fields.

## 9. Profile path

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

## 10. Checkpoint selection method

Each frame is observed through the same `GameplayPlaybackSession` used by
visible/headless playback. The first `Playing` state after entry and first
`ExitZoom` state beginning ordinary exit are captured once per level.

## 11. Entry checkpoint semantics

Level 1 uses boundary 0 as its stable entry state. Levels 2-16 use the first
recorded transition into `Playing` after approach/progression.

## 12. Exit checkpoint semantics

Each Level 1-16 `ExitZoom` checkpoint is the first boundary entering that state.
The transition is deduplicated by previous state/level and is not sampled on
subsequent ticks.

## 13. Checkpoint fields

- displayed level
- level state
- recording frame
- score
- lives
- remaining ordinary identities
- reserve original count
- active Eggs
- active Flippers
- active Tankers
- active Spikers
- active Pulsars
- active Fuseballs
- unresolved Tanker cargo units
- Super Zapper charges

## 14. Intentionally omitted fields

The profile intentionally omits actor coordinates, bullet coordinates, Spike
heights, random-generator state, timers, private fields, lane collections,
drawing primitives, frame buffers, visual assets, and exhaustive actor snapshots.

## 15. Generated checkpoint count

32: one entry and one exit for Levels 1-16.

## 16. Generated level/phase list

Level 1-16 each have `Playing` and `ExitZoom`, except Level 1 `Playing` is
represented by the restored boundary-0 startup state.

## 17. Final telemetry

35,350 ticks, `RecordingCompleted`, Level 17 `Playing`, score 134039, and
lives 9.

## 18. Generation provenance

The profile was generated only after the accepted source recording passed the
exact prerequisite gate. Values came from the post-rollback candidate session
and the accepted recording; rejected Level 20 lifecycle output was not used.

## 19. Regeneration safeguards

Normal tests load and compare only. They contain no snapshot-update or
JSON-write behavior. The profile file is byte-compared before and after the
full accepted recording test.

## 20. Comparison algorithm

The loader deserializes the versioned profile once. Playback captures semantic
checkpoints in memory, then expected checkpoints are matched in recording-frame
order. A missing checkpoint or differing field stops at that boundary.

## 21. First-mismatch behavior

The first mismatch result identifies level/phase, expected and actual field
differences, and the last passing checkpoint. Full-object dumps are avoided.

## 22. Diagnostic message format

The test failure format reports `Campaign profile mismatch`, first failing
`Level / Phase`, concise field differences, and last passing checkpoint.

## 23. Phase-boundary deduplication

Checkpoint capture uses previous level/state transitions and stores each
semantic identifier once. It does not add repeated wall-clock or tick snapshots.

## 24. Performance

The accepted playback remains one bounded 35,350-frame pass. The profile loads
once, and comparisons stay in memory; no JSON snapshots or temporary files are
written during normal tests.

## 25. Existing recording-test integration

The profile test supplements existing recording/headless coverage. Existing
file-format, frame-consumption, final telemetry, and playback tests remain
unchanged.

## 26. Tests added/changed

- profile loading and version recognition
- malformed/unsupported profile rejection
- checkpoint field mismatch diagnostics
- first mismatch and last passing checkpoint
- full accepted recording checkpoint/final telemetry comparison
- profile file remains byte-identical after tests
- state-summary test seams gained reserve, remaining identity, unresolved
  Tanker cargo, and Tanker-cargo fields

## 27. Accepted full profile comparison result

**PASS**: all 32 checkpoints matched the accepted recording.

## 28. Existing recording regressions

**PASS**: 91 filtered tests covering campaign profiles, gameplay recording, and
headless playback passed.

## 29. Profile file changed automatically during tests

No.

## 30. Source recording changed

No. `TEMP/GameplayRecordings/lvl1-16.json` was read only.

## 31. Production source changed

No gameplay implementation changed. A bounded diagnostic state summary and
testing/profile support were added.

## 32. Level 20 behavior changed

No. Existing candidate work remained unchanged.

## 33. Durable guidance update

Added the accepted deterministic-recording checkpoint-profile policy to
`TEMPEST-DEVELOPMENT-NOTES.md`: profiles are read-only regression oracles and
regeneration requires explicit authorization after legitimate acceptance.

## 34. `git diff --check`

**PASS** - no whitespace errors.

## 35. Final Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Existing tracked/untracked pre-task work remains in place.
- New profile infrastructure and AI-Log files are uncommitted.

## 36. Stage/commit/push

None.

## 37. Level 20 acceptance status unchanged

Level 20 eligibility and positive `1.5f` candidate behavior remain; maximum
height/retreat remains unresolved and unaccepted.

## 38. Level 21+

Untouched and unsupported.

## 39. Recommended next step

Neal should review the profile, test coverage, and diff. No gameplay launch is
required for this infrastructure milestone.

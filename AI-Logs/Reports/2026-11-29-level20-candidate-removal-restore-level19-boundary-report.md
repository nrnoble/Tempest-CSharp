# Level 20 Candidate Removal and Level 19 Boundary Restoration

Date: 2026-11-29

Status: PASS - surgical removal completed; no fallback required

## 1. Executive summary

Removed the rejected Level 20 production implementation and restored Level 19
as the terminal supported level. Level 20 and Level 21+ are unsupported.
Project-wide authority/freshness, campaign-profile, and composition-policy
infrastructure was retained.

## 2. Prompt preflight

The substantive prompt was verified with exactly one standalone completion
token:
`TEMPEST-END-LEVEL20-CANDIDATE-REMOVAL-RESTORE-LEVEL19-BOUNDARY-COMPLETE`.
No commit or push was authorized.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Tracking: `origin/master`
- Existing tracked and untracked Level 20 candidate work was present.
- Protected TEMP, recordings, UserData, Videos, ROM/reference material, and
  private scratchpad material were preserved.

## 4. Accepted Level 19 Git authority

Primary accepted production commit:
`78be0c5a1ab0daa6e0d10299e92bae9274b4c717`
`Complete accepted Level 19 production`.

The repository was not reset. Level 19 closeout and baseline configuration
were used as comparison authority.

## 5. Level 20 rejection rationale

The Level 20 lineage was rejected after contradictory Spiker defects,
candidate lifecycle regressions, rollback, lane-fill attempts, persistent-state
correction attempts, rim-stranded heads, and contract-gated behavior that still
failed manual retreat expectations. The lineage remains historical evidence,
not implementation authority.

## 6. Fundamental Spiker clarification

This milestone did not implement new Spiker behavior. Historical future
guidance preserves the fundamental ascent, Spike interaction, below-rim,
retreat, destroyability, and level-specific parameter distinctions.

## 7. Ownership classification

Level 20 configuration, progression, wave selection, envelope mapping, lifecycle
policy, presentation metadata bounds, direct-start expectations, and
candidate-only tests were classified REMOVE. Project-wide diagnostics,
profile infrastructure, authority rules, and composition policy were classified
KEEP. Protected recordings and historical AI-Logs were classified PROTECTED or
HISTORICAL and preserved.

## 8. Level 20 production files/hunks removed

Removed `Level20Production` configuration and direct progression support,
Level 20 policy branches, Level 20 presentation bounds, and Level 20-specific
Spiker and wave logic.

## 9. Level 20 tests removed

Deleted `Level20ProductionTests.cs` and removed active assertions for direct
Level 20 startup, terminal progression, 4↔20 presentation, and candidate
wave/lifecycle behavior.

## 10. Generic production hunks reverted

Rejected shared lifecycle and envelope changes were reverted from `Spiker`.
Level 20-only branches were removed from `TempestGame`, `Tanker`, and
`LevelConfiguration`. Generic canonical shape-row dispatch was retained.

## 11. Project-wide infrastructure retained

Retained authority/freshness hardening, frozen-level compatibility policy,
accepted-contract distinction, campaign profile infrastructure, and the new
enemy-composition verification policy.

## 12. Campaign profile retained

Preserved `tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`,
`TEMP/GameplayRecordings/lvl1-16.json`, and profile loading/comparison tests.

## 13. Composition policy retained

The permanent ROM composition verification policy remains in the durable
authority documents.

## 14. Authority/freshness hardening retained

Rejection, contradiction, recording, shared-blast-radius, scratchpad protection,
and completion-token rules remain retained.

## 15. AI-Logs retained

Existing Level 20 prompts/reports remain unmodified. This removal prompt/report
pair was added.

## 16. Negative recordings retained

These protected files remain unchanged:

- `TEMP/GameplayRecordings/Tests/lvl-20-instantSpikers.json`
- `TEMP/GameplayRecordings/Tests/lvl-20-InvisibleSpikes.json`

## 17. Level 19 progression restoration

Natural progression now ends after Level 19. Level 19 remains the last
production configuration.

## 18. Level 19 terminal restoration

Level 19 terminal completion restarts at Level 1 through the existing accepted
terminal path.

## 19. Level 20 direct-start rejection

`--level 20` and `--start-level 20` resolve to no production configuration.
Unsupported and malformed levels reject through the existing CLI convention.

## 20. Level 20 presentation removal

Level 20 presentation metadata/support and 4↔20 effective-output assertions
were removed. Canonical repeated-shape identity dispatch remains generic.

## 21. Level 20 wave/composition removal

Level20WaveSelection and Level 20 composition production branching were removed.

## 22. Level 20 Spiker code removal

Level 20 speed resolution, envelope mapper, lifecycle policy, and candidate
pending-supply/retreat logic were removed. Accepted earlier Spiker behavior
was restored.

## 23. Accepted Levels 1–19 preservation

Accepted production configuration remains through Level 19. The full suite
passes after stale candidate assertions were removed.

## 24. repeated Shape 1–3 equivalence

The 1↔17, 2↔18, and 3↔19 permanent repeated-shape theory remains active.

## 25. focused Level 19 boundary result

PASS - 81 focused boundary/startup/configuration tests passed.

## 26. Levels 17–19 regression result

PASS - 49 production tests passed.

## 27. 32-checkpoint campaign result

PASS - the campaign profile test and profile infrastructure pass. Direct
headless validation consumed 35,350/35,350 frames and returned
`RecordingCompleted`, displayed Level 17 `Playing`, score 134039, lives 9.

## 28. Level 17-origin recording

PASS - consumed 2,609/2,609 frames, `RecordingCompleted`, final Level 18
`PlayerDying`, score 8175, lives 8.

## 29. broader accepted-contract result

PASS - accepted shared and presentation contract coverage passed within the
full solution suite.

## 30. full-suite result

PASS - 2,118 tests passed, 0 failed, 0 skipped.

## 31. Release-build result

PASS - fresh non-incremental Release solution build succeeded with
0 warnings and 0 errors.

## 32. `git diff --check`

PASS - no whitespace errors.

## 33. durable checkpoint update

Updated `TEMPEST-DEVELOPMENT-NOTES.md` to record Levels 1–19 accepted,
no current production candidate, Level 20 removed/unsupported, and infrastructure
retained.

## 34. behavior-spec update if any

Added a concise future Level 20 reconstruction note and retained the terminal
Level 19 boundary.

## 35. intentional post-Level-19 infrastructure retained

Authority/freshness hardening, campaign profile comparison, composition
verification policy, and generic repeated-shape presentation dispatch remain.

## 36. files changed

Production, tests, and durable documentation changed selectively. Existing
project-wide infrastructure edits were retained.

## 37. files removed

- `src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`

## 38. protected assets unchanged

TEMP recordings, protected Level 20 negative fixtures, UserData, Videos,
ROM/reference material, and scratchpads were not modified.

## 39. final Git/worktree state

Branch `master` remains at `35f63b70be890fbf93bb07f31a8dea2b04ab3d51` and tracks
`origin/master`. Source, test, documentation, infrastructure, and AI-Log
changes remain uncommitted.

## 40. stage/commit/push

None.

## 41. Level 20 status

Unsupported / removed pending clean reconstruction.

## 42. Level 21+ status

Unsupported.

## 43. surgical-removal trust assessment

Trusted. The accepted baseline, campaign recording, Level 17-origin recording,
17–19 contract tests, full suite, Release build, and whitespace check pass.

## 44. fallback required

No.

## 45. recommended next step

No manual gameplay acceptance is required for this restoration. A future Level
20 milestone should begin with fresh ROM/composition investigation and must not
reuse the rejected implementation lineage as authority.

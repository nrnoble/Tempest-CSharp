# Level 28 Fuseball Maximum Correction Report

Date: 2026-12-02

## Result

**PASS — LEVEL 28 FUSEBALL MAXIMUM CORRECTED; MANUAL ACCEPTANCE SATISFIED.**

Previous candidate: `MaximumFuseballs = 3`.

Corrected accepted value: `MaximumFuseballs = 1`, with
`MinimumFuseballs = 1`. Neal's manual MAME verification and manual test of the
value 1 are accepted; no repeat gameplay test is requested.

## Scope and changes

The controlling authority was Neal's current manual verification and the
current correction task, not the earlier report's ROM-table interpretation.
No ROM tables, ROM selector behavior, MAME state, or other Level 28 parameter
were investigated.

Production file changed:

- `src/Tempest.Game/Levels/Level28WaveSelection.cs` — changed only
  `MaximumFuseballs`, from 3 to 1.

Directly dependent test file changed:

- `tests/Tempest.Game.Tests/Level28ProductionTests.cs` — updated the Level 28
  configuration expectation from `(MinimumFuseballs, MaximumFuseballs) =
  (1, 3)` to `(1, 1)` and made the selector cap case exercise one active
  Fuseball.

The existing selector test still verifies required Fuseball selection when
none are active and verifies that the selector has no remaining eligible
selection when one is active and all other species are at their limits.
No other configuration, behavior, or test expectation was changed.

## Validation

| Gate | Result |
|---|---|
| Level 28 production, composition, and selector tests | **PASS — 6/6** |
| Adjacent Level 27/28, startup/progression, and Fuseball regression tests | **PASS — 102/102** |
| Frozen Levels 1–27 production contracts | **PASS — 254/254** |
| Levels 1–16 campaign profile tests | **PASS — 5/5**; accepted profile remained unchanged |
| Protected Level 17-origin recording | **PASS — 2,609/2,609 frames**, `RecordingCompleted`; final Level 18 `PlayerDying`, score 8,175, 8 lives |
| Full solution suite (`--blame-hang-timeout 10min`) | **PASS — 2,224/2,224** |
| Fresh non-incremental Release solution build | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |

The Level 17-origin playback was headless and read-only. Protected recording
and profile paths showed no Git status changes; neither was regenerated.
No interactive game or MAME was launched.

## Preserved behavior and repository state

Level 28 tests continue to pass for Level 12 Flipper and canonical presentation
reuse, Level 27-to-28 progression, terminal Level 28, unsupported Level 29,
shared projectile translation, and global invincibility. The production/test
code change is limited to the authorized maximum and its directly dependent
expectations; Levels 1–27 code was not changed by this correction.

At task start, the worktree already contained numerous unrelated modifications
and untracked files, including the Level 28 candidate files. Those changes
were preserved. No files were staged, committed, or pushed.

## Manual acceptance disposition

**LEVEL 28 FUSEBALL MAXIMUM CORRECTED — MANUAL ACCEPTANCE SATISFIED.**
Overall Level 28 closeout may proceed; no additional Fuseball manual test is
pending.

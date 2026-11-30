# Level 20 Generic Spiker Maximum-Height Correction

Date: 2026-11-28

Status: **PARTIAL — automated implementation and full suite passed; required
Levels 1-16 recording diverged, so Level 20 manual acceptance remains pending**

## 1. Executive summary

Implemented a shared Spiker lifecycle correction in candidate form:

- Removed random `Growth > 100` retreat as normal maximum-height authority.
- Added a named ROM `$20`/`$F0`/`$F1`/`$F2` boundary mapping.
- Added near-rim hop state and deterministic shortest-Spike lane selection.
- Preserved actor, Spike-tip, identity, and ledger separation.
- Added shared pending-supply continuation and terminal in-place Tanker
  conversion policy.
- Preserved Level 20 speed `1.5f`, enemy-shot speed `3.0f`, and ordinary shot
  destroyability paths.

The implementation is not complete as a milestone closeout. The required
unmodified `lvl1-16.json` recording no longer reaches the accepted result:
it reached Level 7 Game Over instead of completing through Level 17. The
task stop condition therefore applies. The Level 17-origin recording passed
its accepted Level 18 checkpoint.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes at start
- Existing tracked modifications: Level 20 candidate plus campaign and
  presentation work
- Existing untracked candidate files: prior Level 20 prompt/report artifacts,
  `MBUCOD.V05.txt`, Level 20 wave and test files
- Protected TEMP, recordings, screenshots, videos, UserData, and ROM/reference
  material were preserved

The existing Level 20 candidate remained intact and was not reset, cleaned,
stashed, restored, or committed.

## 3. Manual follow-up rejection

**MANUAL LEVEL 20 SPIKER FOLLOW-UP — MAXIMUM HEIGHT REJECTED**

After the generic speed correction, Neal observed that Level 20 Spikers moved
and ordinary shots could destroy them, but they retreated substantially below
the expected maximum. No observed climb exceeded approximately halfway up the
tube. MAME Spikers can reach just below the rim, and accepted C# Levels 4-16
provide the near-rim control family.

## 4. Investigation authority

Primary authorities inspected:

- `AI-Logs/Reports/2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`
- `AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`
- `AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`
- `AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`
- `Reference/arcade/Tempest Rom Source code.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `.github/copilot-instructions.md`

## 5. Prior speed correction boundary

The existing Level 20 `$D0` correction remained intact:

- raw `$D0`
- cracked signed fixed-point `$FE80`
- ROM magnitude `1.5`
- C# host translation `1.5f`
- enemy-shot host translation `3.0f`

No Spiker or projectile speed was recalibrated during this task.

## 6. Old synthetic retreat behavior

Before correction, normal Building behavior could enter Retreating after
`Growth > 100` and a random `shouldRetreat()` result. The branch could trigger
far below the rim and was not a ROM maximum-height rule.

## 7. ROM maximum/hop behavior

The ROM shared P-code established:

- deep/reverse clamp `$20`
- near-rim hop threshold `$F2`
- hop/return coordinate `$F0`
- zero-lane Spike seed `$F1`
- persistent lane-Spike state
- shortest/deepest lane selection
- pending-supply continuation
- in-place Tanker conversion when pending supply is exhausted

## 8. ROM-to-host boundary mapping

Added [SpikerRomBoundaryMapper.cs](../src/Tempest.Game/Levels/SpikerRomBoundaryMapper.cs)
with named conversions for:

- `$20`: deep/reverse height
- `$F0`: hop/return height
- `$F1`: zero-lane Spike seed
- `$F2`: near-rim hop height

The mapping uses the ROM simulation-depth interval and C# level depth:

`depth * (romCoordinate - $20) / ($F2 - $20)`

It is a shared named PROJECT TRANSLATION, not visual percentage tuning.

## 9. Actor versus Spike-tip separation

`Spiker.Height` remains actor/simulation position.
`Spike.Height` remains persistent lane-tip state.
Climb updates may grow the current lane Spike, but a nonzero starting or
persistent tip does not cap the actor maximum.

## 10. Shared lifecycle design

The shared actor lifecycle now supports:

- `Initializing`
- `Building`
- `NearRimHop`
- `Retreating`
- `ReturnedToReserve`

Normal Building advances by positive speed, clamps to the named near-rim
boundary, grows the lane tip, selects a shortest lane, and transitions to
`NearRimHop`/the hop return position. Deep reversal remains a separate path.

## 11. Synthetic branch removal/narrowing

The `Growth > 100 && shouldRetreat()` normal maximum branch was removed.
Random firing callbacks and `Growth` remain in the implementation where legacy
or test seams still reference them, but they no longer determine ordinary
maximum height.

## 12. Maximum-height behavior

Level 20 permanent tests prove that the actor reaches the named `$F2` mapping
before hop and records the maximum separately from the post-hop height.

## 13. Deep reversal

The retreat path now clamps to the mapped `$20` boundary and reverses into
Building without floating-point drift. This preserves a positive Speed
magnitude.

## 14. Near-rim hop

At `$F2`, the actor selects a lane, moves to that lane, and sets height to the
mapped `$F0` hop/return position while retaining identity.

## 15. Shortest-Spike lane selection

Lane selection is shared across the actor implementation. It evaluates
persistent lane tips, uses `$F1` for zero-height lanes, selects the shortest
effective height, and uses lower lane index as deterministic tie-breaker.

## 16. Deterministic tie behavior

Permanent coverage includes all-L20-lanes-initialized `$E0` state and verifies
tied lanes select lane 0 deterministically.

## 17. Pending-positive continuation

`UsesSharedSpikerLifecyclePolicy` is enabled for Level 20 and other eligible
shared Spiker configurations. At near-rim hop, pending positive generic supply
calls `RestartForPendingSupply()` and preserves the same `OriginalSlotId`,
instead of inventing a replacement or returning the identity to reserve solely
because the old lifecycle ended.

## 18. Pending-zero conversion

When pending supply is zero, the existing ledger conversion path changes the
same original identity from Spiker to Tanker and creates the existing two
cargo entries. No duplicate runtime representation is created.

## 19. Identity/ledger preservation

Ordinary-shot destruction, Super Zapper destruction, reconstruction, ledger
validation, cargo ownership, and completion accounting remain in their existing
shared paths.

## 20. Level 15 control

Level 15 terminal tests were updated to exercise near-rim hop and
pending/terminal semantics. The actor remains resolved through the existing
identity and cargo conversion path.

## 21. Levels 4-16 regression

The implementation remains generic. Focused earlier-level Spiker tests passed
94/94 after stale synthetic-retreat expectations were reconciled.

## 22. Levels 17-19 ineligibility

No Spiker eligibility code was changed. Levels 17-19 remain production
Spiker-free.

## 23. Level 20 maximum-height result

Level 20 permanent tests cover production speed, starting Spike initialization,
the near-rim boundary, hop return, ordinary-shot destruction, and
actor/Spike-tip separation.

The implementation is candidate code and has not been manually accepted.

## 24. One/two-Spiker results

Permanent coverage includes one-actor climb/hop and two-actor position
independence. Shared lane state remains one representation per lane.

## 25. Starting-Spike cases

Coverage includes all-`$E0` lanes, shortest-lane tie behavior, and persistent
lane state. Starting height remains independently initialized and does not
cap actor height.

## 26. Speed-independence

Level 20 remains `1.5f`; enemy shots remain `3.0f`. Maximum reach is controlled
by the named ROM boundary, not movement speed recalibration.

## 27. Ordinary-shot destroyability

No player-shot collision code or geometry was changed. Ordinary same-lane
shot tests remain in place.

## 28. Projectile relationship

Enemy projectile speed remains `3.0f > 1.5f` Spiker speed.

## 29. Completion/deadlock result

No completion waiver or timeout resolution was added. Unresolved identities
remain in the ledger. This task did not establish the recording divergence as
resolved.

## 30. Super Zapper preservation

No Super Zapper code was changed. Existing focused full-suite coverage passed.

## 31. Rendering separation

Rendering remains separate from the added simulation state. No projection,
Shape 4, palette, HUD, or camera code was changed for this correction.

## 32. Level 20 non-Spiker freeze

No Level 20 presentation or unrelated Flipper/Tanker/Pulsar/firing/supply
code was intentionally changed. Existing candidate files remain candidate work.

## 33. Files changed

Production:

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/SpikerRomBoundaryMapper.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`

Tests:

- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level15TerminalSpikerTests.cs`
- `tests/Tempest.Game.Tests/Level4CandidateTests.cs`
- `tests/Tempest.Game.Tests/Level7AdmissionPolicyTests.cs`
- `tests/Tempest.Game.Tests/Level7SpikerFiringTests.cs`
- `tests/Tempest.Game.Tests/Level9ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level9SpikerProjectileRelativeSpeedTests.cs`
- `tests/Tempest.Game.Tests/SimulationTests.cs`
- `tests/Tempest.Game.Tests/Level15ProductionSoakTests.cs`

AI-Logs:

- this prompt/report pair

## 34. Tests added/changed

Added:

- Level 20 near-rim maximum test
- named ROM boundary mapping test
- Level 20 tied shortest-lane test
- two independent Spiker test

Updated obsolete synthetic-retreat expectations to near-rim hop/pending-supply
semantics across shared and earlier-Level Spiker tests.

## 35. Focused validation

- Level 20 production tests: 18/18 passed
- affected earlier-level lifecycle tests: 94/94 passed
- Level 20 and synthetic branch reruns passed

## 36. Levels 1-16 recording

**FAIL / STOP CONDITION**

Unmodified command:

`dotnet run --project src\Tempest.Game -- --headless-playback TEMP\GameplayRecordings\lvl1-16.json`

Result:

- achieved `35350/35350`
- completion `RecordingCompleted`
- state: Level 7 `GameOver`
- score: 17750
- lives: 0

The accepted prior result was 35350/35350 with Level 17 Playing, score
134039, and 9 lives. This is a material divergence and was not reconciled.
Implementation work therefore stops before manual acceptance.

## 37. Level 17-origin recording

**PASS**

Unmodified command:

`dotnet run --project src\Tempest.Game -- --headless-playback TEMP\GameplayRecordings\lvl-17-test.json`

Result:

- achieved `2609/2609`
- completion `RecordingCompleted`
- state: accepted Level 18 `PlayerDying`
- score: 8175
- lives: 8

This matches the prior accepted Level 17-origin result.

## 38. Full-suite result

**PASS**

`2130` passed, `0` failed, `0` skipped.

## 39. Release-build result

**PASS**

Fresh non-incremental Release build succeeded with `0` warnings and `0`
errors.

## 40. `git diff --check`

**PASS**

No whitespace errors.

## 41. Evidence classifications

- ROM `$20`, `$F0`, `$F1`, `$F2`, P-code lifecycle: **ROM-BACKED**
- C# boundary host mapping: **PROJECT TRANSLATION**
- level 20 maximum manual defect: **MANUAL-OBSERVED / rejected**
- Level 15 and Levels 4-16 prior behavior: **ARCADE-ACCEPTED project behavior
  where previously established**
- synthetic random retreat removal: **PROJECT CORRECTION of obsolete
  non-ROM behavior**
- no current recording/production closeout accepted

## 42. Remaining uncertainties

- Whether the Level 1-16 divergence is caused by the shared lifecycle correction
  or a separate first divergence in the recording
- Exact accepted-result reconciliation boundary
- Manual Level 20 near-rim reach
- Manual lane-hop and two-Spiker coherence
- Manual terminal conversion feel

## 43. Manual launch commands

Direct:

`dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10`

Natural transition:

`dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10`

## 44. Neutral observation checklist

- Observe Spikers climb from the deep end to just below the rim.
- Observe near-rim hop and repeated lifecycle behavior.
- Observe lane selection and persistent Spike growth.
- Observe one- and two-Spiker situations.
- Observe ordinary Blaster shots destroying low and high Spikers.
- Observe Spiker projectiles pulling ahead.
- Observe pending-supply continuation and terminal conversion.
- Observe remaining-Spiker-only completion without Super Zapper.
- Observe Super Zapper unchanged.
- Observe Level 20 presentation and unrelated gameplay unchanged.
- Observe no obvious regression in accepted Levels 4-16 or 17-19.

## 45. Manual acceptance status

**PENDING**

The Level 20 candidate is not manually accepted.

## 46. Final Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Existing tracked modifications remain in the worktree
- Existing Level 20 and unrelated candidate work remain preserved
- No staged changes
- No commit or push
- Generated test result dump directory was removed

## 47. Stage/commit/push

None.

## 48. Level 21+

Untouched.

## 49. Recommended next step

Stop implementation and isolate the first Level 1-16 recording divergence
against the accepted prior result before broadening or changing the shared
Spiker correction. Do not claim manual Level 20 acceptance until the
recording reconciliation and required manual retest are complete.

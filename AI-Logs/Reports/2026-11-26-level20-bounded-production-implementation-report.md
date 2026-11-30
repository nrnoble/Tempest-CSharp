# Level 20 Bounded Medium/Default Production Implementation

Date: 2026-11-26

## 1. Executive summary

**PARTIAL IMPLEMENTATION — automated validation passed; manual gameplay and presentation acceptance remain pending.**

Displayed Level 20 now resolves to a canonical terminal production configuration that reuses canonical Shape 4 / Level 4, cycle-1 palette index 1, the existing shared actor/ledger/reconstruction systems, medium/default ROM parameters, and direct/natural progression.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb97f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- Tracked modifications: none
- Untracked: protected `Reference/arcade/MBUCOD.V05.txt`
- Existing required Level 20 investigation prompt/report: preserved
- Protected TEMP, UserData, Videos, recordings, screenshots, and ROM assets: untouched
- Accepted Level 19 production commit `78be0c5a1ab0daa6e0d10299e92bae9274b4c717`: present in ancestry

## 3. Authorities

- `AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`
- Level 19, 18, and 17 closeout/report authorities
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `.github/copilot-instructions.md`
- Current production source and focused tests

## 4. Level 20 mapping

- Displayed level: 20
- Progression index: 19
- ROM `curlevel`: `$13`
- Effective gameplay parameter level: `$14` / 20
- Cycle: 2
- Cycle-local position: 4
- Remap index: 3
- ROM Shape row: 3
- Board index: 3
- Palette index: 1
- Medium/default policy
- Terminal supported level

## 5. Shape 4 reuse

Level 20 reuses `LevelConfiguration.Level4Candidate`, `LevelLoader.LoadLevel4Binoculars()`, closed 16-lane topology, accepted Level 4 model frame, and accepted Shape 4 projection/calibration. No Level 20 coordinates or Level 20 calibration were added.

## 6. Shape 4 dispatch correction

The independent-axis model-frame, camera/vertical composition, and affine model-frame paths now dispatch canonical ROM Shape 4 using shape-row identity (`ResolveShapeRow(displayedLevel) == 3`) instead of `displayedLevel == 4`. `RomTubeMappingCatalog` is bounded through Level 20 and rejects Level 21.

## 7. Repeated-shape 1-4 equivalence

Permanent coverage now includes:

- Level 1 / 17 — Shape 1
- Level 2 / 18 — Shape 2
- Level 3 / 19 — Shape 3
- Level 4 / 20 — Shape 4

The repeated-shape test compares metadata, calibration, effective projection, logical coordinates, portrait host coordinates, and representative tube points while excluding HUD/palette/wave differences.

## 8. Cycle-1 palette

Level 20 uses palette index 1 and the existing cycle-1 raw block `00 07 0B 08 44 03 0C 0C`. Existing semantic role resolution remains independent of tube geometry.

## 9. Level 20 production configuration

`LevelConfiguration.Level20Production` is the canonical production object for natural and direct startup.

## 10. Eligibility before parameters

Starting Spikes, Spikers, dynamic growth, firing, Pulsars, Fuseballs, and Tanker cargo remain independent eligibility decisions. Level 20 data satisfies all implemented minima and maxima.

## 11. Supply/envelope

- Original supply: 23
- Physical enemy envelope: 7
- Initial active Eggs: 4
- Maximum active Eggs: 4
- Maximum approaching Eggs: 2
- Hatch interval: 50 ticks

## 12. Species ranges

- Flippers: 0-4
- Tankers: 1-1
- Spikers: 1-2
- Pulsars: 2-2
- Fuseballs: 0-0

## 13. Starting Spike eligibility

ROM raw `$E0` is independently eligible for starting Spikes.

## 14. `$E0` host translation

The shared conversion `(0xF0 - raw) * Level.Depth / 224` resolves `$E0` to approximately `28.571428f` host height. This is classified as ROM-BACKED raw data plus PROJECT TRANSLATION host mapping.

## 15. All-lane initialization

Level reset initializes Spike lane state in all 16 playable lanes. Starting Spikes remain lane state and do not allocate original identities or physical enemy slots.

## 16. Spiker independent eligibility

The Level 20 selector satisfies 1-2 Spikers independently of starting Spike eligibility. Ordinary Spikers use the shared Egg/admission and ledger identities.

## 17. Dynamic Spike behavior

The existing shared Spiker/Spike lane-state model remains in use. Starting and dynamic growth share the same lane representation; no Level 20 Spike or Spiker actor was added.

## 18. Spike identity/state distinction

Starting and dynamic Spike geometry is lane state, not ordinary original supply. The 23-original supply and seven-slot envelope are independently modeled.

## 19. Tanker cargo

One Tanker carries two distinct Flipper cargo identities outside original supply. Cargo type `$01` is reused through the shared cargo ledger and release/reconstruction pipeline.

## 20. `$24` reusable strategy

The existing reusable `$24` / 2-3 repeating route is exposed semantically as `FlipTwoThreePattern`. The existing numeric route remains preserved through enum compatibility.

## 21. Ordinary Flipper route

Ordinary Level 20 Flippers use the reusable 2-flip/3-flip repeating program and shared Spike predicate/rim handoff.

## 22. Cargo route

Tanker cargo uses `TankerCargoMovementProgram.FlipTwoThreePattern` for natural, shot, and Super Zapper release paths, and re-entry uses the same route.

## 23. Shared rim handoff

Below-rim execution retains shared rim pursuit/lifecycle behavior; no Level 20 rim lifecycle was added.

## 24. Flipper/Tanker speed

Raw `$A6` resolves to the project translation `2.8125f` for ordinary Flippers and Tankers.

## 25. Spiker movement

Raw `$00` resolves to zero host movement. `Spiker` now accepts zero speed safely and does not impose an arbitrary tuning value.

## 26. Spiker projectile relation

Enemy-shot raw `$C0` remains host speed 3. The permanent test verifies `3 > 0`, preserving projectile-faster-than-Spiker behavior.

## 27. Spiker terminal conversion

Existing generic pending-supply and Tanker conversion behavior remains in use. No Level 20 conversion branch was created.

## 28. Pulsar configuration

Level 20 uses exactly 2 Pulsars, raw threshold `$28`, pulse beat `$04`, fixed movement 1, and deep-side 45/16 movement.

## 29. Pulsar threshold/movement

`$28` maps to approximately `357.52212f` using the existing named threshold helper and endpoint mapping. Medium Pulsar firing is disabled.

## 30. Fuseball absence

Minimum and maximum Fuseballs are zero. No Level 20 Fuseball actor or firing/pathway was added.

## 31. Firing

Medium holdoff is 23 ticks, actual enemy-shot capacity is 3, and raw shot speed `$C0` remains host 3. Flippers, Tankers, and Spikers share existing eligible firing gates. Pulsars remain disabled in medium mode.

## 32. Egg/admission

Level 20 uses existing Egg/admission, reserve, lane/direction sequence, and four-actor hatch configuration through the ROM-style selector.

## 33. Identity/ledger

Ordinary identities, cargo identities, Spikers, Pulsars, Tankers, and Spike lane state remain in their existing namespaces.

## 34. Reconstruction

Level 20 joins `UsesGenericRomDeathReconstruction`; existing unresolved identity and cargo re-entry behavior remains shared.

## 35. Completion/Spike behavior

Ordinary enemy identity/runtime state continues to drive completion. Spike geometry does not become an ordinary identity obligation or a forced all-Spikes-destroyed rule.

## 36. Natural progression

Level 19 now proceeds to Level 20 Approach and then Level 20 Playing.

## 37. Direct startup

Both `--start-level 20` and `--level 20` resolve to `LevelConfiguration.Level20Production`.

## 38. Terminal boundary

Level 20 is terminal. `LevelProgression.GetNextProductionLevel(Level20)` is null. Level 21 is unsupported and rejected.

## 39. Files changed

- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/RomPresentationMetadata.cs`
- `src/Tempest.Game/Rendering/AtariPresentationAdapter.cs`
- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Gameplay/Flipper.cs`
- `src/Tempest.Game/TempestGame.cs`
- Permanent test files under `tests/Tempest.Game.Tests/`
- This implementation report

## 40. Tests added/changed

- Added `Level20ProductionTests`
- Extended direct-start coverage through Level 20
- Updated terminal-boundary and unsupported-Level-21 assertions
- Updated repeated-shape, metadata, recording, CLI, and campaign tests

## 41. Shape 4 presentation regression

PASS: focused and full-suite Shape 4 effective-output coverage passed.

## 42. Prior repeated-shape regressions

PASS: repeated-shape 1/17, 2/18, 3/19, and 4/20 coverage passed.

## 43. Prior gameplay regressions

PASS: prior Level 17-19, Level 15, presentation, Tanker, rim, firing, ledger, and completion coverage passed within the full suite.

## 44. Level 15 seed-1982

No implementation change bypassed existing seed-1982 behavior. The relevant Level 15 and full-suite gates passed.

## 45. Levels 1-16 recording

PASS: `TEMP/GameplayRecordings/lvl1-16.json` ran to complete result:

- 35,350/35,350 ticks
- `RecordingCompleted`
- Ends at displayed Level 17 Playing
- Score 134,039
- 9 lives remaining

## 46. Level 17-origin recording

PASS: `TEMP/GameplayRecordings/lvl-17-test.json` ran to complete result:

- 2,609/2,609 ticks
- `RecordingCompleted`
- Ends at accepted Level 18 `PlayerDying` state
- Score 8,175
- 8 lives remaining

No recording file changed.

## 47. Focused tests

PASS:

- 36 Level 20/direct-start tests
- 182 repeated-shape/prior-level presentation tests

## 48. Full suite

PASS: 2,125 tests passed, 0 failed.

## 49. Release build

PASS: fresh non-incremental Release solution build succeeded with 0 warnings and 0 errors.

## 50. `git diff --check`

PASS: no whitespace errors.

## 51. Unresolved issues

- Manual gameplay and presentation acceptance remain pending.
- Easy/hard Level 20 variants are intentionally untouched.
- Level 21+ is untouched.
- No arcade-fidelity conclusion is claimed from automated tests alone.

## 52. Evidence classifications

- ROM-BACKED: Level 20 mapping, Shape 4 identity, palette index, wave/supply values, actor ranges, raw speeds, raw thresholds, and absence of medium Fuseballs.
- PROJECT TRANSLATION: C# host height/speed/projection mappings, threshold height conversion, and fixed tick conversions.
- DEVELOPMENT-ONLY: synthetic test scenarios and instrumentation.
- UNKNOWN: no automated test claims manual perceptual arcade fidelity.

## 53. Manual commands

Direct Level 20:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Optional overlay:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10 --background-opacity .5
```

Natural transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

## 54. Neutral observation checklist

- Observe canonical Shape 4 / Level 4 effective presentation.
- Observe cycle-1 palette and Level 20 HUD.
- Observe all 16 lanes beginning with the translated `$E0` Spike height.
- Observe Spikers independently present at the expected wave behavior.
- Observe Spiker interaction with existing starting Spike lanes.
- Observe dynamic Spike growth where encountered.
- Observe `$24` Flipper 2/3 directional pattern.
- Observe Tanker cargo using the same `$24` route.
- Observe Flipper/Tanker climb speed.
- Observe stationary/zero-translated Spiker movement behavior without assuming it is wrong.
- Observe Spiker projectiles moving faster than Spikers.
- Observe Pulsar deep/near-rim transition with `$28`.
- Observe Pulsar pulse/lane/rim behavior.
- Observe absence of Fuseballs.
- Observe Flipper/Tanker/Spiker firing pressure.
- Observe death/re-entry and reconstruction.
- Observe natural Level 19→20 progression.
- Observe direct Level 20 startup/restart.
- Observe Level 20 completion, including remaining Spike geometry where encountered.
- Observe terminal Level 20 with no Level 21.
- Observe no obvious Levels 1-19 regression.

## 55. Manual acceptance status

Pending. Automated implementation and validation are complete.

## 56. Final Git/worktree state

The implementation and required AI-Logs prompt/report are uncommitted. Protected reference and TEMP assets remain untouched.

## 57. Stage/commit/push

None.

## 58. Level 21+

Untouched and unreachable through natural/direct/recording paths.

## 59. Recommended next step

Use the direct Level 20, overlay, or natural 19→20 launch command above for manual gameplay and presentation acceptance.

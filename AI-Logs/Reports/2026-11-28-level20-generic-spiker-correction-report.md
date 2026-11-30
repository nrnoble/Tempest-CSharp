# Level 20 Generic Spiker Correction

Date: 2026-11-28

Status: **AUTOMATED VALIDATION PASS - MANUAL LEVEL 20 ACCEPTANCE PENDING**

## 1. Executive summary

The Level 20 candidate zero-Spiker-speed defect was corrected at the semantic
configuration boundary. Level 20 now uses ROM raw speed `$D0`, cracked magnitude
`1.5`, and bounded C# project translation `1.5f`. Eligible Spiker construction
requires positive finite movement. The existing player-shot and ledger paths
remain unchanged.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes at start
- Existing tracked modifications: present across the existing Level 20 candidate
  and unrelated campaign/presentation work
- Existing untracked candidate files included `Level20WaveSelection.cs`,
  `Level20ProductionTests.cs`, ROM/reference material, and prior AI-Logs
- Protected TEMP, UserData, Videos, recordings, screenshots, and ROM assets
  were preserved

## 3. Manual rejection evidence

**MANUAL REJECTION — LEVEL 20 ZERO-SPEED SPIKER CANDIDATE**

Neal observed that Level 20 Spikers remained at the deep end, never climbed or
grew, ordinary Blaster shots did not resolve them, Super Zapper did, and a
remaining-Spiker-only wave could become unwinnable. This candidate behavior was
not manually accepted.

## 4. Root-cause investigation authority

The immediate authority was
`AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`.
The completed Level 20 bounded implementation report and relevant Level 17-19,
Level 7, Level 9, Level 11, Level 15, and Level 16 authorities were checked.

## 5. ROM/MAME eligibility reconciliation

- Levels 1-3: no Spikers
- Levels 4-16: Spikers eligible
- Levels 17-19: no Spikers
- Level 20: Spikers eligible
- ROM and MAME boundary evidence agree for these supported levels

Levels 17-19 retain 0/0 minimum/maximum configuration and no production Spiker
actor. Later unsupported levels were not implemented.

## 6. Active versus dormant speed semantics

The new `ActiveSpikerSpeedResolver` distinguishes feature eligibility from raw
ROM payload data. Dormant levels return no active speed requirement and do not
instantiate actors. Eligible levels must resolve positive finite ROM magnitude
and positive finite host translation.

## 7. Level 20 incorrect candidate path

The existing candidate selected the wrong Level 20 raw row `$00` and exposed
`MediumSpikerSpeed = 0f`. It also relaxed the `Spiker` constructor to accept
zero safely. That combination created the stationary-deep-end behavior.

## 8. Correct Level 20 raw row/value

Level 20 now declares ROM raw Spiker speed `$D0`, in the applicable `$15-$20`
speed-range row.

## 9. ROM crack_speed result

The generic resolver maps `$D0` to cracked pair `$FE80`. The signed 8.8
magnitude is `1.5`.

## 10. Effective host translation

Level 20 host speed is `1.5f`. This is classified as a bounded
**PROJECT TRANSLATION** of ROM magnitude `1.5` into C# depth units per equivalent
active update, not a claim of exact arcade timing.

## 11. Generic active-Spiker resolver design

`ActiveSpikerSpeedResolver.Resolve`:

- accepts eligibility, raw ROM speed, and project translation
- returns no active requirement for an ineligible level
- cracks supported ROM pairs to positive fixed-point magnitudes
- rejects zero/nonfinite/negative project translation for eligible actors

The correction does not create a Level 20 actor or movement branch in
`Spiker.Update`.

## 12. Zero-active-speed validation boundary

The `Spiker` constructor now rejects zero, negative, NaN, and infinite speeds.
Development-only and prior-level positive overrides remain unaffected. No
eligible production actor can be constructed with a nonpositive/nonfinite speed.

## 13. Prior accepted-level preservation

No accepted Level 4-16 numeric behavior was changed. Level 7 and Level 9
calibration paths remain intact. Level 11-16 shared lifecycle policies remain
unchanged.

## 14. Levels 17-19 ineligibility preservation

Levels 17-19 remain no-Spiker configurations. Existing permanent tests and
recording coverage continue to protect their actor-free behavior.

## 15. Level 20 movement correction

Level 20 production construction now supplies `1.5f` through the resolver-backed
configuration seam. The shared `Spiker.Update` Building phase advances height
positively.

## 16. Spike growth result

The new Level 20 test advances a Spiker through the Building state and verifies
that its lane receives positive persistent Spike height.

## 17. Retreat result

The movement test verifies shared retreat to `ReturnedToReserve` and height
return to zero after continued updates.

## 18. Firing result

No firing branch was changed. Existing shared firing/pending-supply behavior
remains intact, and focused Level 7/9/15/16/20 tests passed.

## 19. Projectile-relative-speed result

Level 20 projectile host movement remains `3.0f`. The deterministic test
performs one Spiker active update and one enemy-bullet active update and verifies
`3.0 > 1.5`.

## 20. Ordinary-shot destroyability result

No player-shot collision code was changed. The focused test verifies positive
Spiker height and the ordinary `Shot`/`Spiker.IsHitBy` same-lane hit condition.
The result is classified as correction of movement consequence, not collision
defect.

## 21. Super Zapper preservation

No Super Zapper target, damage, or charge code was changed. Focused
`SuperZapperTests` passed.

## 22. Completion-deadlock regression

Completion accounting was not weakened. The new ledger test verifies an active
Spiker original remains unresolved until it is marked normally destroyed, and
the existing `CheckForLevelComplete` mixed ledger still requires `spikers.Count`
and unresolved identities to clear.

## 23. Terminal conversion result

No terminal conversion code was changed. Existing Level 15/16/20 terminal
conversion and pending-supply tests passed in the focused set.

## 24. Death/reconstruction result

No reconstruction code was changed. Existing identity, ledger, and
reconstruction tests passed in the focused set.

## 25. Files changed

Correction work changed:

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/ActiveSpikerSpeedResolver.cs`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- this prompt/report pair

The prompt artifact is
`AI-Logs/Prompts/2026-11-28-level20-generic-spiker-correction-prompt.md`.

## 26. Tests added/changed

`Level20ProductionTests` now covers:

- raw `$D0`
- cracked `$FE80`/`1.5`
- host `1.5f`
- positive construction invariant
- positive climb/growth/retreat
- ordinary shot hit condition
- projectile lead
- unresolved Spiker ledger resolution

The previous zero-movement expectation was removed.

## 27. Focused Level 4-16 regression

The bounded focused run passed **212 tests** covering Level 20, Level 7/9
Spikers, Level 15/16 production, Level 17-19 production, enemy destruction,
and Super Zapper.

## 28. Focused Level 17-19 regression

Level 17, 18, and 19 production tests passed, preserving no-Spiker
configurations and existing presentation/wave behavior.

## 29. Level 20 focused result

All 15 directly scoped `Level20ProductionTests` passed.

## 30. Level 20 non-Spiker freeze result

No unrelated Level 20 presentation, palette, starting-Spike, Flipper, Tanker,
Pulsar, firing, or progression code was changed.

## 31. Levels 1-16 recording result

**PASS**: unmodified `TEMP/GameplayRecordings/lvl1-16.json`
completed 35350/35350 ticks with `RecordingCompleted`, score 134039, lives 9,
and no remaining frames.

## 32. Level 17-origin recording result

**PASS**: unmodified `TEMP/GameplayRecordings/lvl-17-test.json`
completed 2609/2609 ticks with `RecordingCompleted`, and ended at the accepted
Level 18 PlayerDying checkpoint with score 8175 and lives 8.

## 33. Full-suite result

**PASS**: 2129 passed, 0 failed, 0 skipped, with VSTest hang timeout
`--blame-hang-timeout 10m`.

## 34. Release-build result

**PASS**: fresh non-incremental Release build succeeded with 0 warnings and
0 errors.

## 35. git diff --check

**PASS**: no whitespace errors.

## 36. Evidence classifications

- ROM raw `$D0`, pair `$FE80`, and magnitude `1.5`: **ROM-BACKED**
- C# `1.5f` host depth translation: **PROJECT TRANSLATION**
- Rejected stationary Level 20 behavior: **MAME/MANUAL OBSERVED**
- Existing Level 4-16 behavior: **PROJECT DECISION / accepted calibration**
- Levels 17-19 ineligibility: **ROM-BACKED and MAME-RECONCILED**
- Level 21+ and later behavior: **UNKNOWN / untouched**

## 37. Manual launch commands

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Natural progression alternative:

```text
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

## 38. Neutral observation checklist

- Observe Level 20 Spikers advancing from the deep end instead of remaining
  stationary.
- Observe Spikers growing/interacting with Spike lanes through normal shared
  behavior.
- Observe ordinary Blaster shots destroying Spikers after they enter combat
  space.
- Observe Spiker projectiles visibly pulling ahead of firing Spikers.
- Observe retreat and repeated lifecycle behavior.
- Observe remaining-Spikers-only cases remaining completable without Super
  Zapper.
- Observe Super Zapper still resolving Spikers normally.
- Observe terminal Spiker conversion where encountered.
- Observe starting Spikes, Flippers, Tankers, Pulsars, firing pressure,
  presentation, and progression remain unchanged.
- Observe no regression in Levels 4-16 or Spiker-free Levels 17-19.

## 39. Manual acceptance status

**PENDING**. Automated correction is complete, but only Neal's manual gameplay
acceptance establishes final Level 20 behavior.

## 40. Remaining uncertainties

- Manual climb/growth perception at real rendering speed
- Manual ordinary-shot destroyability in live gameplay
- Manual projectile lead perception
- Manual remaining-Spikers-only completion path
- Manual Terminal conversion feel

No unresolved automated implementation defect was found.

## 41. Final Git/worktree state

Final branch: `master`

HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`

Upstream: `origin/master`, ahead/behind `0/0`

No staged changes. Existing candidate tracked modifications and untracked
candidate artifacts remain in the worktree. Protected recordings, ROM/reference
material, TEMP, and user assets were not modified.

## 42. Stage/commit/push

None. Nothing was staged, committed, or pushed.

## 43. Level 21+

Untouched. Level 21 and later unsupported progression remain outside this
correction.

## 44. Recommended next step

Run the manual Level 20 command, use the neutral observation checklist, and
only after explicit Neal acceptance update durable behavior/specification
documentation to claim Level 20 acceptance.

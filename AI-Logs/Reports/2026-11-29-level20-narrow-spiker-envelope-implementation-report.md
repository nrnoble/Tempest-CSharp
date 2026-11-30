# Level 20 Narrow Spiker Envelope Implementation

Date: 2026-11-29

Status: **PASS - automated narrow implementation and validation complete; manual Level 20 acceptance pending**

## Supersedes

- The implementation-readiness conclusion that the Spiker envelope should be applied globally.
- The assumption that accepted Levels 4-16 should adopt the Level 20 ROM-envelope policy.

## Does not supersede

- Level 20 `$D0` / `1.5f`.
- Eligibility 1-2.
- `$E0` starting Spike state.
- Ordinary destroyability.
- Projectile lead.
- Rollback restoration.
- Levels 1-19 accepted behavior.
- The campaign-profile baseline.

## 1. Executive summary

Implemented a narrow, opt-in Level 20 Spiker lifecycle envelope. Level 20
selects `RomNearRim` through immutable level configuration; `ExistingAccepted`
remains the default for earlier levels. The shared `Spiker` actor applies the
selected policy, but contains no displayed-level branch.

The implementation adds a named ROM-coordinate seam, deterministic shortest
lane selection, near-rim clamp/hop-return behavior, and pending-supply routing.
It preserves the existing legacy lifecycle and synthetic retreat branch for
earlier supported levels.

## 2. Prompt preflight

- Exactly one standalone `TEMPEST-END-LEVEL20-NARROW-SPIKER-ENVELOPE-IMPLEMENTATION-COMPLETE` token was verified.
- Bounded implementation scope was preserved.
- Level 20 was the only gameplay candidate.
- Levels 1-19 remained the frozen compatibility zone.
- Level 21+ remained unsupported.
- Accepted earlier contracts were not rewritten.
- Manual Level 20 acceptance remains pending.
- No commit or push was authorized.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked and untracked candidate work was present.
- The rollback/current Level 20 state was consistent with the prompt checkpoint.
- Protected TEMP recordings, UserData, Videos, ROM/reference material, and private scratchpads were preserved.

## 4. Current checkpoint

The implementation retained:

- Levels 1-19 accepted behavior.
- Level 20 candidate state.
- Shape 4 presentation.
- Level 20 1-2 Spiker eligibility.
- Raw `$D0`, cracked pair `$FE80`, and host `1.5f`.
- Ordinary destroyability and projectile lead.
- `$E0` starting lane Spike state.
- Rejected broad lifecycle removal.
- Exact campaign profile baseline.
- Level 21+ unsupported state.

## 5. Authority/freshness classification

- Frozen-controls investigation: **CURRENT implementation authority**.
- Authority/freshness hardening: **CURRENT process authority**.
- Campaign-profile infrastructure: **CURRENT regression authority**.
- Rollback report: **CURRENT restoration authority**.
- Speed/destroyability correction: **CURRENT** for `$D0`, `1.5f`, positive movement, ordinary destruction, and projectile lead.
- Maximum-height investigation: **HISTORICAL ONLY**.
- Rejected global maximum-height correction: **REJECTED**.

## 6. Supersedes/does-not-supersede

This implementation supersedes only the open implementation recommendation for
a global or generic envelope. It does not supersede current Level 20 speed,
eligibility, starting Spike, destroyability, projectile, rollback, or frozen
earlier-level findings.

## 7. Frozen compatibility zone

Levels 1-19 remained on `ExistingAcceptedEnvelope`. The implementation does not
add a displayed-level check inside `Spiker.Update`.

## 8. Accepted-contract inventory

Before editing, the relevant contract areas included:

- Levels 4-16 Spikers.
- Level 7 admission/firing/projectile behavior.
- Level 9 speed/projectile behavior.
- Levels 11-16 terminal lifecycle.
- Level 15 control/soak behavior.
- Levels 17-19 ineligibility.
- Ordinary shot destruction.
- Super Zapper.
- Identity/reconstruction/completion.
- Campaign recordings.

No accepted contract expectation was rewritten.

## 9. Level 20 strategy design

Level 20 opts into `RomNearRim`. The policy removes the legacy
`Growth > 100` retreat decision only for that policy. The shared actor still
owns identity, movement, Spike growth, combat, and ledger behavior.

## 10. Maintainable C# representation

Added:

- `SpikerLifecyclePolicy.ExistingAccepted`
- `SpikerLifecyclePolicy.RomNearRim`
- `LevelConfiguration.SpikerLifecycle`
- `Level20RomEnvelopeMapper`

The representation is semantic and reusable. It does not copy P-code layout or
6502 storage aliases.

## 11. Default earlier-level policy

Every earlier configuration defaults to `ExistingAccepted`. This preserves its
existing upper cutoff, `Growth > 100` retreat callback, and firing behavior.

## 12. Level 20 opt-in configuration

`LevelConfiguration.Level20Production` now sets
`SpikerLifecycle = SpikerLifecyclePolicy.RomNearRim`.

## 13. ROM-to-host mapping

`Level20RomEnvelopeMapper` maps the ROM `$20-$F2` interval into C# rimward depth:

- `$20`: deep/reversal 0.
- `$F0`: hop/return `396.190476f`.
- `$F1`: zero-lane seed `398.095245f`.
- `$F2`: near-rim 400.

The seam uses ROM semantic endpoints and C# depth, is finite and validated, and
does not copy Level 15 constants or derive values from screenshots.

## 14. Speed preservation

Level 20 remains:

- Raw `$D0`.
- Cracked pair `$FE80`.
- ROM magnitude `1.5`.
- Host speed `1.5f`.
- Enemy projectile `3.0f`.

## 15. Starting Spike interaction

All 16 lanes remain initialized to `$E0` / `28.571428f`. Actor height and
lane-tip height remain separate; the starting tip seeds persistent lane state
and does not cap actor height.

## 16. Near-rim behavior

The Level 20 policy clamps overshoot at the named `$F2` host boundary, selects
a lane, and maps the hop return to `$F0`. It does not use legacy random retreat
as its maximum authority.

## 17. Lane selection

`Level20RomEnvelopeMapper.SelectShortestAcceptableLane` scans persistent lane
Spike state, substitutes a mapped seed for a missing/zero lane, chooses the
shortest acceptable lane, and uses lower lane index for deterministic ties.

## 18. One/two-Spiker behavior

The policy operates per actor and preserves independent identity and height.
Both actors use the same persistent lane state without allocating replacement
Spiker representations.

## 19. Pending-positive continuation

When the Level 20 envelope reaches near-rim with pending generic originals,
the live Spiker keeps building and retains `OriginalSlotId`.

## 20. Pending-zero conversion

When pending generic originals are exhausted, the existing retreat endpoint
routing can use existing in-place conversion. The implementation wires the
Level 20 policy into the existing Tanker conversion path rather than inventing
a duplicate identity.

## 21. Identity/ledger preservation

No ledger or reconstruction behavior was weakened. Ordinary destruction and
completion accounting remain unresolved-identity obligations.

## 22. Ordinary destroyability

No collision or hitbox code changed. Candidate tests continue to prove normal
same-lane shot destruction for positive-height Level 20 Spikers.

## 23. Projectile relationship

The existing `3.0f > 1.5f` invariant remains.

## 24. Completion/deadlock protection

No timeout purge, completion waiver, or Super-Zapper-only resolution was added.
Unresolved identities remain in the ledger; pending-zero conversion remains
available.

## 25. Level 20 non-Spiker freeze

No presentation, palette, HUD, Shape 4, Flipper, Tanker, Pulsar, or unrelated
progression behavior was changed.

## 26. Production files changed

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs`
- `src/Tempest.Game/TempestGame.cs`

## 27. Tests added/changed

Expanded `Level20ProductionTests` with policy selection, Level 20 mapping,
starting-tip climb, near-rim reach, deterministic lane ties, pending-positive
continuation, pending-zero terminal routing, and independent actor coverage.

No accepted-contract test expectation was changed.

## 28. Focused Level 20 candidate result

PASS: 22/22 Level 20 candidate tests passed.

## 29. Immutable accepted-contract result

PASS: 507 bounded earlier-level/shared-contract tests passed.

## 30. Campaign-profile result

PASS: all 32 checkpoints matched.

## 31. First mismatch details

No campaign-profile mismatch occurred.

## 32. Level 17-origin recording

PASS:

- 2,609/2,609 frames consumed.
- `RecordingCompleted`.
- Accepted Level 18 `PlayerDying`.
- Score 8175.
- Lives 8.

## 33. Broader focused result

PASS: 431 broader Level 20/shared-system tests passed.

## 34. Full-suite result

PASS: 2,141 tests passed, 0 failed, 0 skipped.

## 35. Release-build result

PASS: fresh non-incremental Release build succeeded with 0 warnings and 0 errors.

## 36. `git diff --check`

PASS: no whitespace errors.

## 37. Profile file unchanged

PASS: `tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json` has no diff.

## 38. Source recording unchanged

PASS: `TEMP/GameplayRecordings/lvl1-16.json` has no diff.

## 39. Evidence classifications

- ROM `$20`, `$F0`, `$F1`, `$F2`, lane selection, pending, and conversion: **ROM-BACKED**.
- C# 400-depth mapping and 396.190476/398.095245 intermediate values: **PROJECT TRANSLATION**.
- Level 20 MAME near-rim defect evidence: **ARCADE-OBSERVED/MANUAL**.
- Earlier levels: **PROJECT DECISION / accepted compatibility**.
- Synthetic test placement and lane setup: **DEVELOPMENT ONLY**.
- Rejected global envelope: **REJECTED**.

## 40. Manual launch commands

Direct Level 20:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Natural transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

## 41. Neutral observation checklist

- Observe Level 20 Spikers climbing substantially above the former lower/middle-tube ceiling.
- Observe them reaching just below the rim.
- Observe starting Spike lanes and dynamic growth behaving normally.
- Observe one- and two-Spiker cases remaining coherent.
- Observe lane transitions at near-rim.
- Observe ordinary Blaster shots destroying low and high Spikers.
- Observe Spiker projectiles pulling ahead.
- Observe pending-supply continuation and terminal conversion.
- Observe remaining-Spiker-only completion without Super Zapper.
- Observe Super Zapper unchanged.
- Observe unrelated Level 20 gameplay and presentation unchanged.
- Observe no obvious regression in Levels 1-19.

## 42. Manual acceptance status

Manual Level 20 gameplay acceptance remains pending.

## 43. Final Git/worktree state

- Branch: `master`.
- Existing tracked candidate modifications remain in place.
- Existing untracked artifacts remain in place.
- New implementation and required AI-Log files are uncommitted.
- Protected reference and gameplay assets were not modified.

## 44. Stage/commit/push

No staging, commit, or push occurred.

## 45. Level 21+

Untouched and unsupported.

## 46. Recommended next step

Neal should run the Level 20 launch command and use the neutral observation
checklist. No durable documentation should claim Level 20 acceptance until
manual gameplay acceptance is explicitly established.

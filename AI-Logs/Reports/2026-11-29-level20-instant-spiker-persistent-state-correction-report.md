# Level 20 Instant-Spiker Persistent-State Correction

Date: 2026-11-29

Status: **PASS - Automated correction complete; manual Level 20 gameplay acceptance remains pending**

## 1. Executive summary

The bounded Level 20 `RomNearRim` policy now separates persistent Spike-tip
state from actor state. The special source-lane `Height - 4` write and
immediate hop-side destination `$F1` seed have been removed. Source tips use
normal actor-versus-tip comparison, hop destinations remain read-only during
the hop, and zero destinations are seeded and compared on their first normal
update. Existing accepted earlier-level behavior remains policy-gated.

## 2. Prompt preflight

- Exactly one valid standalone completion token was verified:
  `TEMPEST-END-LEVEL20-INSTANT-SPIKER-PERSISTENT-STATE-CORRECTION-COMPLETE`.
- Scope was bounded to Level 20 `RomNearRim`.
- Levels 1-19 remained frozen.
- Level 21+ remained unsupported.
- The negative fixture was preserved unchanged.
- `lvl1-16.json` and its profile were preserved unchanged.
- No commit or push was authorized.
- Manual Level 20 acceptance remained pending.
- No interactive game launch or visual analysis was performed.

## 3. Starting Git/worktree state

- Branch: `master`
- Tracking: `origin/master`
- HEAD: `35f63b7`
- Ahead/behind: `0/0`
- Existing tracked modifications were present across campaign, presentation,
  Level 20, and test files.
- Existing untracked prompts, reports, candidate source/tests, and local
  reference material were present.
- Protected TEMP recordings, UserData, Videos, ROM/reference material, and
  private scratchpads were preserved.

## 4. Authority/freshness classification

- Byte trace and the no-write/no-seed transition findings:
  **CURRENT ROM-BACKED IMPLEMENTATION AUTHORITY**.
- The previous bounded correction report:
  **BLOCKED - NO IMPLEMENTATION**.
- Existing campaign/profile and Levels 1-19 behavior:
  **accepted project/compatibility authority**.
- Synthetic seam tests and replay-state assertions:
  **DEVELOPMENT-ONLY**.
- No arcade/manual Level 20 acceptance is claimed.

## 5. Supersedes/does-not-supersede

### Supersedes

- Level 20 `RomNearRim` source-lane `Height - 4` writes performed solely at
  `$F2`.
- Immediate zero-destination `$F1` seeding during `spiker_hop`.
- Tests that treated those transition semantics as acceptable.

### Does not supersede

- Rapid re-hop as ROM-valid.
- `$F0` actor return.
- `$F1` zero-lane seed.
- `$F2` near-rim trigger.
- Level 20 speed `$D0` / `1.5f`.
- Projectile `3.0f`.
- Level 20 Spiker eligibility 1-2.
- Starting Spike `$E0`.
- Ordinary destroyability.
- Identity/ledger, reconstruction, pending-supply, terminal conversion,
  completion, and Super Zapper behavior.
- Ordinary-Flipper correction, composition, cargo, and Shape 4 presentation.
- Levels 1-19 accepted behavior.
- Accepted campaign recording/profile.

## 6. Frozen compatibility zone

`ExistingAccepted` remains unchanged for earlier levels. Only
`RomNearRim` and helpers selected exclusively by that policy were changed.

## 7. Byte-trace authority

The local disassembly trace established:

- `$F2` triggers the hop branch but does not write persistent source state.
- Source-tip state uses the normal `$F1`/actor-versus-tip update.
- `spiker_hop` reads but does not write destination tips.
- `$F1` is a next-update seed for a zero lane.
- `$F0` belongs to the actor.
- Immediate re-hop is ROM-valid with ordinary movement.

## 8. Previous C# mismatches

The prior C# mismatch was:

- source lane received `Height - 4` solely at `$F2`;
- zero destination received the mapped `$F1` directly inside the hop;
- the hop-side transition was mixed into persistent lane ownership.

## 9. Corrected source-tip semantics

A named `UpdatePersistentSpikeTip` helper now applies:

1. zero tip seeds from mapped `$F1`;
2. actor height below tip replaces the tip with actor height;
3. actor at/above tip preserves the persistent tip.

Both coordinates grow rimward in C#, so the host comparison is actor `< tip`,
preserving C# orientation instead of blindly copying 6502 opcode direction.

## 10. Corrected nonzero-destination semantics

The hop selects a destination and assigns the actor lane and phase/lane state.
It does not write or seed the destination tip. A later normal update may apply
the normal comparison and preserve or replace that tip.

## 11. Corrected zero-destination semantics

A zero destination remains zero through the hop. The actor receives `$F0`; on
the next normal update of that lane, a zero tip seeds `$F1`, then normal
actor-versus-tip comparison runs. In the concrete `$F0 < $F1` case, `$F0`
replaces the transient seed.

## 12. `$F1` timing

`$F1` is no longer applied in `spiker_hop`. It is applied only by normal
post-hop source/destination update logic.

## 13. `$F0` ownership

`$F0` remains the actor return position. It is not copied directly to persistent
lane state by the hop. Persistent state may receive it only through the next
normal comparison.

## 14. Rapid re-hop preservation

No cooldown, timer, delay, forced retreat, speed change, or random suppression
was added. The hop flag only ensures the next normal update compares `$F0`
before movement; it does not block subsequent hops.

## 15. Semantic helper design

Production changes use:

- `Level20RomEnvelopeMapper.UpdatePersistentSpikeTip(...)`
- existing `SelectShortestAcceptableLane(...)`
- a narrow `romHopReturnPendingNormalComparison` actor state in `Spiker`
- normal update handling for zero-tip seeding and comparison

## 16. Production files changed

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs`

No presentation or earlier-level policy file was changed for this correction.

## 17. Tests added/changed

Expanded `tests/Tempest.Game.Tests/Level20ProductionTests.cs` with focused:

- source actor-versus-tip comparison;
- zero source `$F1`/`$F0` comparison;
- nonzero destination hop preservation;
- zero destination hop preservation and next-update seed;
- rapid re-hop;
- negative named-recording replay and deterministic near-rim fill invariant.

## 18. Direct semantic results

PASS: 6/6 direct and negative semantic tests passed.

## 19. Negative fixture result

PASS: `lvl-20-instantSpikers.json` loaded and replayed to tick 400 twice.
Both runs reached the same 400-boundary state and persistent-Spike inventory.
The test observed no invalid sequential near-rim lane-fill accumulation in the
bounded window.

## 20. Changed downstream state/telemetry

The corrected replay is expected to change downstream persistent lane state and
timing compared with the defective state. No old tick or score telemetry was
used as an acceptance oracle.

## 21. Level 20 envelope freeze

PASS: 33/33 `Level20ProductionTests` passed, including near-rim, rapid hop,
destroyability, projectile lead, pending behavior, and terminal conversion.

## 22. Selector/composition/cargo freeze

PASS: Level 20 production tests passed and the accepted ordinary-Flipper,
Tanker cargo, Spiker, Pulsar, and composition behavior remained unchanged.

## 23. Accepted-contract result

PASS: 160/160 tests with `Spiker` in the fully-qualified name passed.

## 24. Campaign-profile result

PASS: 58/58 campaign/profile and gameplay-recording tests passed.
The 32 Level 1-16 campaign checkpoints remain exact.

## 25. Level 17-origin recording

PASS: the accepted 2,609-frame Level 17-origin outcome remains:

- `RecordingCompleted`
- Level 18 `PlayerDying`
- score `8175`
- lives `8`

This result was unchanged in the campaign/profile recording test group.

## 26. Broader focused result

PASS: all relevant Level 20, campaign/profile, gameplay-recording, and Spiker
focused groups passed.

## 27. Full-suite result

PASS: 2152/2152 tests passed, 0 failed, 0 skipped.

## 28. Release-build result

PASS: fresh non-incremental Release build succeeded with
`0 Warning(s)` and `0 Error(s)`.

## 29. `git diff --check`

PASS: no whitespace errors.

## 30. Bug fixture unchanged

PASS: SHA-256 remained:
`E82176366F89060C043B9789752312F8575ADEDB45FE90C2FB6D72A8B1D3F9B4`.

## 31. Accepted-good recording/profile unchanged

PASS: campaign recording SHA-256 remained:
`753BE87494690F73BAAB87B0B972EFF2DC7ABFC6EF6AD48117735F1E12E5978A`.

PASS: profile SHA-256 remained:
`E744E55A133B63BA840F1DA41C6EEC741C03A954089F23B9B69210C7BE286C86`.

## 32. Evidence classifications

- ROM instruction flow and memory ownership: **ROM-BACKED**
- C# tip helper and coordinate translation: **PROJECT TRANSLATION**
- Synthetic tests: **DEVELOPMENT-ONLY**
- Negative replay reproduction: **DEVELOPMENT-ONLY**
- Level 20 manual result: **UNKNOWN** until accepted
- Earlier levels: **PROJECT DECISION / accepted compatibility**

## 33. Remaining uncertainties

- Manual arcade comparison of the corrected persistent growth remains pending.
- The exact recorded downstream timing is allowed to change.
- No further Level 20 behavior was retuned.

## 34. Manual commands

Direct Level 20:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Bug-fixture playback:

```text
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

## 35. Neutral observation checklist

- Repeated near-rim hops no longer leave many lanes filled near the rim.
- Persistent Spike growth remains gradual/natural.
- Rapid Spiker hopping occurs only through ordinary movement.
- Near-rim reach remains correct.
- Spikers remain normally destroyable.
- Projectile lead remains correct.
- Enemy composition and Tanker cargo remain normal.
- Wave completion remains normal.
- No unrelated Level 20 or earlier-level regression is observed.

## 36. Manual acceptance status

Manual Level 20 gameplay acceptance remains pending.

## 37. Final Git/worktree state

- Branch: `master`
- HEAD: `35f63b7`
- Existing tracked/untracked candidate work remains.
- This correction changed two production files and one test file.
- Required prompt/report files are present.
- No source recording or profile was modified.

## 38. Stage/commit/push

No staging, commit, or push occurred.

## 39. Level 21+ untouched

Level 21+ remains unsupported and untouched.

## 40. Recommended next step

Neal should manually run the direct Level 20 command and the bug-fixture
playback command, then decide whether to accept or revise the bounded
persistent-state correction.

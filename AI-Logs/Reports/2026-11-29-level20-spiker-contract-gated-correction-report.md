# Level 20 Spiker Contract-Gated Correction

Date: 2026-11-29

Status: **PASS - Automated Level 20 correction complete; manual Level 20 gameplay acceptance remains pending**

## 1. Executive summary

The bounded Level 20 Spiker correction applied ROM-backed persistent-state ownership to the
`RomNearRim` lane-hop lifecycle. The hop no longer writes the source lane or seeds a destination
lane directly. A hop return is completed by the next ordinary update through actor-versus-tip
state handling, preserving functional dynamic Spike state and collision behavior. Contract 8
changed from FAIL to PASS, and 2158/2158 solution tests passed.

## 2. Prompt preflight

- Exactly one valid standalone token was verified:
  `TEMPEST-END-LEVEL20-SPIKER-CONTRACT-GATED-CORRECTION-COMPLETE`.
- Scope was limited to Level 20 instant sequential lane-fill correction.
- Levels 1-19 remained frozen.
- Level 21+ remained untouched.
- No new Spiker behavior, lifecycle mode, or behavioral class was added.
- Both negative fixtures remained immutable.
- Manual Level 20 acceptance remains pending.
- No interactive game launch or screenshot/video analysis was performed.
- No commit or push was authorized or performed.

The prompt was saved to
[2026-11-29-level20-spiker-contract-gated-correction-prompt.md](../Prompts/2026-11-29-level20-spiker-contract-gated-correction-prompt.md).

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b7`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked and untracked work was preserved.
- Protected TEMP recordings, UserData, Videos, ROM/reference material, and private scratchpads
  were not modified.

## 4. Authority/freshness classification

- Byte-level ROM transition facts: **ROM-BACKED**.
- Existing accepted campaign/profile infrastructure: **PROJECT AUTHORITY**.
- Production C# persistent-tip integration: **PROJECT TRANSLATION**.
- Fundamental contract tests: **DEVELOPMENT-ONLY** oracle material.
- Negative fixtures: immutable diagnostic fixtures, not manual acceptance oracles.
- Manual Level 20 result: **UNKNOWN** until Neal performs manual acceptance.

## 5. Supersedes/does-not-supersede

### Supersedes

- Instant-fill production behavior that wrote hop-source/destination persistent state directly.
- The assumption that helper-level ROM semantics alone are sufficient without production
  lifecycle integration.
- Interpretation of “near the rim” as a new Level 20 behavior or lifecycle mode.

### Does not supersede

- Fundamental Spiker behavior.
- Byte-level `$F0/$F1/$F2` evidence.
- Level 20 speed, composition, cargo, and presentation.
- Ordinary-Flipper correction.
- Levels 1-19 accepted behavior.
- Both negative fixtures.
- Campaign-profile infrastructure.
- Authority and freshness rules.

## 6. Manual new-behavior clarification

“Near the rim” remains a descriptive spatial observation. It does not create a new lifecycle,
authorize rim contact or rim parking, or establish a distinct actor behavior class. The
correction retains ordinary below-rim Spiker behavior.

## 7. Frozen compatibility zone

Only `SpikerLifecyclePolicy.RomNearRim` behavior in the Level 20 opt-in seam was changed.
Earlier `ExistingAccepted` policies were not changed. Level 21+ remains unsupported.

## 8. Starting contract matrix

- Contract 1: PASS
- Contract 2: PASS
- Contract 3: PASS
- Contract 4: PASS
- Contract 5: PASS
- Contract 6: PASS
- Contract 7: PASS
- Contract 8: FAIL
- Contract 9: PASS
- Contract 10: PASS

Only Contract 8 was failing before the correction.

## 9. Production lifecycle/update-order analysis

The ordinary climb grows the actor and persistent lane state, reaches the Level 20 near-rim
threshold, and selects a destination lane. The prior implementation wrote source lane state
directly during the hop and also seeded or overwrote destination state on the hop side.

The corrected order is:

1. Ordinary Building update advances the actor.
2. The source lane participates in normal persistent growth before threshold.
3. Near-rim threshold selects a destination.
4. The destination and source persistent tips are not transferred or rewritten by the hop.
5. `$F0` becomes actor-only return position.
6. The next ordinary Building update owns zero-tip seeding and actor-versus-tip comparison.
7. Normal movement resumes.

## 10. Exact integration defect

The defect was that persistent lane ownership was mixed into the hop transition:
`Height - 4` was written to the source lane at `$F2`, and destination state was seeded during
`spiker_hop`. This produced repeated hop-side near-rim persistent values.

## 11. Correction design

The production correction adds narrow post-hop normal-comparison state to `Spiker` and a mapper
helper that applies persistent tip state only on the next ordinary update. Hop-side destination
selection remains read-only.

## 12. Source-lane state

The hop no longer writes `Height - 4` to the source lane. Ordinary growth remains responsible
for source lane growth before the threshold.

## 13. Destination-lane state

The hop preserves nonzero destination state and leaves a zero destination zero. No destination
tip is seeded or copied from actor `$F0` in the hop.

## 14. Dynamic functional Spike creation

Dynamic persistent state continues through real `Spiker.Update` and `Level.Spikes`. Functional
Spike collision remains through existing `Spike.IsHitBy` and `TempestGame` shot collision.

## 15. Progressive growth

Ordinary Building updates produce progressive source lane growth before hop transition. The
post-hop first update applies normal persistent comparison before movement resumes.

## 16. Functional collision

Contract 3 remained PASS: production shot collision found a functional Spike, shortened it,
and removed the shot.

## 17. Spike rim invariant

Contract 4 remained PASS. No persistent Spike tip equals or exceeds the near-rim boundary
during the contract scenario.

## 18. Actor rim invariant

Contract 5 remained PASS. Spiker height remains below the actual gameplay near-rim boundary
and the hop return uses the finite `$F0` height.

## 19. Instant-fill correction

Contract 8 changed to PASS after the hop-side source/destination writes were removed and
post-hop state ownership was integrated into normal update.

## 20. Rapid-hop handling

No artificial cooldown, timer, growth limit, speed reduction, forced retreat, or playback
condition was added. Subsequent hops remain controlled by ordinary actor movement and
persistent state.

## 21. Starting-Spike distinction

Starting `$E0` lane state remains snapshot-distinguishable from dynamic growth. Contract 10
remained PASS.

## 22. Production files changed

- [src/Tempest.Game/Gameplay/Spiker.cs](../src/Tempest.Game/Gameplay/Spiker.cs)
- [src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs](../src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs)

## 23. Test files changed

No test file was changed by the final correction. The existing permanent fundamental contract
suite remained intact.

## 24. Contract tests before/after

- Before: 38 PASS, 1 FAIL - Contract 8.
- After: 39 PASS, 0 FAIL.

## 25. Both negative fixture results

### Instant-fill fixture

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

- Boundary 400 reached deterministically.
- Completion reason: `RequestedBoundaryReached`.
- Replay did not establish the Contract 8 failure.

### No-Spike fixture

`TEMP\GameplayRecordings\Tests\lvl-20-InvisibleSpikes.json`

- Boundary 400 reached deterministically.
- Active Spike state remained present.
- Replay did not exhibit the rejected rim-stranded/no-Spike result.

Both fixture files were unchanged.

## 26. Level 20 candidate result

PASS: `Level20ProductionTests` 39/39.

## 27. Selector/composition/cargo freeze

The Level 20 candidate class includes selector, composition, and cargo coverage. The existing
ordinary-Flipper correction, Tanker cargo, supply, envelope, and species minima/maxima remained
unchanged.

## 28. Accepted-contract result

PASS: all tests with `Spiker` in the fully-qualified name, 165/165.

## 29. 32-checkpoint campaign result

PASS: campaign/profile and gameplay-recording coverage passed in the focused 76-test group,
including the accepted 32 Level 1-16 checkpoints and unchanged final campaign profile.

## 30. Level 17-origin recording

PASS: the Level 17-origin recording remained in the accepted campaign recording coverage.

## 31. Broader focused result

PASS: Level 20, Spiker, campaign/profile, gameplay-recording, and Level 17 coverage passed.

## 32. Full-suite result

PASS: 2158/2158 tests, 0 failed, 0 skipped.

## 33. Release-build result

PASS: fresh non-incremental Release rebuild.

- 0 Warning(s)
- 0 Error(s)

## 34. git diff --check

PASS: no whitespace errors.

## 35. Fixture/recording/profile hashes

- Instant-fill fixture:
  `E82176366F89060C043B9789752312F8575ADEDB45FE90C2FB6D72A8B1D3F9B4`
- No-Spike fixture:
  `60D9FCFFE92E533DBAB105A89D48EFDED328124D2708CB51E7A5F12B980E9992`
- Accepted campaign recording `lvl1-16.json`:
  `753BE87494690F73BAAB87B0B972EFF2DC7ABFC6EF6AD48117735F1E12E5978A`
- Accepted campaign profile:
  `E744E55A133B63BA840F1DA41C6EEC741C03A954089F23B9B69210C7BE286C86`

## 36. Evidence classifications

- ROM transition instruction flow: **ROM-BACKED**.
- C# persistent-tip helper and integration: **PROJECT TRANSLATION**.
- Contract and fixture results: **DEVELOPMENT-ONLY**.
- Manual Level 20 result: **UNKNOWN**.

## 37. Remaining uncertainties

Manual gameplay acceptance remains the only unresolved Level 20 acceptance item. Exact arcade
perception of the corrected rapid-hop/persistent-tip result remains unclaimed.

## 38. Manual commands

Direct Level 20:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Instant-fill fixture:

```text
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

No-Spike fixture:

```text
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-InvisibleSpikes.json
```

## 39. Neutral observation checklist

- Observe Spikers creating visible and functional Spikes.
- Observe progressive Spike growth rather than immediate sequential lane fill.
- Observe no sequence of lanes becoming filled near the rim instantaneously.
- Observe Spikes remain below and disconnected from the rim.
- Observe Spiker heads remain below and do not park on the rim.
- Observe Blaster shots collide with functional Spikes.
- Observe ordinary Spiker destroyability and projectile lead.
- Observe Level 20 composition and Tanker cargo remain normal.
- Observe wave completion remain normal.
- Observe no unrelated earlier-level regression.

## 40. Manual acceptance status

Automated Level 20 Spiker correction passed all fundamental behavioral contracts. Manual Level
20 gameplay acceptance remains pending.

## 41. Final Git/worktree state

- Branch: `master`
- HEAD: `35f63b7`
- No files were staged.
- No commit or push occurred.
- Existing tracked/untracked work remains preserved.

## 42. Stage/commit/push

None.

## 43. Level 21+

Untouched.

## 44. Recommended next step

Use the direct Level 20 command and both fixture playbacks for manual observation. Do not claim
acceptance until Neal completes manual gameplay review.

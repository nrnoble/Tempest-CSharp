# Level 20 Instant-Spiker Lane-Fill Correction

Date: 2026-11-29

Status: **BLOCKED - bounded ROM semantics remain ambiguous; no source, test, recording, or profile change made**

## 1. Executive summary

The complete prompt was read and the standalone
`TEMPEST-END-LEVEL20-INSTANT-SPIKER-CORRECTION-COMPLETE` token was verified
exactly once. The required prompt was saved. A bounded tick-400 headless replay
of the immutable bug fixture completed with `RequestedBoundaryReached`.
No source or test change was made because the exact persistent-Spike source/
destination transition is not established sufficiently to implement without
guessing.

## 2. Prompt preflight

- Scope: bounded Level 20 instant-Spiker correction.
- Levels 1-19 remain frozen.
- Level 21+ remains unsupported.
- The bug recording is a negative regression fixture.
- `lvl1-16.json` and `lvl1-16-profile.json` remain accepted-good oracles.
- No commit or push is authorized.
- Manual Level 20 acceptance remains pending.
- Rejected historical lifecycle work is not authority.

## 3. Starting Git/worktree state

- Branch: `master`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked modifications remained in campaign, presentation, Level 20,
  and test files.
- Existing untracked prompts, reports, candidate source/tests, and reference
  material remained in place.
- Protected recordings and assets were preserved.

## 4. Current checkpoint

Level 20 uses `RomNearRim`; Levels 1-19 use `ExistingAccepted`. Existing
Level 20 speed, destroyability, composition, ordinary-Flipper correction,
starting-Spike, and cargo behavior remain the current checkpoint.

## 5. Bug recording classification

The named file is a negative simulation-fixture input, not an accepted-good
oracle. Recorded state may change after correction. SHA-256:
`E82176366F89060C043B9789752312F8575ADEDB45FE90C2FB6D72A8B1D3F9B4`.

## 6. Negative-fixture versus good-oracle distinction

The bug recording remains immutable. The good campaign recording and profile
remain the frozen regression oracle.

Good recording SHA-256: `753BE87494690F73BAAB87B0B972EFF2DC7ABFC6EF6AD48117735F1E12E5978A`.

Good profile SHA-256: `E744E55A133B63BA840F1DA41C6EEC741C03A954089F23B9B69210C7BE286C86`.

## 7. Investigation authority

Immediate authorities read:
- instant-Spiker lane-fill investigation report;
- narrow-envelope implementation report;
- ordinary-Flipper correction report;
- frozen-control investigation report;
- rejected-lifecycle rollback report.

## 8. ROM transition recheck

The bounded trace in `Reference/arcade/Tempest Rom Source code.md` establishes:

- source lane first seeds `$F1` when the lane tip is zero;
- if actor coordinate is below the persistent tip, the tip is replaced;
- `$20` is deep/reversal;
- `$F2` triggers `spiker_hop`;
- actor coordinate is set to `$F0`;
- pending-supply conversion is separate;
- `spiker_hop` chooses across persistent lane tips.

The trace's exact grow-versus-preserve comparison does not establish a
non-ambiguous C# persistent-tip rule for source and newly selected destination
lanes in this defect window. Therefore implementation was stopped.

## 9. Root cause

No root-cause implementation change was made. The reproduced investigation
established a simulation-state defect beginning at tick 356: the near-rim
lane-hop path repeatedly caused sequential destination lanes to reach persistent
near-rim tips. The exact replacement state transfer remains unresolved.

## 10. Actor return semantics

`$F0` is actor/hop coordinate. It must remain separate from persistent lane-tip
state. The available bounded evidence does not authorize copying `$F0` directly
into a destination lane.

## 11. Source-lane state

Not changed. Source-lane behavior could retain, clamp, or finalize state under
ROM semantics, but the bounded trace's compare/grow direction was not sufficient
to distinguish those operations with certainty.

## 12. Destination-lane state

Not changed. For a nonzero destination, preservation versus bounded growth
remains ambiguous. For a zero destination, `$F1` is established only as a zero-
lane seed; the exact point and persistence of that seed relative to `$F0` return
were not unambiguously established.

## 13. Zero-lane seed semantics

Not implemented. The existing mapper exposes `$F1`; no candidate was allowed to
guess whether immediate seeding or next-update seeding is the exact semantic
translation.

## 14. Lifecycle correction

No lifecycle correction was made.

## 15. Level 20 opt-in isolation

No source edit occurred, so Level 20 `RomNearRim` isolation remains unchanged.
Levels 1-19 remain unaffected.

## 16. Production files changed

None.

## 17. Tests added/changed

None.

## 18. Negative-regression fixture result

The fixture loaded and a headless replay reached tick 400:

- requested/achieved boundary: `400/400`
- recording duration: `1,529`
- completion reason: `RequestedBoundaryReached`
- Level: `20`
- seed: `328327373`
- Level state: `Playing`
- active Spiker count: `1`

No corrected negative-regression assertion was added.

## 19. Changed downstream timing/telemetry

Not applicable; no corrected build was produced.

## 20. Level 20 envelope regression

Not run; source remained unchanged.

## 21. Composition/selector freeze

No change was made.

## 22. Cargo preservation

No change was made.

## 23. Accepted-contract result

Not run. Execution was blocked before source edits and validation.

## 24. 32-checkpoint campaign result

Not run.

## 25. Level 17-origin recording

Not run.

## 26. Broader focused result

Not run.

## 27. Full-suite result

Not run.

## 28. Release-build result

Not run.

## 29. `git diff --check`

Not run; no source edit was made for this milestone.

## 30. Bug recording unchanged

Preserved unchanged. SHA-256 matches the pre-execution hash captured for this
task.

## 31. Good recording/profile unchanged

Preserved unchanged. SHA-256 hashes captured above.

## 32. Evidence classifications

- Reproduced tick 356 transition and lane-fill state:
  **ARCADE-OBSERVED/MANUAL** only for Neal's observed C#/MAME defect context,
  and **DEVELOPMENT-ONLY** for this recording fixture reproduction.
- ROM source trace: **ROM-BACKED** for the addresses and branch directions
  quoted above.
- C# persistent-tip replacement semantics: **UNKNOWN** pending exact authority.
- Candidate design: **INFERENCE** and therefore not implemented.
- Existing Levels 1-19 behavior: accepted project/compatibility authority.

## 33. Remaining uncertainties

The next milestone needs clarity on:

1. source-lane tip update at `$F2`;
2. persistent-tip update versus preservation on destination lanes;
3. zero-lane `$F1` seed timing and lifetime;
4. whether the ROM allows natural immediate re-hop or whether persistent
   lane state changes its next lane decision;
5. how the actor's `$F0` return coordinate interacts with destination-tip growth;
6. arcade-observed behavior if it differs from a purely ROM-derived interpretation.

## 34. Manual launch command

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

## 35. Bug-recording playback command

```text
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

The task stopped before a corrected build, so this command is a handoff only.

## 36. Neutral observation checklist

No corrected behavior is claimed. Deferred observations remain:

- no rapid sequence of near-rim-filled lanes;
- normal persistent Spike growth;
- natural near-rim Spiker behavior;
- normal ordinary destroyability;
- unchanged projectile lead;
- earlier maximum-height result;
- unchanged composition and Tanker cargo;
- wave completion;
- no unrelated Level 20 or earlier-level regression.

## 37. Manual acceptance status

Manual Level 20 acceptance remains pending.

## 38. Final Git/worktree state

No production or test file was edited. The prompt and this report are the only
new task artifacts. The preexisting tracked/untracked worktree state remains.

## 39. Stage/commit/push

None.

## 40. Level 21+ untouched

Yes.

## 41. Recommended next step

Neal should provide or authorize a bounded stronger authority that establishes
the exact persistent source/destination Spike-tip transition. Suitable authority
could be a directly compared arcade tick trace or an explicit accepted project
decision clarifying:

- whether the source lane retains/finalizes/clamps;
- whether an existing destination lane grows, preserves, or shrinks;
- whether a zero destination seeds `$F1` immediately or on next lifecycle update;
- whether actor `$F0` can naturally re-hop immediately;
- and whether repeated hops are valid when destination state remains bounded.

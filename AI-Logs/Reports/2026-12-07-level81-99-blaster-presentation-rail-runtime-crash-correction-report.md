# Levels 81-99 Blaster presentation-rail runtime crash correction

Date: 2026-12-07

**Supersedes:**
- `2026-12-07-level81-99-final-combined-production-implementation-report.md`
  - Its claim that automated validation established a manually testable candidate
    is superseded for the Level 81/99 player-rendering production path.
- `2026-12-07-level81-99-enemy-admission-runtime-correction-report.md`
  - Its late-level candidate runtime findings remain valid, but it does not
    establish that presentation/player rendering is corrected.
- Any later historical statement that direct Level 81 or 99 player rendering
  was validated by automated tests is superseded only for that rendering path.

**Does not supersede:**
- Historical automated test/build results.
- The corrected enemy-admission findings.
- Level 99's project decision to use an 81-96 gameplay parameter pool.
- Deferred Tanker-speed, slot-capacity, cargo-re-entry, and timing findings.
- Unrelated palette, enemy composition, or presentation-polish work.

## Executive summary

The Levels 81-99 candidate had a canonical-presentation identity defect in
`VectorRenderer`. Level 99 kept displayed identity 99 but independently selected
another canonical tube through `BoardIndex`. Some presentation dispatch still
derived the canonical shape, ROM topology metadata, calibration, projection,
and entity-scale policy from displayed Level 99. That projected/remapped the
wrong presentation rails into the Blaster orientation calculation.

The correction now resolves the canonical presentation owner for every relevant
vector-rendering surface:

- Level 99 uses `BoardIndex + 1`.
- Earlier displayed levels retain `RomTubeMappingCatalog` shape ownership.
- `Projected` tube, entity, lane, calibration, claw, and Blaster presentation
  dispatch use the selected canonical owner.
- Gameplay identity remains separate: displayed Level 99 remains terminal,
  parameter identity remains 81-96, and tube selection remains independent.

No exception suppression, zero fallback, or arbitrary side selection was added.

## Starting state and authority

- Branch: `master`
- Starting HEAD: `525d1e730c44fa5383e7af2f1fa32e53acfa557d`
- Task class: bounded correction/bugfix.
- Frozen zone: Levels 1-80 remain accepted.
- Levels 81-99 remain candidate/unaccepted.
- No staging, commit, push, or interactive game launch occurred.
- Protected assets and unrelated worktree changes were preserved.
- Fresh authority included current source and:
  - `AI-Logs/Reports/2026-12-07-level81-99-final-combined-production-implementation-report.md`
  - `AI-Logs/Reports/2026-12-07-level81-99-enemy-admission-runtime-correction-report.md`

## Manual failure and stack

Neal directly launched direct Level 81 and direct Level 99 with
`--start-level ... --invincible`. Both reached player rendering and failed with:

`System.InvalidOperationException: The Blaster rim edge has no determinable
interior side from its presentation rails.`

The reported stack enters:

- `VectorRenderer.GetOutwardBlasterClawOffset`
- `VectorRenderer.DrawPlayer`
- `VectorRenderer.Draw`
- `Program.Main`

This is preserved as manual runtime evidence, not relabeled as a successful
automated reproduction by itself.

## Pre-fix automated reproduction

A focused production-path test was added to
`Level81Through99ProductionTests` and temporarily exercised with the pre-fix
`VectorRenderer` implementation.

In active `Playing` state, direct Level 81 and the other repeated late-level
selections reached player rendering; direct Level 99 failed before claw
orientation with:

`System.InvalidOperationException: ROM topology metadata for Level 99 conflicts
with its C# level definition.`

That reproduction established that displayed Level 99's displayed identity was
being used to select presentation metadata even though the runtime Level
Definition came from the selected canonical tube. It also provided an earlier
automated failure in the same production projection/player-rendering path.

The exact manual claw-side exception was not mechanically available until the
runtime had the relevant Level 81/99 state and presentation rails. No claim is
made that the topology exception and the manual claw-side exception are separate
bugs: both originate from mismatched presentation identity and geometry.

## Fundamental cause

The first incorrect assumption was that canonical shape identity could be
inferred from `DisplayedLevel` in every late-level rendering path.

For Level 99, the runtime configuration separates:

1. displayed level = 99;
2. gameplay parameter identity = a selected 81-96 configuration;
3. canonical tube identity = `BoardIndex + 1`.

The pre-fix renderer used the Level 99 remapping cycle for canonical shape,
metadata, calibration, and projected rail dispatch instead of the independently
selected tube. The resulting mismatches included:

- wrong ROM topology metadata;
- wrong model-frame/canonical presentation owner;
- mismatched near/far presentation rails;
- Blaster inward/outward geometry derived from geometry not belonging to the
  selected tube;
- possible degenerate or non-determinable interior-side orientation.

`BoardIndex` is intentionally not a universal canonical-owner index: accepted
earlier levels use it for multiple different shape-row semantics. The narrow
correction therefore overrides canonical presentation identity only for
displayed Level 99. Repeated 81-98 levels continue to use the ROM cycle mapping.

## Correction architecture

`VectorRenderer` now derives a canonical presentation owner from the
`LevelConfiguration`:

- displayed Level 99: `BoardIndex + 1`;
- all earlier levels: canonical owner from `RomTubeMappingCatalog`.

That owner is used for:

- Atari presentation calibration;
- canonical projection/model-frame dispatch;
- Level 5/6 presentation dispatch;
- ROM presentation metadata/topology;
- entity and local-scale dispatch;
- Blaster claw presentation scaling and orientation rails.

The existing `GetOutwardBlasterClawOffset` logic remains responsible for
determining the outward normal from valid presentation rails. It still rejects
degenerate, non-finite, or collinear/indeterminate rails. It does not silently
select a fallback side.

## Changed files

Production:
- `src/Tempest.Game/Rendering/VectorRenderer.cs`

Tests:
- `tests/Tempest.Game.Tests/Level81Through99ProductionTests.cs`

AI records:
- prompt: `AI-Logs/Prompts/2026-12-07-level81-99-blaster-presentation-rail-runtime-crash-correction-prompt.md`
- this report.

## Tests and reproduction

Added:

- direct active-player production rendering for Levels 81, 82, 97, 98, and 99;
- all 16 deterministic selected Level 99 canonical tubes;
- finite, nonzero Blaster line coverage;
- Level 99 outward-side checks against visible tube interior rails;
- bounded every-Level-81-99 simulation plus player-rendering smoke coverage;
- enemy hatching and Tanker/cargo coexistence remain exercised in the same
  late-level production test.

The tests use `DrawPlayer` and `DrawTube` production render seams rather than
only private helper constants. The tests do not require a graphics window.

## Validation

PASS:
- pre-fix direct late-level reproduction.
- active-player direct 81/82/97/98/99 rendering coverage.
- all 16 Level 99 selected canonical tube presentations.
- Blaster outward-side mechanism.
- every-Level-81-99 hatching plus Tanker/cargo smoke coverage.
- Levels 65-80 invisible-tube and Blaster compatibility.
- repeated canonical-shape effective-presentation tests.
- campaign profile gate.
- focused Blaster/repeated-shape/frozen-late compatibility gates.
- full solution suite: 2606/2606.
- fresh non-incremental Release solution build: 0 warnings, 0 errors.
- `git diff --check`.

The final full suite count is 2606/2606. The campaign profile gate passed all
32 checkpoints and final telemetry in the combined focused run.

No accepted recording or profile mismatch was observed.

## Frozen behavior evidence

The Level 19 repeated-presentation and frozen Level 65-80 suites pass. Levels
65-80 keep ordinary-wireframe suppression. Levels 81-99 restore visible
tubes. The narrow Level 99 identity override does not alter accepted canonical
mapping for earlier BoardIndex semantics.

## Unresolved findings

Remaining separate candidate findings are unchanged:

- effective late Tanker movement;
- six-versus-seven physical slot interpretation;
- cargo re-entry/factory reachability;
- deferred Flipper/Pulsar timing;
- enemy composition tuning;
- palette fidelity.

None was changed in this correction.

## Manual handoff

Neal can run these direct checks:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 81 --invincible
dotnet run --project src\Tempest.Game -- --start-level 99 --invincible
```

Level 97 and 98 are useful for alias/presentation checks.

Verify:

- no startup or player-rendering exception;
- Blaster is on the outside of the rim;
- claws point outward;
- spinner and tube/player alignment remain correct;
- Level 81 tube is visible and correct;
- repeated Level 99 waves use the independently selected canonical tube;
- ordinary enemies hatch and gameplay continues.

Manual acceptance: PENDING.

## Final Git state

- Branch: `master`
- No staging, commit, or push occurred.
- Pre-existing `.gitignore`, `.cursor/`, unrelated modifications, AI records,
  protected assets, recordings, and test-output directories were preserved.
- Only the current correction source/test changes and required prompt/report
  records were added to the candidate worktree.

TEMPEST-END-LEVEL81-99-BLASTER-PRESENTATION-RAIL-RUNTIME-CRASH-CORRECTION-COMPLETE

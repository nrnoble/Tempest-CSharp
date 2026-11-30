# Level 21 Production Tube Regression — Correction Report

Date: 2026-11-29

Prompt: [2026-11-29-level21-production-tube-regression-prompt.md](../Prompts/2026-11-29-level21-production-tube-regression-prompt.md)

## Outcome

**Automated correction complete; manual Level 21 tube acceptance remains
pending.** No interactive game was launched. No gameplay or enemy behavior was
investigated. No files were staged, committed, or pushed.

The worktree already contained unrelated and previously existing local changes,
including the bounded Level 21 implementation. Those changes were preserved;
this task changed only the renderer dispatch, its repeated-shape presentation
test, and this required prompt/report pair.

## Scope and A/B trace

Level 5 and Level 21 both use Board 4 and resolve to Shape row 4 / tube-table
index 4. Level 21's production `Definition` is the same object as
`Level5Production.Definition`; both use the same depth and position. Their
logical tube points are therefore identical. Level 21's cycle palette differs
as expected, but `AtariPresentationCalibration.ForDisplayedLevel(21)` resolves
through the canonical shape and returns Level 5's calibration.

Both startup cases use the same `VectorRenderer.DrawTube` submission path and
portrait playfield camera. The first production-stage divergence was in
`VectorRenderer.ProjectAtariPresentationCore`:

1. For displayed Level 5, the renderer selected the dedicated
   `AtariPresentationAdapter.ProjectLevel5` path. That accepted path uses the
   C# projection with Level 5's horizontal/vertical presentation scales and
   vertical placement.
2. For displayed Level 21, the dispatch compared only the displayed level
   number, so it skipped that path and fell through to the generic
   `AtariPresentationAdapter.Project`. That adapter resolved the repeated
   model-frame mapping and applied its generic Atari reciprocal projection.
3. The common outer renderer then applied the same Level 5-derived calibration
   and the same portrait camera to each result; those shared later stages could
   not undo the earlier projection divergence.

Before correction, the new production-output oracle failed at the first
captured line. In host-space, Level 5 submitted near/far points
`(748.42706, 1180.3232) → (793.76587, 912.3502)`, while Level 21 submitted
`(723.02545, 1130.3708) → (788.3372, 991.97217)`. This establishes a
production-path difference, not a Level 5 presentation defect.

The same displayed-level-only distinction existed in local presentation-offset
scaling used by tube-attached artwork. The renderer now resolves a canonical
presentation owner from the existing shape-row catalog and uses that owner for
the dedicated projection and local offset transforms. Level 5 remains on its
unchanged accepted path; repeated shapes inherit it without a Level 21 branch
or new calibration.

## Test audit

The former `RepeatedShapesProduceEquivalentEffectivePresentation` test checked
matching shape-row and metadata-table identities, matching calibration
records, and matching logical point arrays. It then directly called
`AtariPresentationAdapter.Project` for both levels at each logical point and
near/middle/far depth, with fixed projection values and default adapter gains.
It compared those adapter positions, local scales, camera-transformed adapter
positions, and lane-midpoint adapter positions.

It did **not** instantiate the production renderer for both levels or exercise
its default calibration resolution, `ProjectAtariPresentationCore` dispatch,
Level 5's dedicated `ProjectLevel5` path, renderer scale/offset handling, or
the actual tube-line submissions through the production camera. Both sides
therefore exercised the same generic adapter even though production Level 5
did not use that adapter. Identical metadata and coordinates made that
intermediate-path comparison pass and gave false confidence.

The replacement oracle captures the complete line set emitted by
`VectorRenderer.DrawTube` for each actual production startup, applies
`DisplayConfiguration.ExperimentalPortraitPlayfieldCamera`, and requires exact
ordered equality of final host-space endpoints. Colors are intentionally
excluded because cycle palette changes are allowed. The test data is generated
from supported repeated production levels and their canonical shape owners,
so adding a supported repeated level automatically enrolls it.

**PRODUCTION RUNTIME PATH DIFFERS FROM TEST PATH**

## Correction and safeguard

- `VectorRenderer` resolves the canonical displayed-level owner using the
  existing `RomTubeMappingCatalog` and dispatches the canonical Level 5/6
  presentation transforms by that owner. The same canonical identity is used
  for local presentation offsets.
- The previous adapter-only comparison was replaced with production tube
  capture and exact final camera-space endpoint equality.
- The safeguard now covers every supported repeated production shape,
  including Level 5 ↔ 21 and the previously accepted 1 ↔ 17, 2 ↔ 18,
  3 ↔ 19, and 4 ↔ 20 pairs.

The evidence points to a narrow renderer-dispatch/test-oracle gap. The stronger
actual-output regression passes for every current repeated pair; this is not
evidence of broader presentation instability. Future supported repeated shapes
are automatically included by the data-driven production-pair enumeration.

## Validation

| Gate | Result |
|---|---|
| 1. Demonstrate divergence before correction | **PASS — expected failure reproduced.** The production-output oracle failed for 5 ↔ 21; four existing pairs passed. |
| 2. Narrow production correction | **PASS.** Repeated shapes dispatch through the canonical owner's production transform. |
| 3. Level 5 ↔ 21 actual production-path equivalence | **PASS — 1/1.** |
| 4. Repeated pairs 1↔17, 2↔18, 3↔19, 4↔20 | **PASS — 4/4.** The final data-driven safeguard also passed all 5 supported repeated pairs, including 5↔21. |
| 5. Level 21 presentation/runtime startup coverage | **PASS — 68/68.** |
| 6. Levels 1–20 accepted-contract presentation coverage | **PASS — 230/230.** |
| 7. Levels 1–16 campaign profile | **PASS — 5/5 profile tests; all 32 checkpoints and final telemetry matched exactly (32/32).** |
| 8. Level 17-origin recording | **PASS.** Headless playback completed 2,609/2,609 frames, `RecordingCompleted`; final state Level 18 (`PlayerDying`), score 8,175, lives 8. |
| 9. Broader focused presentation regression | **PASS — 282/282.** |
| 10. Full solution suite | **PASS — 2,137/2,137; 0 failed, 0 skipped.** |
| 11. Fresh Release solution rebuild | **PASS — 0 warnings, 0 errors.** |
| 12. `git diff --check` | **PASS.** No whitespace errors. |

Headless recording command:

```text
dotnet run --project src\Tempest.Game --no-restore -- --headless-playback TEMP\GameplayRecordings\lvl-17-test.json
```

No recording, campaign profile, screenshot, or other protected local asset was
modified.

## Manual handoff

Automated validation is complete. Manual Level 21 tube acceptance remains
pending; gameplay testing should not resume until the tube passes Neal's
acceptance.

```text
dotnet run --project src\Tempest.Game -- --start-level 21 --lives 10
```

Focus only on matching accepted Level 5 / Shape 5 tube appearance, cycle
palette, clipping, orientation, scale, placement, perspective, rim and far-end
extent. No gameplay-mechanics evaluation is requested.

## Process assessment

The old test gave false confidence because it compared an adapter-only
projection that production Level 5 bypassed, omitted the runtime dispatch and
production calibration/transform chain, and stopped before the final
`DrawTube` points. The corrected test exercises the production renderer,
calibration, dispatch, complete tube-line output, and portrait camera, and
compares the final effective points exactly. A dynamic repeated-production-pair
source now applies this oracle to all supported repeated shapes automatically.

**LEVEL 21 PRESENTATION SAFEGUARD RESTORED**

# Canonical Repeated-Presentation Owner Lookup Consolidation

Date: 2026-11-30

Prompt: [2026-11-30-canonical-repeated-presentation-owner-lookup-consolidation-prompt.md](../Prompts/2026-11-30-canonical-repeated-presentation-owner-lookup-consolidation-prompt.md)

## Outcome

**CANONICAL OWNER CONSOLIDATION PASSED**

Presentation lookup now resolves through one canonical first-cycle owner for
the full repeating 16-shape cycle. Levels 25-32 resolve presentation inputs
only; no Level 25-27 gameplay or production configuration was added. Level 24
remains the terminal playable campaign level. No gameplay, actor behavior,
metadata values, calibration values, model-frame values, or accepted geometry
were changed. The game was not launched and no screenshots were inspected.

## Findings and implementation

### Previous limitation

- `ResolveShapeRow` rejected displayed levels above 24.
- Repeated metadata lookup searched only the first-nine `ProductionLevels`
  collection, so it could not reach existing metadata records for owner Levels
  10-16. Repeated Levels 26-32 therefore lacked owner metadata despite those
  records already existing.
- Repeated model-frame availability was limited to canonical owners 1-8,
  even though scalar model-frame mappings for owners 9-16 already existed.
- Calibration and most renderer dispatch already followed the canonical
  shape/owner. The missing shared lookup route was not a reason to create
  per-displayed-level calibration.

### Owner seam and routing

`RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel` now derives the owner
as:

```text
FirstDisplayedLevelForShapeRow(ResolveShapeRow(displayedLevel))
```

`ResolveShapeRow` applies the existing 16-entry shape map to the cycle-local
index and no longer imposes the playable Level 24 boundary. The owner seam is
presentation-only; campaign support remains in `LevelProgression`.

`RomPresentationMetadataCatalog.ForDisplayedLevel` now routes through
`ForCanonicalOwnerLevel`, which addresses first-cycle metadata for Levels
1-16, including the separately stored Level 10-16 records. Repeated requests
retain their displayed-level identity while copying the canonical owner's
existing raw values. No metadata values or repeated-level metadata records
were added.

Model-frame availability and retrieval now resolve the same canonical owner.
Owners 9-16 use their existing scalar mappings. Owner 6's missing scalar
mapping remains missing; its pre-existing repeated-cycle renderer uses the
separate accepted Level 6 projection path, preserved to keep Level 6/22
production output stable. Level 4's existing affine mapping is likewise
retained as its separate retrieval path.

Calibration, projection dispatch, Level 7-10 placement offsets, and renderer
local offsets resolve through canonical owner identity. No calibration,
projection, or offset constants changed.

### Future lookup results

Each future display ID below resolved to the listed owner, the owner's existing
metadata row, an available `(25/14, -1)` scalar model-frame mapping, and exactly
the owner's existing calibration. Direct adapter projection using the future
display ID also equaled the corresponding owner projection.

| Displayed | Canonical owner | Metadata row | Calibration `(Y gain, scale, Y offset, depth-Y gain)` |
|---:|---:|---:|---|
| 25 | 9 | 13 | `(1.5, 1.05, -150, 1)` |
| 26 | 10 | 9 | `(1.2, 0.9, 15, 1)` |
| 27 | 11 | 8 | `(1.5, 1.1, 0, 1)` |
| 28 | 12 | 12 | `(1.3, 0.8, 0, 1)` |
| 29 | 13 | 14 | `(1.2, 1, 0, 0.3)` |
| 30 | 14 | 15 | `(1, 1.1, 200, 1)` |
| 31 | 15 | 10 | `(1.15, 1, 75, 1)` |
| 32 | 16 | 11 | `(1.1, 1, 100, 1)` |

`GetDirectStartLevel(25)` remains null, and
`GetLastProductionLevel()` remains `Level24Production`.

## Endpoint invariance

Before editing, the existing actual-production-renderer repeated-shape
safeguards passed **10/10**. After the change, they passed **10/10** again.
Those safeguards capture complete ordered `DrawTube` endpoints after the
portrait host camera and compare exact endpoint sequences for all eight
supported pairs:

```text
1/17, 2/18, 3/19, 4/20, 5/21, 6/22, 7/23, 8/24
```

Thus all currently supported repeated pairs preserve exact owner/repeated
production output. Levels 25-32 were tested at the lookup/adapter level only;
no unsupported production configuration was fabricated. The generic
production-output safeguard will automatically include future pairs when
their levels become supported.

## Validation

| Gate | Result |
|---|---|
| Baseline actual-renderer repeated-shape safeguards | **PASS — 10/10 before edits** |
| Canonical owner, metadata, model-frame, calibration, adapter projection, and production-pair tests | **PASS — 98/98** |
| Accepted presentation filter (`FullyQualifiedName~Presentation`) | **PASS — 289/289** |
| Levels 1-16 campaign profile (`CampaignProfileTests`) | **PASS — 5/5; profile unchanged** |
| Level 17-origin headless recording | **PASS — 2,609/2,609 frames; `RecordingCompleted`; final Level 18, score 8,175, lives 8** |
| Full solution suite | **PASS — 2,172/2,172; 0 failed, 0 skipped** |
| Fresh non-incremental Release build | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |
| Level 25 gameplay / Level 24 terminal boundary | **PASS — Level 25 direct start remains unsupported; Level 24 remains terminal** |

Recording playback command:

```text
dotnet run --project src\Tempest.Game --no-restore -- --headless-playback TEMP\GameplayRecordings\lvl-17-test.json
```

No interactive game launch or manual visual tuning was part of this routing-only
milestone.

## Files changed

- `src/Tempest.Game/Levels/RomPresentationMetadata.cs`
- `src/Tempest.Game/Rendering/AtariPresentationAdapter.cs`
- `src/Tempest.Game/Rendering/AtariPresentationCalibration.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `tests/Tempest.Game.Tests/RomPresentationMetadataTests.cs`
- This prompt/report pair under `AI-Logs/`.

No durable behavior specification or accepted-level checkpoint was changed.
No files were staged, committed, or pushed. Pre-existing untracked reports,
prompts, and `Reference/arcade/MBUCOD.V05.txt` were left untouched.

## Stability disposition

The work remained routing-only. All 16 canonical owners, including owners
9-16 needed by Levels 25-32, resolve through the existing cycle map and
existing presentation data. Exact production endpoint equivalence for every
currently supported repeated pair passed. No Level 25-27 gameplay support was
enabled.

TEMPEST-END-CANONICAL-REPEATED-PRESENTATION-OWNER-LOOKUP-CONSOLIDATION-COMPLETE

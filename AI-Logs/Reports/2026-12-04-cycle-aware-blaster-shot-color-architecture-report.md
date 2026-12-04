# Cycle-Aware Blaster-Shot Color Architecture

## Executive summary

**Status: COMPLETE — Level 33 READY FOR CLOSEOUT.** The player-shot geometry
is now shared independently from its cycle-owned colors. Cycles 0, 1, and 2
resolve both existing project-translated colors exactly; the renderer no longer
reads colors from geometry groups or branches on displayed level. Focused
tests, the fresh Release build, and `git diff --check` passed.

The previously missing accepted campaign recording was made visible through
the same temporary directory junction used for earlier Level 33 validation.
Both profile tests passed, followed by the full suite at 2,312/2,312. The
junction was removed afterward; the recording was not copied, modified, or
regenerated.

## Starting state, authority, and scope

- Worktree: `C:\Users\nrnob\source\repos\Tempest-Level33`
- HEAD: detached `8df8ded499074418b9658d54eb56020ae3b784c6`; no upstream.
- The candidate began with an empty index and numerous pre-existing Level 33
  tracked and untracked changes. Those changes were preserved. `CyclePaletteResolver.cs`
  and `VectorRenderer.cs` already contained Level 33 candidate edits; this task
  modified only the player-shot behavior in those files.
- The requested architecture-check report was absent from the candidate path;
  it was read from the original worktree as read-only authority. Nothing was
  copied to or changed in that worktree.
- For validation, `Tempest-Level33\TEMP\GameplayRecordings` was temporarily
  junctioned to the original worktree's protected
  `Tempest\TEMP\GameplayRecordings`. The accepted profile tests passed through
  that access path. The junction and the empty parent created for it were
  removed after the full suite.
- Scope was limited to player-shot palette-cycle ownership, focused tests,
  this decision's durable documentation, and the paired AI prompt/report.
  No ROM palette bytes, MAME, screenshots, or videos were inspected, and no
  interactive game was launched. The campaign recording was consumed by the
  existing profile tests only; it was not manually inspected.
- No gameplay, firing, collision, score, Level 33 terminal-boundary, or
  production-level support changes were made.

## Design and evidence

Previously, `PlayerShotVectorProgram` stored a fixed `ProjectColor` on each
geometry group, and `VectorRenderer.DrawPlayerShots` submitted that value
directly. The pre-change source and architecture report confirmed:

- ROM color index 8: `(255, 176, 0, 255)`
- ROM color index 1: `(255, 64, 0, 255)`

`PlayerShotVectorProgram` now contains only each group's ROM color index and
shared point geometry. `CyclePaletteResolver.ResolvePlayerShotPalette` maps the
existing 16-level cycle index to cycle-owned A/B colors. The renderer resolves
the current cycle's palette once and selects a color using each group's ROM
color index. There are no displayed-level-specific shot-color branches.

| Cycle | Displayed levels | Group A / ROM index 8 | Group B / ROM index 1 |
|---|---|---|---|
| 0 | 1-16 | `(255, 176, 0, 255)` | `(255, 64, 0, 255)` |
| 1 | 17-32 | `(255, 176, 0, 255)` | `(255, 64, 0, 255)` |
| 2 | 33-48 | `(255, 176, 0, 255)` | `(255, 64, 0, 255)` |

These are unchanged project translations, not arcade-verified per-cycle RGB
values. Equal values are a temporary **PROJECT DECISION**. Per-cycle arcade
shot-color research remains deferred. A future Cycle 2 correction belongs in
`Cycle2PlayerShotPalette`; it does not require changing shared geometry or
adding a Level 33 branch. Levels 34-48 remain unsupported.

The existing exact point-coordinate assertions remain, and the renderer tests
continue to check the 17 points, their positions, and the group-to-color
mapping. The new boundary cases verify Levels 1, 16, 17, 32, and 33. No shot
geometry or projection calculation changed.

## Files changed for this task

- `src/Tempest.Game/Rendering/PlayerShotVectorProgram.cs` — removed color data
  from the geometry groups; retained shared point lists and ROM color indices.
- `src/Tempest.Game/Rendering/CyclePaletteResolver.cs` — added the cycle-owned
  player-shot palette data and ROM-index color selection.
- `src/Tempest.Game/Rendering/VectorRenderer.cs` — uses the cycle-resolved
  colors while retaining the existing point projection and submission path.
- `tests/Tempest.Game.Tests/PlayerShotRenderingTests.cs` — asserts exact
  colors at cycle boundaries, cycle-aware renderer submission, and existing
  geometry.
- `tests/Tempest.Game.Tests/VectorRendererAtariPresentationTests.cs` — updated
  the dependent projection test to compare against the cycle-resolved palette.
- `TEMPEST-BEHAVIOR-SPEC.md` and `TEMPEST-DEVELOPMENT-NOTES.md` — recorded the
  project decision and deferred arcade-color research.
- `AI-Logs/Prompts/2026-12-04-cycle-aware-blaster-shot-color-architecture-prompt.md`
  and this report.

## Validation

- **PASS — focused presentation tests:**
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~PlayerShotRenderingTests|FullyQualifiedName~VectorRendererAtariPresentationTests|FullyQualifiedName~Level16AtariPresentationTests|FullyQualifiedName~Level17ProductionTests|FullyQualifiedName~Level32ProductionTests|FullyQualifiedName~Level33ProductionTests" --blame-hang-timeout 5min`
  100 passed, 0 failed. Covers the player-shot path and the requested cycle
  boundaries through Levels 1, 16, 17, 32, and 33.
- **PASS — previously failing campaign-profile tests:**
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName=Tempest.Game.Tests.CampaignProfileTests.DifferentFieldReportsFirstCheckpointAndLastPassing|FullyQualifiedName=Tempest.Game.Tests.CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry" --blame-hang-timeout 5min`
  2 passed, 0 failed with the accepted recording visible through the temporary
  junction.
- **PASS — full solution suite:**
  `dotnet test TempestCSharp.slnx --blame-hang-timeout 5min`
  2,312 passed, 0 failed, 0 skipped.
- **PASS — fresh non-incremental Release build, from prior validation:**
  `dotnet build TempestCSharp.slnx --configuration Release --no-incremental`
  0 warnings, 0 errors. Not rerun: the production and test source tree had not
  changed since that successful build.
- **PASS — `git diff --check`.**
- The temporary junction and its empty parent were removed; the source
  recording remains present. No recording or profile was regenerated. The
  LevelPolicyValidator code and capability output were not affected; the full
  run included the validator tests among the passing tests.

## Acceptance, unresolved work, and closeout readiness

Neal's existing Level 33 manual gameplay acceptance remains valid. This change
preserves visible shot colors and geometry, so no additional manual gameplay
acceptance was required by this task. No game-launch command is provided or
needed. Actual per-cycle arcade shot colors remain UNKNOWN / DEFERRED.

The architecture and focused mechanical checks are complete, and the explicit
full-suite requirement passes with the accepted profile recording exposed
through the temporary junction. The recording access was removed after
validation. Level 33 is ready for its separately authorized final closeout;
the arcade per-cycle shot-color investigation remains deferred.

## Final worktree and Git disposition

The candidate remains at detached HEAD
`8df8ded499074418b9658d54eb56020ae3b784c6`. Existing candidate changes and the
new task changes remain unstaged. The index is empty; nothing was committed or
pushed. The temporary recording junction is absent. No Level 33 boundary
changes or unrelated pre-existing candidate edits were reverted.

CYCLE-AWARE BLASTER-SHOT COLOR ARCHITECTURE COMPLETE — LEVEL 33 READY FOR CLOSEOUT

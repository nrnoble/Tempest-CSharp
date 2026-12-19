# Atari Rendered Title Animation Candidate Implementation Report

## Executive summary

**Disposition: CANDIDATE IMPLEMENTATION COMPLETE; MANUAL ACCEPTANCE PENDING.**

The temporary attract-title PNG renderer was replaced by deterministic vector
rendering. The candidate uses the ROM rectangle and custom TEMPEST letter
strokes, explicit multicolor scale layers, and the existing portrait camera.
The accepted 500-tick attract title phase and coordinator behavior remain
unchanged.

## Starting state and authority

- Branch: `master`
- Starting HEAD: `e1f04997964006fc0b27361e049d8bd27dd701a9`
- Upstream: `origin/master`
- The worktree started dirty with substantial unrelated tracked and untracked
  work. That work was preserved.
- Primary implementation authority:
  `AI-Logs/Reports/2026-12-18-atari-title-animation-rom-frame-investigation-report.md`
- Local ROM geometry was checked only at the required rectangle and logo
  routines. Five authorized MAME reference frames were consulted by the
  implementation.
- The unique completion token and candidate-implementation scope were
  verified before repository implementation.
- No MAME/MAME MCP, interactive game, gameplay campaign, or full unrelated
  solution test suite was run.
- No stage, commit, or push was authorized.

## Implementation

### ROM geometry translation

Added `src/Tempest.Game/AttractMode/AttractTitleVectorRenderer.cs`.

- **ROM-BACKED rectangle:** `$34AA` translated as one reusable 1000-by-1080
  four-edge outline.
- **ROM-BACKED logo:** `$3F4E` spacing and letter routines `$3F7A`, `$3F88`,
  `$3FA2`, `$3FC0`, and `$3FD4` translated into typed vector strokes.
- The seven-letter layout is represented as `TEMPEST`; the repeated T and E
  routines share the same typed geometry objects.
- The renderer produces a bounded pure line model with finite logical
  coordinates, an element classification, and stable layer indices.

### Rectangle and logo rendering

Both geometric phases share:

- centered ROM-coordinate transformation;
- uniform scale copies;
- stable layer/color enumeration;
- the accepted `600x800` portrait HUD camera;
- portrait viewport scissoring and ordinary Raylib vector lines.

No bitmap animation, framebuffer persistence, phosphor effect, bloom, or
afterimage mechanism was added.

### Scale and color-layer model

- Rectangle contraction: 8 simultaneous scale layers.
- Logo expansion: 12 simultaneous scale layers.
- Colors enumerate deterministically through green, yellow, red, and blue.
- Layer ordering is stable for a given elapsed tick and final geometry.

### Animation schedule

The title retains `AttractFlowCoordinator.TitleTicks = 500`.

- Ticks 0-54: rectangle contraction.
- Ticks 55-274: ROM-stroke TEMPEST expansion.
- Ticks 275-499: stable final layered title.

This is a **PROJECT TRANSLATION** mapping for the existing rounded 500-tick
presentation, not a literal ROM-counter conversion.

### Copyright and title integration

- Renders `© MCMLXXX ATARI` once per frame at a stable lower-screen anchor.
- Uses the existing `VectorFont` for the text and a title-local vector symbol
  for the copyright mark.
- `IAttractTitleRenderer.Draw` now receives elapsed title ticks.
- `Program` passes `AttractFlowCoordinator.PhaseElapsedTicks`.
- The renderer has no texture resources; its disposal contract remains covered.

### PNG dependency removal

- Removed the runtime PNG renderer and mandatory title image load.
- Removed the title path from `RequiredAttractAssets`.
- Removed PNG output copying from `Tempest.Game.csproj`.
- Preserved `src/Tempest.Game/AttractMode/AttractMode-Title.png` unchanged as
  historical/reference material.
- The four gameplay recording assets and their production loading remain
  unchanged.

## Files changed

### Production

- `src/Tempest.Game/AttractMode/AttractTitleVectorRenderer.cs` — added.
- `src/Tempest.Game/AttractMode/AttractPresentation.cs`
- `src/Tempest.Game/AttractMode/AttractDemonstrationCatalog.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Tempest.Game.csproj`

### Tests

- `tests/Tempest.Game.Tests/AttractTitleVectorRendererTests.cs` — added.
- `tests/Tempest.Game.Tests/AttractModeTests.cs`

### Required AI-Logs

- `AI-Logs/Prompts/2026-12-18-atari-rendered-title-animation-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-18-atari-rendered-title-animation-implementation-report.md`

No durable gameplay behavior document was modified by this milestone.

## Validation

### Focused title and attract tests

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~AttractModeTests" --blame-hang-timeout 3m -v minimal
```

Result: **PASS — 47 passed, 0 failed.**

Coverage includes ROM rectangle/logo structure, seven-letter composition,
reused T/E geometry, deterministic output, stage order, contraction/expansion,
finite bounded nondegenerate lines, stable layer colors, copyright stability,
elapsed-tick interface wiring, disposal, and PNG-free asset loading.

An initial focused run found two final logo strokes outside the logical left
edge. The ROM origin was shifted to keep the complete final geometry within
the accepted 600-wide portrait canvas; the final run passed.

### Attract and neighboring rendering regressions

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~AttractModeTests|FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~LeaderboardModelTests" --blame-hang-timeout 3m -v minimal
```

Result: **PASS — 63 passed, 0 failed.**

The accepted demo sequence, exact 15/700/500 transition durations, Start
interruption, attract silence, leaderboard rendering, and title integration
contracts remained green.

### Fresh Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental -v minimal
```

Result: **PASS — 0 warnings, 0 errors.**

### Diff integrity

`git diff --check` result: **PASS**.

No files were staged. No commit or push was performed.

## Manual acceptance

**Manual acceptance: PENDING.**

Launch with:

```powershell
dotnet run --project src\Tempest.Game
```

Neal should evaluate:

1. Rectangle tunnel appearance and contraction.
2. Transition into the small TEMPEST logo.
3. Logo expansion.
4. Layered colors and lettering.
5. Final title size and placement.
6. Copyright text.
7. Overall pacing.
8. Start-key responsiveness.
9. Preservation of the accepted attract sequence.

Do not treat automated validation as visual acceptance. No interactive
acceptance launch or automatic visual-refinement cycle was performed.

## Unresolved issues and next step

- Exact CRT brightness, sampled copyright color behavior, and exact ROM scale
  conversion remain non-blocking visual calibration uncertainties.
- The candidate should be manually accepted or explicitly refined before any
  durable behavior-document update or closeout.
- The next step is Neal's manual visual acceptance. If accepted, that decision
  requires a separately authorized final closeout.

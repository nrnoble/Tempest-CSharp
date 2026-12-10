# Level 200 Reuse of Known-Good Level 17 Pulsar Rendering Path

## Executive summary

The first real divergence was identified and corrected. Level 200's production
rendering had an explicit bypass in `DrawPulsingLaneBoundaries` and an independent
white-boundary/rim-suppression branch in `ResolveTubePrimitives`. Those branches
caused manual-visible behavior to depend on primitive abstractions instead of the
working Level 17 overlay route.

Level 200 now uses the same `IsPulsingLane` eligibility, `DrawPulsingLaneBoundaries`
submission method, and tube-rim suppression path as production Level 17. The
remaining Level-200-only difference is diagnostic color and settled-lane
eligibility; ordinary timing, deformation, glyph, movement, and playback behavior
was preserved.

## Latest manual failure

Neal reported that all recent Level 200 candidates still showed no visible
Pulsar lane boundaries, no visible white/green flicker, no missing near/top rim
connector, and no unsafe-lane presentation change. This remained true despite
headless primitive and callback assertions.

## Current production Level 17 rendering path

- `RenderFrame` calls `DrawTube` first, then ordinary actors and player passes,
  and calls `DrawPulsingLaneBoundaries` last.
- `DrawPulsingLaneBoundaries` is the draw method that emits the two full-depth
  longitudinal boundaries for a pulsing lane.
- `IsPulsingLane` requires the matching Pulsar edge, `Pulsar.IsLanePulsing`
  (`Height > 16` and `game.Pulsing`), and no Level-200-only settled-state exclusion.
- The lane color alternates between white and the effective presentation-level
  Pulsar cycle color using `PulsePhase % 8 > 3`.
- `ResolveTubePrimitives` is shared with `DrawTube`; it suppresses the outer-rim
  connector when `IsPulsingLane(i)` is true and preserves the deep-rim connector.
- The near/top outer-rim connector is therefore omitted from the tube pass,
  while the final longitudinal overlay restores the lane-boundary color.
- Level 17 has no development-only or displayed-level gate at this shared seam.

## Level 17 versus Level 200 runtime inputs

| Input | Level 17 | Level 200 |
|---|---|---|
| Displayed level | 17 | 200 |
| Development-only | false | true |
| Effective presentation/gameplay level | 17 | 17 |
| Arena/canonical owner | Shape owner 1 | Shape owner 1 reused from 17 |
| Palette index | 1 | 1 |
| Global pulse state | `Pulsing` | `Pulsing` |
| Lane eligibility | height > 16 plus pulse | same height/pulse plus settled state |
| Pulsar states | normal production state machine | diagnostic production state, settled gate |
| Longitudinal draw method | `DrawPulsingLaneBoundaries` | now the same method |
| Lane color | pulse sequence from working Level 17 | solid diagnostic white |
| Near/top rim suppression | shared `IsPulsingLane` | same shared `IsPulsingLane` |

## First real divergence

The explicit `level200` early return in `DrawPulsingLaneBoundaries` excluded Level
200 from the known-good overlay method. A second independent Level-200-only
branch in `ResolveTubePrimitives` attempted to synthesize white rail primitives
and rim suppression instead of using the same lane predicate and late overlay
submission as Level 17.

## Why prior abstractions were misleading

The prior tests could observe white primitive records or callback submissions
while the real frame still drew competing ordinary rail geometry or never used
the working late overlay pass. They tested resolution output, not shared code
ownership and visible draw ordering.

## Shared-path correction

- Removed the Level-200-only early return from `DrawPulsingLaneBoundaries`.
- Removed the Level-200-only destructive-boundary and unsafe-rim sets from
  `ResolveTubePrimitives`.
- Made outer-rim suppression use the shared `IsPulsingLane(i)` predicate for both
  Level 17 and Level 200.
- Retained the final overlay ordering so pulse lane boundaries are drawn after
  ordinary tube and actor passes.
- Retained the diagnostic white Level-200 lane color and settled-lane eligibility.
- Simplified `PulsarPresentationPolicy` to remove the obsolete green/white
  alternating lane-color field; the diagnostic lane resolver remains solid white.

Experimental mechanisms were therefore resolved as follows:

- **Removed:** Level-200-specific early overlay bypass.
- **Removed:** Level-200-only destructive primitive/lane sets.
- **Simplified:** `ResolveTubePrimitives` now uses the shared pulsing-lane predicate.
- **Retained:** `PulsarPresentationPolicy` for glyph and diagnostic lane color.
- **Retained:** generic `ResolvedTubePrimitive` and `TubePrimitiveKind` for actual
  tube primitive resolution/testing, not as a competing renderer.
- **No longer authoritative:** Level-200-only primitive resolution assertions that
  did not prove the working overlay seam.

## Level 17 unchanged proof

The focused baseline Level-17 suite passed before the edit: 18/18. The focused
post-edit Level-17 and Level-200 suite passed: 47/47. The full suite passed
2643/2643. The implementation retains the production Level-17 pulse color branch,
phase sequence, rim predicate, and `DrawPulsingLaneBoundaries` ordering.

## Source and test files changed

- [VectorRenderer.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/VectorRenderer.cs)
- [PulsarPresentationPolicy.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs)
- [Level200PulsarDiagnosticTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs)
- [prompt record](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Prompts/2026-12-09-level200-reuse-known-good-level17-pulsar-rendering-path-prompt.md)

## Validation

- Baseline production Level 17 tests: PASS, 18/18.
- Focused Level 17 and Level 200 tests: PASS, 47/47.
- Full solution test project: PASS, 2643/2643.
- Fresh non-incremental Release rebuild: PASS, 0 warnings, 0 errors.
- `git diff --check`: PASS.
- Protected Neal recordings and TEMP/MyNotes/private scratchpads: not read or overwritten.
- No interactive game or MAME process was launched.

## Recording and playback

No recording schema or startup metadata fields were changed. Visible and headless
playback continue through the existing Level-200 fixed-step reconstruction path.
Rendering remains state-derived, so the same shared lane/rim path is selected
live and during playback.

## Manual handoff

Level 17 known-good reference:

```powershell
dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20
```

Level 200 correction candidate:

```powershell
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Record:

```powershell
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-200-known-good-lane-path.json
```

Visible playback:

```powershell
dotnet run --project src/Tempest.Game -- --playback-file .\Temp\GameplayRecordings\lvl-200-known-good-lane-path.json
```

Headless playback:

```powershell
dotnet run --project src/Tempest.Game -- --headless-playback .\Temp\GameplayRecordings\lvl-200-known-good-lane-path.json --json
```

Neal should compare:

1. Level 17 pulse-colored lane boundaries appear and the affected near/top rim
   connector disappears.
2. Level 200 settled Pulsar lanes become solid white and the affected near/top
   rim connector disappears.
3. At pulse end, ordinary rails and the rim connector return immediately.
4. Mid-flip Pulsars remain ordinary-rendered and non-destructive.
5. Unrelated lanes remain unchanged.

White/green alternation is explicitly deferred. Manual acceptance:
**PENDING**.

## Git disposition

- No staging was performed.
- No commit or push was performed.
- Pre-existing unrelated worktree changes were preserved.
- This correction and the paired AI records remain unstaged.

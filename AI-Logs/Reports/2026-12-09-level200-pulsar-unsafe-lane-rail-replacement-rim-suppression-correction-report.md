# Level 200 Pulsar Unsafe-Lane Rail Replacement and Rim-Suppression Correction Report

## Executive summary

Corrected the Level 200 destructive Pulsar presentation so settled unsafe lanes are resolved through the authoritative `DrawTube` primitive path. Each owned longitudinal boundary is solid white and the exact unsafe outer rim connector is suppressed. The late Level 200 lane-overlay dependency is bypassed.

Status: implementation complete; Neal manual acceptance is PENDING.

## Starting state and authority

- Current task: SMALL Level-200-only rendering regression correction.
- Authorized MAME frame: `TEMP/Screenshots/Level-17-MAME/Level-17 Full Pulse Cycle/lvl17-frame_1409.png`
- This frame is ARCADE-OBSERVED evidence supplied and authorized by Neal.
- The current milestone retains Levels 1-99 as the frozen production zone; Level 200 remains a development-only direct-start diagnostic.
- No commit, staging, or push was performed.

## Latest manual failure

Neal manually tested the real game after the prior Level 200 diagnostic. No white lane boundaries appeared during the destructive pulse and no visible unsafe-lane color change occurred. Neal's manual observation is authoritative.

## Authorized MAME observation

The frame establishes:
- two full-depth longitudinal boundaries for each eligible settled Pulsar lane use the destructive pulse presentation color;
- the frame's affected boundaries are solid white;
- ordinary-colored duplicates of those physical boundaries must not remain visible;
- the outer/top rim connector spanning each affected lane is omitted;
- unaffected outer rim connectors remain visible;
- the omitted rim connector and ordinary boundaries return at pulse end;
- mid-flip Pulsars remain non-destructive.

## Why prior submission tests were insufficient

The prior tests proved that a late line submission could be white. They did not prove that `DrawTube` submitted only white physical boundary primitives or that it removed the ordinary-colored physical duplicate. The old design also allowed `DrawPulsingLaneBoundaries` to submit independent late overlay lines after ordinary tube primitives. The new headless reproduction asserts semantic primitive identity, not framebuffer completion or native visual fidelity.

## Pre-fix resolved-primitive reproduction

Added `FormerWhiteSubmissionEvidenceWasInsufficientForPhysicalReplacement` to inspect:
- settled lane longitudinal boundaries;
- outer rim connector identity;
- ordinary tube submissions;
- obsolete late-overlay submissions;
- final resolved primitive state.

The reproduction now proves that the authoritative boundary primitives are white, no ordinary boundary duplicate remains, and the Level 200 late overlay submits no lines.

## Authoritative tube-path correction

- `DrawTube` now iterates a resolved primitive list.
- Added public headless types `TubePrimitiveKind` and `ResolvedTubePrimitive`.
- `ResolveTubePrimitives` identifies:
  - longitudinal boundaries;
  - outer rim connectors;
  - deep/far rim connectors;
  - edge/lane identity;
  - resolved color;
  - visible/suppressed state;
  - reason/policy.
- Level 200 settled eligible lanes add both owned boundary edges to a `HashSet<int>`.
- Any boundary owned by an unsafe lane resolves to solid white exactly once.
- Unsafe lanes add their exact `i -> NextEdge(i)` outer rim connectors to a suppression set.
- Deep/far rim connectors remain visible.

## Physical edge and rim mapping

- Closed-tube topology uses the existing `PlayableLaneCount` and `CurrentLevel.NextEdge` APIs.
- Boundary indexes are range-checked before resolution.
- Each lane connector is identified only by its lane edge and next edge.
- Adjacent unsafe lanes resolve their shared boundary once in the boundary loop.
- Both adjacent lane outer rim connectors are individually suppressed.
- Unrelated boundaries and rim connectors remain ordinary and visible.

## Obsolete late-overlay treatment

`DrawPulsingLaneBoundaries` now immediately returns for development-only Level 200. It remains unchanged and active for production Levels 1-99.

Exactly what happened: `DrawPulsingLaneBoundaries` is bypassed for Level 200. The late call remains harmless for production compatibility, while the Level 200 color and visibility decisions occur only in the authoritative `ResolveTubePrimitives`/`DrawTube` path.

## Solid-white diagnostic status

- Level 200 destructive longitudinal boundaries are solid white.
- Green and white alternation remain disabled.
- Eventual white/green restoration is explicitly deferred.

## Source and test files changed

- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`
- `AI-Logs/Prompts/2026-12-09-level200-pulsar-unsafe-lane-rail-replacement-rim-suppression-correction-prompt.md`
- `AI-Logs/Reports/2026-12-09-level200-pulsar-unsafe-lane-rail-replacement-rim-suppression-correction-report.md`

## Validation

- Focused Level 200 test class: PASS, 28 tests.
- Affected renderer and recording/playback selection: PASS, 104 tests.
- Full solution suite: PASS, 2642 tests.
- Fresh non-incremental Release build: PASS, 0 warnings, 0 errors.
- `git diff --check`: PASS.

## Runtime smoke

The Level 200 test path protects:
- safe and destructive primitive resolution;
- full 16-update hazard interval;
- safe restoration;
- multiple settled Pulsars;
- adjacent/shared-edge lanes;
- exact outer-rim suppression;
- mid-flip exclusion;
- deformation/timing invariants;
- recording metadata and live/recorded deterministic summaries.

No interactive game or MAME process was launched.

## Recording/playback regression

Existing Level 200 fixed-step metadata and live-versus-recorded deterministic cycle-boundary tests pass. The implementation changed no recording schema or startup metadata.

## Production Levels 1-99 freeze evidence

- Level 200 resolution is gated by `IsDevelopmentOnly && DisplayedLevel == 200`.
- `DrawPulsingLaneBoundaries` retains its production behavior outside Level 200.
- Existing Blaster/Super Zapper and production overlay tests pass.
- Full solution suite passes.

## Manual handoff commands

Live diagnostic:

```powershell
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Record a new Level 200 test:

```powershell
dotnet run --project src/Tempest.Game -- --record-gameplay TEMP/level200-pulsar-unsafe-lane.json --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Visible playback:

```powershell
dotnet run --project src/Tempest.Game -- --playback-file TEMP/level200-pulsar-unsafe-lane.json
```

Neal should verify only:
1. both full-depth boundaries of a fully landed Pulsar lane become clearly solid white;
2. the outer rim connector at the top of that lane disappears;
3. unrelated lanes remain normally rendered;
4. ordinary rails and the rim connector return immediately at pulse end.

Secondary checks: glyph remains white in pulse, full peak is held, movement continues, mid-flip remains non-destructive, and live/playback presentation matches.

Manual acceptance: PENDING.

# Atari Title Animation ROM and Sampled-Frame Investigation Report

## Executive summary

**Disposition: READY FOR A BOUNDED CANDIDATE IMPLEMENTATION.**

The title sequence has two ROM-backed geometric phases:

1. The box routine at `$34aa` is repeatedly drawn with changing vector scale and palette values, producing the nested rectangle tunnel.
2. The custom seven-letter logo routine at `$3f4e` is repeatedly drawn with changing scale and palette values, producing the expanding, overlapping TEMPEST presentation.

The layered outlines are **explicit repeated vector draws in the ROM display list**, not a required afterimage, persistence, blur, or screenshot effect. The accepted C# portrait camera, vector line primitive, and title interface can render this without changing the attract coordinator or the simulation.

No MAME session, MAME MCP, interactive game, gameplay recording, or tests were run.

## Starting state and authority

- Branch: `master`
- Starting HEAD: `e1f04997964006fc0b27361e049d8bd27dd701a9` (`Record attract closeout verification`)
- Upstream: `origin/master`
- Starting state: already dirty with tracked and untracked work unrelated to this task; no index changes were reported.
- Scope: read-only ROM/frames/source investigation plus this required prompt/report pair.
- Accepted production range remains Levels 1-99; Level 99 is terminal and Level 100+ is unsupported.
- No stage, commit, or push was authorized.

The unique standalone `TEMPEST-END-ATARI-TITLE-ANIMATION-ROM-FRAME-INVESTIGATION` token was verified before repository action.

Evidence classes used below:

- **ROM-BACKED**: established by the local Atari disassembly.
- **PROJECT TRANSLATION**: proposed modern C# mapping, not an arcade claim.
- **ARCADE OBSERVATION SAMPLE**: directly visible in Neal's authorized MAME frames at the stated frame.
- **INFERENCE**: a bounded interpretation of sampled evidence that the ROM does not establish at the same detail.

## A. ROM-backed rendering model

### 1. State entry and mode selection

**ROM-BACKED**

- `state_1a` at `$b0e9` sets timed presentation state `$0a`, initializes display mode `$12`, sets countdown `$df`, and initializes animation fields:
  - `$014d = $18`
  - `$014e = $19`
  (`Reference/arcade/Tempest Rom Source code.md:6312-6330`)
- Display-mode routine `$b102` is selected for mode `$12`; it renders the box, advances the upper scale extent, advances the lower extent after the upper reaches `$50`, and switches to display mode `$14` when the two extents meet at `$a0`.
  (`Reference/arcade/Tempest Rom Source code.md:6332-6351`)
- Display-mode routine `$b131` is selected for mode `$14`; it renders the logo and then changes the lower and upper scale extents to create the larger layered title before settling at one final extent.
  (`Reference/arcade/Tempest Rom Source code.md:6353-6378`)
- The jump table routes modes `$12` and `$14` to these routines at `$b22a` and `$b22c`.

### 2. Shared layer/scale renderer

**ROM-BACKED**

`$b15a` is the common drawing helper used by both phases:

- Reads the lower extent from `$014d` into a working value.
- Derives the vector scale byte and low-scale bits from that value.
- Derives a palette value per layer.
- Calls the phase's geometry routine through `$vapp_vjsr_AX`.
- Advances by 2 and repeats while below the upper extent in `$014e`.

This is the key architectural fact: rectangle and logo phases use shared scale/layer control but different ROM geometry addresses.

The sequence is therefore not “one object morphing into another.” It is:

- repeated draws of the same rectangle at different scales, followed by
- repeated draws of the same logo at different scales.

### 3. Rectangle geometry

**ROM-BACKED**

`$34aa` is the title tunnel's geometric source (`Reference/arcade/Tempest Rom Source code.md:1005-1016`):

- centre the beam,
- move off to `(-500,-540)`,
- draw right by `1000`,
- draw up by `1080`,
- draw left by `1000`,
- draw down by `1080`.

It is a reusable explicit rectangle, not a transformation-generated collection of separate rectangles. The helper invokes it once for each current scale layer.

### 4. TEMPEST logo geometry

**ROM-BACKED**

The logo begins at `$3f4e` and is laid out through shared per-letter vector routines:

- T: `$3f7a`
- E: `$3f88` (used twice)
- M: `$3fa2`
- P: `$3fc0`
- S: `$3fd4`
- final T: `$3f7a`

The layout moves among letters with explicit beam-only `vldraw` commands and then calls those letter routines (`Reference/arcade/Tempest Rom Source code.md:2060-2110`). This preserves several important semantic details:

- The letters are independent stroke programs, not generic `VectorFont` glyphs.
- T and E are intentionally reused.
- Letter spacing and the asymmetric word silhouette are ROM data.
- Geometry is already relative and scale-independent, making one typed set of reusable stroke arrays appropriate in C#.

### 5. Scale, movement, and simultaneous copies

**ROM-BACKED**

- Scale is driven by the value in `$014d`; the helper separates it into the scale base and low scale component.
- Mode `$12` expands the upper `$014e` extent by `$14` per display update, then advances `$014d` by `$08` while the range is active.
- The resulting rectangle draw loop emits multiple scales in the same vector display list.
- At the handoff to mode `$14`, the helper first draws the logo at the large scale represented by `$a0`.
- Mode `$14` lowers `$014d` while holding/then lowering `$014e`; this expands the set of logo scales and later converges it.

The exact geometric meaning of each VEC scale pair need not be copied as 6502 state. A modern renderer can map representative scale progress to the accepted portrait canvas.

### 6. Color and layering

**ROM-BACKED**

- `$b15a` computes a new palette selector for each repeated geometric layer.
- It changes the VSTAT color only when needed, then calls the same geometry routine.
- Consequently, the nested rectangle colors and overlapping logo colors are explicit draw colors on separate scale copies.

No ROM evidence in this title path requires framebuffer persistence, retained phosphor trails, additive bloom, or a recorded afterimage. Such effects should not be invented for the candidate.

### 7. Copyright text

**ROM-BACKED**

- Both title modes call message index `$2c`, `(c) MCMLXXX ATARI`, at Y argument `$d0` after layered geometry (`$b1a8-$b1b3`).
- The shared message renderer handles fixed position, scale, and palette from message tables.
- The message metadata at `$d14d-$d14e` establishes:
  - color nibble `7`
  - size `1`
  - Y value `$92` (`-110` in the ROM convention) when rendered through the normal table path.
- The title calls the explicit Y argument `$d0`, while the normal message scale/color table still selects color 7 and size 1.

Therefore, the ROM establishes one fixed-position copyright draw per title frame. The title routine does not contain a dedicated copyright color-cycle counter. The sampled color variation should be classified cautiously rather than translated into an invented cycle sequence.

## B. Bounded sampled-frame observations

I inspected 17 authorized frames only:

`1815, 1820, 1830, 1840, 1850, 1860, 1870, 1880, 1900, 1950, 1960, 1970, 1980, 2000, 2020, 2050, 2114`

No other repository images, screenshots, or video assets were inspected.

| Frame | ARCADE OBSERVATION SAMPLE | ROM reconciliation |
|---|---|---|
| 1815 | Very large colored rectangular outlines at nearly full capture width/height. | Mode `$12` low/high range; repeated `$34aa`. |
| 1820 | Dense nested multicolor rectangles with a larger dark interior. | `$b15a` repeated box passes at different scales/colors. |
| 1830 | Rectangles contract into a centered, dense stack; copyright remains lower and separated. | Mode `$12` `$014d`/`$014e` range progress. |
| 1840 | Small centered stack of colored rectangles. | Continued repeated box draws nearing scale convergence. |
| 1850 | A small narrow colored rectangle remains; no readable word. | Late box phase. |
| 1860 | A tiny horizontal, colored vector form appears. | Handoff toward mode `$14`/logo phase. |
| 1870-1880 | Tiny TEMPEST strokes appear with overlapping color layers. | `$3f4e` logo drawn through increasing layer range. |
| 1900-1950 | Lettering becomes readable and wider while layered colored copies remain visible below. | Shared scale helper repeatedly draws logo geometry. |
| 1960-2000 | Larger overlapping word copies; outer copy grows toward capture width. | Continued mode `$14` lower/upper extent changes. |
| 2020 | Large outline-heavy TEMPEST with many offset-scale copies below the top contour. | Explicit repeated logo passes, not persistence. |
| 2050 | Wide layered TEMPEST; the seven-letter geometry is readable from the ROM strokes. | Late mode `$14` convergence. |
| 2114 | Broad final logo with multiple visible colored contours and the copyright centered below. | Final large/layered title presentation. |

Across the sample, the main content is horizontally centered. The copyright remains in a stable lower area, while its observed apparent color changes among bright palette appearances. The ROM specifically establishes fixed message color 7, so the exact visual color sequence is **INFERENCE / unresolved display-palette presentation detail**, not evidence for a title-local cycling counter.

## C. ROM-to-frame reconciliation

### Confirmed behavior

**ROM-BACKED**

- Large rectangles are explicit repeated box draws.
- Box geometry is 1000 by 1080 centered on the vector origin.
- The logo is a custom seven-letter vector program.
- Both phases share one scale-range/layer helper.
- Layer colors are selected for each repeated draw.
- Copyright is emitted after the geometry as a separate message.
- The attract coordinator supplies 500 C# ticks but the ROM does not make 500 an absolute fidelity requirement.

### Reconciled sampled behavior

**ARCADE OBSERVATION SAMPLE + ROM-BACKED**

- The chronological visual order is box contraction, tiny logo appearance, layered logo expansion, then broad final/held title.
- Rectangles and letters share the same centered axis but not identical geometry.
- The apparent “trails” are spatially separated by scale, consistent with the ROM's same-origin transformed copies.

### Interpretation boundaries

**INFERENCE**

- Exact elapsed-time-to-ROM-counter mapping is unnecessary for a recognizable title sequence and would be a poor target under a rounded C# 500-tick phase.
- A practical candidate can use about 50 ticks for rectangles, about 180-220 ticks for logo growth, and retain the final layered title for the rest of the phase. These values are visual calibration targets, not ROM timing claims.
- Exact physical phosphor/brighness and the observed copyright color variation require manual visual comparison.

## D. Smallest maintainable C# implementation design

### 1. Preserve the existing coordinator boundary

Do not modify `AttractFlowCoordinator` state or its 500-tick phase length for the first candidate. `PhaseElapsedTicks` is already public and is the correct animation input.

Change the title renderer call behind the existing interface from:

```text
Draw(Action? beforeEndDrawing)
```

to an equivalent that can receive:

```text
Draw(int elapsedTitleTicks, Action? beforeEndDrawing)
```

`Program.cs` should pass `attractFlow.PhaseElapsedTicks`. The attract state, Start interruption, silent audio behavior, leaderboard, black transitions, and PNG asset loading can otherwise remain isolated from animation logic. Later, remove the PNG requirement from `AttractDemonstrationCatalog` only when the rendered renderer replaces it.

### 2. Pure title model/render seam

Add a self-contained `AttractTitleVectorRenderer` with a pure render method:

```text
IReadOnlyList<AttractTitleVectorLine> Render(int elapsedTicks)
```

Each line contains start/end `Vector2` and `Color`. This mirrors the existing leaderboard seam and makes structural, finite-coordinate, and checkpoint tests possible without Raylib.

Model:

- `RomTitleGeometry`: typed static rectangle points and reusable T/E/M/P/S stroke arrays.
- `AttractTitleStage`: `RectangleContraction`, `LogoExpansion`, `FinalHold`.
- `AttractTitleFrame`: scale/layer samples and copyright visibility/placement.
- Small normalized ROM-derived transforms, not per-frame screenshots or hundreds of constants.

### 3. Geometry and transformation

- Store normalized ROM letter strokes in relative coordinates.
- Reproduce the ROM letter offsets through a single `BuildLogoStrokes()` assembly.
- Store the box as four relative edges.
- Use one transform function for centered placement and uniform scale into `DisplayConfiguration.PortraitLogicalWidth/Height`.
- Generate a bounded list of scale samples for the active tick. Color each sample through a short ordered title palette.
- Do not route the distinctive logo through the generic `VectorFont`; its geometry differs from the existing simplified font.

### 4. Rendering and viewport

Follow `LeaderboardVectorRenderer`:

- Begin drawing and clear to black.
- Scissor to the portrait viewport.
- Begin `DisplayConfiguration.ExperimentalPortraitHudCamera`.
- Draw each generated line in the 600x800 logical space.
- End camera/scissor, invoke capture callback, and end drawing.

This reuses the accepted output scale and does not alter `VectorRenderer`, gameplay projection, or display configuration.

### 5. Copyright

Render the copyright as a separate stable logical anchor near the bottom of the title area. Use ROM stroke data for the copyright symbol and existing `VectorFont` for `MCMLXXX ATARI`, or add a small title-local symbol program. Avoid changing the shared font solely to support one title symbol.

The first candidate should hold the ROM message's one-color-per-copy behavior and calibrate the color manually. A time-driven copyright palette cycle is an explicit **APPROXIMATION** unless a later ROM investigation identifies a separate palette mechanism.

### 6. Resource/lifecycle

The vector renderer has no texture resource. It may retain `IDisposable` compatibility as a no-op until the PNG implementation is removed, then simplify the interface only if all call sites are covered. The existing `Program` construction and disposal seam can remain unchanged for the candidate.

## E. Timing approach

Keep `AttractFlowCoordinator.TitleTicks = 500`.

Use a normalized stage schedule based on `elapsedTicks`:

- Rectangle contraction: opening short interval (candidate target approximately 45-60 ticks).
- Logo expansion: middle interval (candidate target approximately 180-220 ticks).
- Final layered hold: remainder.

This preserves:

- the visual order established by ROM and frames,
- a practical smooth 500-tick presentation,
- existing Start interruption,
- existing transition to the next demonstration.

Small bounded schedule changes are allowed in the implementation milestone if manual comparison shows them necessary. Differences of 10-20 ticks should not drive another investigation.

## F. Material uncertainties

1. **Exact VEC scale conversion to host coordinates — NON-BLOCKING.** The ROM scale sequence is established, but the implementation can calibrate a smooth normalized mapping within the portrait viewport.
2. **CRT brightness/phosphor appearance — NON-BLOCKING.** The sampled frames do not establish a C# brightness/persistence requirement, and the title ROM draws explicit layers.
3. **Copyright apparent color sequence — NON-BLOCKING.** The title draw selects fixed message color 7; sampled colors may reflect display/palette behavior not localized by this bounded ROM path. Preserve a single stable anchor and calibrate manually before adding cycling.
4. **Exact stage tick boundaries — NON-BLOCKING.** The existing 500 ticks are a rounded project duration. Representative checkpoints and manual comparison are more appropriate than exact ROM-frame matching.

None blocks implementation.

## G. Recommended implementation milestone

### Scope

Replace `PngAttractTitleRenderer` behind the existing attract title interface with one self-contained vector renderer. Preserve the coordinator, 500-tick duration, 15-tick black transitions, leaderboard, demos, Start interruption, silent attract audio, and gameplay behavior.

### Main components

- `AttractTitleVectorRenderer`
- pure `Render(int elapsedTicks)` seam
- typed ROM-derived logo/box geometry
- stage and scale/layer policy
- title-local copyright strokes/text
- `Program` elapsed-tick wiring
- asset-catalog removal of the title PNG requirement only after no production path uses it

### Required rendering behavior

- black background
- portrait-scissored finite line segments
- rectangular contraction into center
- tiny TEMPEST logo appearance
- expanding layered multicolor logo
- stable copyright anchor
- final title hold
- no bitmap frames/slideshow
- no changes outside attract title rendering and its focused lifecycle wiring

### Automated validation

Add focused tests for:

- exact ROM logo stroke count/structural invariants;
- repeated box edge count for representative ticks;
- finite coordinates at first, transition, middle, final, and terminal ticks;
- no clipping outside the 600x800 logical title area;
- expected stage order;
- bounded, deterministic layer count;
- stable color assignment for equivalent layer indices;
- copyright geometry position and one-copy-per-frame invariant;
- renderer lifecycle/disposal;
- Start interruption and unchanged coordinator sequencing;
- PNG asset no longer required by production;
- existing attract, leaderboard, and title lifecycle regressions.

Then run the narrow attract test class, broader attract/leaderboard/fixed-stage regressions, the full solution suite for the shared composition change, a fresh Release build, and `git diff --check`.

### Manual acceptance

After automated validation, stop without launching the game and provide:

```powershell
dotnet run --project src\Tempest.Game
```

Neal should compare:

- box scale/contraction,
- logo reveal and expansion,
- layered color readability,
- final title placement/size,
- copyright placement/color,
- hold duration and transition smoothness,
- Start responsiveness.

Neal's manual gameplay/visual acceptance remains final authority.

### Explicit exclusions

- No attract sequence redesign.
- No title PNG frames or slideshow.
- No gameplay, enemy, collision, firing, HUD, or leaderboard changes.
- No new rendering framework.
- No MAME/MAME MCP dependency.
- No exact 6502 scale/state transliteration.
- No phosphor persistence invention without evidence.
- No commit or push unless separately authorized.

## Validation and Git disposition

- Investigation status: **PASS — READ-ONLY INVESTIGATION COMPLETE**
- Visual sample: bounded to 17 authorized frames
- ROM reference: local disassembly only
- MAME/MAME MCP: not used
- Interactive game/recordings: not launched or run
- Production/tests/durable docs: unmodified
- AI-Log prompt/report: created as required
- Existing tracked and untracked work: preserved
- Git actions: starting-state/status/history inspection only
- Next step: one candidate vector-title implementation milestone followed by Neal's manual acceptance.

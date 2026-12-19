# Tempest C#: Implement ROM-Informed Atari Title Animation

**Task type:** Focused implementation and automated validation

**Milestone:** Rendered arcade title animation

**Objective:** Replace the temporary attract-mode title PNG with a continuously rendered vector animation reproducing the original Atari TEMPEST title sequence.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not automatically appended context.

If exactly one valid token cannot be found, stop before any project or repository action and explain why.

## 1. Accepted baseline

The full attract-mode functionality has been manually accepted, documented, committed, and pushed.

Accepted behavior includes:

- Recorded demonstrations in the order Level 7, Level 1, Level 2, Level 5.
- Natural recorded-playback endpoints.
- 15-tick black-screen transitions.
- 700-tick leaderboard presentation.
- 500-tick temporary title presentation.
- Existing Start-key interruption.
- Silent attract mode.
- Normal audio restoration for player gameplay.
- Command-line gameplay configuration.
- Return to attract mode after completed gameplay.
- Demonstration isolation from real player state.

The leaderboard, active HUD, Game Over presentation, and production gameplay are accepted.

The production enemy-firing cadence remains 20 Hz.

**Do not reopen or modify these accepted systems.**

The only authorized functional change is replacing the static title PNG presentation with a rendered vector animation.

## 2. Implementation authority

Use the completed investigation:

`AI-Logs/Reports/2026-12-18-atari-title-animation-rom-frame-investigation-report.md`

This report is the primary implementation reference.

It establishes:

- ROM title geometry.
- Rectangle and logo animation routines.
- Shared scale/layer rendering.
- Color selection.
- Sampled MAME frame observations.
- Recommended C# integration.
- Material uncertainties.

Use the project-local Atari disassembly only where specific geometry or implementation details require confirmation:

`Reference/arcade/Tempest Rom Source code.md`

Do not repeat the investigation.

Do not launch MAME or use MAME MCP.

Do not perform another broad ROM analysis.

### Evidence priorities

1. Established ROM-backed rendering behavior.
2. Neal's authorized MAME title-sequence frames.
3. Existing C# vector-rendering infrastructure.
4. Practical project translation where original hardware details are unnecessary.

Do not treat approximate C# timing or scale translations as literal ROM values.

## 3. Authorized visual references

Neal's original MAME title-sequence frames are located at:

`.\UserData\Video\TitleSequence\`

The completed investigation already inspected 17 representative frames.

**Do not repeat exhaustive frame analysis.**

You may inspect a small, targeted subset of the same authorized frames if necessary to implement the rendering accurately.

Prefer approximately 6–10 useful checkpoints covering:

- Large rectangular tunnel.
- Contracting rectangular outlines.
- Small central geometry.
- Initial TEMPEST lettering.
- Expanding layered lettering.
- Large final title.

Useful previously identified frame numbers include:

- 1815
- 1830
- 1850
- 1870
- 1900
- 1950
- 2000
- 2050
- 2114

Do not inspect every listed frame unless needed.

If a specific visual transition remains unclear, inspect only a few additional targeted frames from the same authorized directory.

### Image-analysis restrictions

Do not:

- Analyze the complete frame collection.
- Generate contact sheets.
- Batch-process hundreds of frames.
- Run automated image-measurement loops.
- Inspect unrelated screenshots, images, or video frames.
- Search outside the authorized directory for visual references.
- Modify the original frames.

The frames are visual references, not animation assets.

The final title must be rendered from geometry, not displayed as a sequence of images.

## 4. ROM-backed animation model

The investigation established two geometric phases sharing a common scale/color-layer mechanism.

### A. Rectangle geometry

ROM geometry routine:

`$34AA`

This draws one centered rectangular outline.

The ROM geometry is approximately:

- Width: 1000 coordinate units.
- Height: 1080 coordinate units.

The title routine repeatedly draws this geometry at different scales and colors.

Do not represent the rectangular tunnel as a collection of unrelated hardcoded rectangles.

Use one reusable rectangle geometry definition and a shared transformation mechanism.

### B. TEMPEST logo geometry

ROM logo routine:

`$3F4E`

The ROM defines distinctive vector geometry for the seven-letter TEMPEST logo.

Relevant reusable letter routines include:

- T: `$3F7A`
- E: `$3F88`
- M: `$3FA2`
- P: `$3FC0`
- S: `$3FD4`

Use the ROM-defined letter strokes and spacing.

Do not substitute the generic C# VectorFont for the main TEMPEST logo.

The title's recognizable proportions and asymmetric vector geometry are important to visual fidelity.

Represent the letter strokes using maintainable typed C# data.

Reuse the repeated T and E geometry rather than duplicating it unnecessarily.

### C. Shared scale and color layering

ROM helper:

`$B15A`

This helper repeatedly draws the active geometry at different scales and palette values.

Implement an equivalent modern rendering model.

The rectangle and logo phases should share:

- Scale transformation.
- Centering.
- Layer enumeration.
- Color selection.
- Bounded vector generation.

The geometry source changes between phases.

**The rectangle does not morph geometrically into the letters.**

The animation switches from repeated rectangle geometry to repeated TEMPEST logo geometry.

### D. Explicit layered rendering

The overlapping colored outlines are explicit repeated vector draws.

Do not introduce:

- Framebuffer persistence.
- Phosphor afterimages.
- Blur.
- Bloom.
- Accumulated previous-frame images.
- Bitmap animation.

These effects are not required by the established ROM title path.

Use ordinary vector strokes with the appropriate colors and scales.

## 5. Animation stages

Implement a continuous animation with three primary stages.

### Stage 1: Rectangle contraction

The title begins with large, nested, multicolored rectangular outlines.

The rectangles contract toward the center.

Required characteristics:

- Thin vector outlines.
- Multiple simultaneously visible scales.
- Saturated arcade-style colors.
- Shared center.
- Smooth reduction in apparent size.
- Progressive convergence toward a small central shape.

Use the ROM's repeated rectangle model.

Avoid a generic zoom effect consisting of only one rectangle.

### Stage 2: TEMPEST logo expansion

After the rectangular phase, the logo appears very small near the center.

The TEMPEST lettering expands.

Required characteristics:

- ROM-derived letter geometry.
- Multiple colored outlines.
- Layered scale copies.
- Increasing overall size.
- Readable lettering as the title grows.
- Similar centered placement to the supplied MAME frames.

The overlapping copies should reproduce the distinctive layered appearance.

Do not simply scale a single flat-color word.

### Stage 3: Final layered title

The expanded TEMPEST logo reaches its final presentation.

Required characteristics:

- Large, readable ROM-style lettering.
- Multiple visible colored contours.
- Stable placement.
- Black background.
- Copyright text beneath the main animation.

Preserve the recognizable final title appearance.

Do not invent additional animation phases.

## 6. Timing policy

**Visual fidelity is more important than exact tick matching.**

Neal previously measured the original MAME title sequence at approximately 500 frames.

The existing C# attract title phase is 500 fixed ticks.

That duration was intentionally rounded and is not an absolute arcade-fidelity requirement.

### Initial candidate

Preserve the existing 500-tick title phase.

Use an approximate stage schedule:

- Rectangle contraction: 45–60 ticks.
- Logo expansion: approximately 180–220 ticks.
- Final layered title: remaining ticks.

These are project translation candidates, not measured arcade timing constants.

Choose a coherent initial schedule using the ROM behavior and sampled frames.

Do not spend substantial effort refining differences of 10–20 ticks.

### Timing implementation

Use the existing title-phase elapsed tick count.

Do not create a separate wall-clock animation timer.

Animation state must be deterministic for a given elapsed tick.

Do not make animation progression dependent on rendering frame rate.

Do not modify the attract coordinator's overall sequencing.

If the initial 500-tick presentation cannot accommodate a visually coherent sequence, report the limitation rather than silently changing the accepted attract timing.

## 7. Copyright text

The ROM draws the copyright text separately from the animated title geometry.

Required text:

`© MCMLXXX ATARI`

Use the existing vector text infrastructure where practical.

A small title-local copyright-symbol stroke definition is acceptable.

Requirements:

- Stable lower-screen placement.
- Appropriate vector scale.
- One copyright rendering per title frame.
- No interference with the expanding title geometry.
- Arcade-like color presentation.

The investigation found that the ROM title path does not establish a dedicated copyright color-cycle counter.

Therefore, do not invent an elaborate independent color-cycling system.

Choose a reasonable initial color treatment based on the ROM evidence and sampled frames.

Neal will judge the visual result during manual acceptance.

## 8. C# renderer architecture

Replace the existing PNG title renderer behind the accepted title-rendering interface.

Use a self-contained vector renderer.

Suggested component:

`AttractTitleVectorRenderer`

Prefer a pure geometry-generation method equivalent to:

`Render(int elapsedTicks)`

The method should return a bounded collection of colored vector line segments.

Separate:

1. ROM-derived geometry.
2. Animation stage selection.
3. Scale and color-layer generation.
4. Screen-space transformation.
5. Actual drawing.

Use existing project conventions.

Do not create a generic animation framework.

### Rendering integration

Use the accepted portrait presentation infrastructure.

The existing investigation identified:

- `DisplayConfiguration.PortraitLogicalWidth`
- `DisplayConfiguration.PortraitLogicalHeight`
- `DisplayConfiguration.ExperimentalPortraitHudCamera`

Reuse the existing vector drawing primitives and viewport/scissor conventions.

Do not modify:

- Global display dimensions.
- Gameplay camera.
- Tube projection.
- VectorRenderer gameplay transforms.
- HUD positioning.
- Leaderboard positioning.

### Title interface

Extend the existing title-rendering interface only as necessary to receive elapsed title ticks.

Pass the current title-phase tick from the attract coordinator through the existing application composition path.

Do not change attract phase ownership.

Do not change Start-key handling.

Do not introduce new gameplay states.

## 9. Replace the PNG dependency

The current temporary title asset is:

`src/Tempest.Game/AttractMode/AttractMode-Title.png`

Once the rendered title implementation is integrated:

- Stop using the PNG during production attract presentation.
- Remove its mandatory runtime-loading requirement.
- Remove unnecessary title-texture allocation and disposal.
- Preserve the original PNG file as historical/reference material.
- Do not delete or modify the original PNG.

If the project file currently copies the PNG to output, remove that production dependency only when no active runtime path requires it.

Do not remove the four recorded gameplay assets.

Do not change their content or playback behavior.

## 10. Preserve accepted attract behavior

The following must remain unchanged:

- Demonstration order: 7, 1, 2, 5.
- Recording startup configuration.
- Recorded-input timing.
- Natural recording endpoints.
- 15-tick black transitions.
- 700-tick leaderboard.
- Existing Start keys.
- Escape/quit behavior.
- Silent attract audio.
- Normal gameplay audio restoration.
- Ordinary gameplay command-line configuration.
- Return to attract after completed gameplay.
- Demo isolation.
- Leaderboard persistence.
- Game Over presentation.

Only the title's rendering implementation is being replaced.

Do not modify combat simulation or Test Player strategy.

## 11. Automated validation

Add focused tests for the rendered title.

### Geometry

Verify:

- ROM-derived rectangle structure.
- Seven-letter TEMPEST composition.
- Reused letter geometry.
- Finite vector coordinates.
- No invalid or degenerate line segments.
- Bounded layer and segment counts.
- No unintended clipping.

### Animation

Verify:

- Correct stage order.
- Rectangle contraction.
- Transition to logo geometry.
- Logo expansion.
- Final title presentation.
- Deterministic output for identical elapsed ticks.
- Representative early, middle, and late tick checkpoints.
- Stable layer ordering and color assignment.

### Copyright

Verify:

- Required text is represented.
- Stable placement.
- One copyright presentation per frame.
- No unintended overlap or clipping.

### Integration

Verify:

- The vector title replaces the PNG presentation.
- The title renderer receives elapsed ticks correctly.
- The existing 500-tick attract title phase remains unchanged.
- Start interruption works during title presentation.
- The title renderer releases or owns resources correctly.
- The accepted attract cycle remains unchanged.
- No gameplay or leaderboard behavior changes.

### Validation execution

Run:

1. Focused title-renderer tests.
2. Relevant attract-mode transition tests.
3. Relevant neighboring rendering/leaderboard regressions.
4. A fresh Release build.
5. `git diff --check`.

Use explicit timeouts.

Do not run the full solution test suite merely to repeat previously reported unrelated failures.

Do not run extended gameplay campaigns.

Do not launch the interactive game for Neal's manual acceptance.

## 12. Scope restrictions

Do not modify:

- Gameplay mechanics.
- Enemy behavior.
- The accepted 20 Hz firing cadence.
- Level configurations.
- Test Player strategy.
- Recorded-input formats.
- Recorded gameplay files.
- Leaderboard ranking or persistence.
- HUD rendering.
- Game Over presentation.
- MAME MCP.

Do not implement:

- Random attract demonstrations.
- Adaptive self-play.
- Machine learning.
- New title sound effects.
- New gameplay controls.
- Additional attract phases.
- A new graphics framework.

Do not inspect unrelated visual assets.

Preserve all pre-existing worktree and index changes.

Do not stage, commit, or push.

## 13. Documentation and reporting

Save the substantive prompt under:

`AI-Logs/Prompts`

Create a corresponding concise date-prefixed implementation report under:

`AI-Logs/Reports`

Do not modify historical reports.

The report must include:

### Implementation

- Files changed.
- ROM geometry translation.
- Rectangle and logo rendering.
- Scale and color-layer model.
- Animation stage schedule.
- Copyright presentation.
- Title interface integration.
- PNG dependency removal.

### Validation

- Focused test results.
- Attract regression results.
- Release build result.
- Diff integrity.
- Any blocked or incomplete validation.

### Manual acceptance

Clearly mark manual acceptance as PENDING.

Provide the exact default launch command:

`dotnet run --project src\Tempest.Game`

Neal will evaluate:

1. Rectangle tunnel appearance and contraction.
2. Transition into the small TEMPEST logo.
3. Logo expansion.
4. Layered colors and lettering.
5. Final title size and placement.
6. Copyright text.
7. Overall pacing.
8. Start-key responsiveness.
9. Preservation of the accepted attract sequence.

Do not claim visual acceptance before Neal confirms it.

Do not initiate another visual refinement automatically.

## 14. Completion criteria

The candidate is ready for manual acceptance when:

1. The title is rendered from vector geometry rather than the PNG.
2. The rectangular tunnel resembles the supplied arcade frames.
3. The TEMPEST lettering uses ROM-informed geometry.
4. Explicit scale/color layers reproduce the recognizable arcade appearance.
5. The animation progresses continuously through the expected stages.
6. Copyright text remains correctly positioned.
7. The accepted attract sequence and controls remain unchanged.
8. No gameplay or leaderboard behavior changes.
9. Relevant automated validation passes.

If a required implementation or validation step is blocked, report the exact limitation and stop.

Do not begin another investigation or correction cycle automatically.

Stop after implementation, automated validation, and reporting.

TEMPEST-END-ATARI-RENDERED-TITLE-ANIMATION-IMPLEMENTATION
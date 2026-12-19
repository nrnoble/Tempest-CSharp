# Tempest C#: Correct Atari Title Animation and Implement Natural Completion

**Task type:** Focused diagnosis, correction, and automated validation

**Milestone:** Rendered Atari title animation

**Objective:** Reproduce the complete ROM-informed TEMPEST title sequence without constraining it to a predetermined presentation duration.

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
- Existing Start-key interruption.
- Silent attract mode.
- Normal gameplay audio restoration.
- Command-line gameplay configuration.
- Return to attract mode after completed gameplay.
- Demonstration isolation from real player state.

The leaderboard, HUD, Game Over presentation, and production gameplay are accepted.

The production enemy-firing cadence remains 20 Hz.

**Do not modify these accepted systems.**

The rendered title animation is the only unfinished attract presentation component.

## 2. Current title implementation

The first rendered-title candidate replaced the static PNG with ROM-informed vector geometry.

Its implementation report is:

`AI-Logs/Reports/2026-12-18-atari-rendered-title-animation-implementation-report.md`

The earlier investigation is:

`AI-Logs/Reports/2026-12-18-atari-title-animation-rom-frame-investigation-report.md`

The current implementation includes:

- ROM-derived rectangular geometry.
- Custom TEMPEST letter strokes.
- Explicit multicolored scale layers.
- A deterministic vector renderer.
- Copyright text.
- Existing portrait rendering integration.

Focused tests and the Release build passed.

**Preserve this working rendering foundation.**

Do not rewrite the title renderer from scratch.

## 3. Demonstrated visual discrepancy

Neal compared the final C# title frame against the final MAME title frame.

The C# candidate currently ends with:

- A relatively small TEMPEST logo.
- Multiple colored outlines.
- A persistent layered presentation.
- Green copyright text positioned relatively low.

The MAME final frame shows:

- A substantially larger TEMPEST outline.
- Clean white vector lettering.
- No visible multicolored layering in the final title.
- White copyright text.
- Copyright positioned higher than in C#.

The C# implementation currently treats an intermediate layered title appearance as its final state.

This is incorrect.

**The animation must continue through the complete original title progression.**

Do not simply recolor the current small logo white.

Do not enlarge the current logo without correcting the underlying animation progression.

## 4. Remove predetermined title-duration constraints

Neal explicitly directs:

**Do not constrain the title animation to 500 ticks.**

The original 500-tick attract title duration was a rounded project value.

It is not an arcade-fidelity requirement.

### Required behavior

- Allow the title animation to progress through all its ROM-informed stages.
- Do not compress the stages to fit 500 ticks.
- Do not arbitrarily accelerate the animation.
- Do not truncate the animation.
- Do not impose a fixed final-hold duration merely to satisfy the old schedule.
- Allow the total title duration to be determined by the completed animation.

If the complete animation takes longer than 500 ticks, that is acceptable.

Visual fidelity is more important than matching the old duration.

### Completion semantics

The title renderer or a small associated animation-state component must indicate when the intended title sequence has completed.

The attract coordinator should transition to the next attract demonstration only after receiving that completion indication.

Do not use the old 500-tick counter as the title-completion condition.

Do not introduce a new arbitrary fixed timeout as a substitute.

### Safety bounds

All automated tests and diagnostic execution must remain explicitly bounded.

A safety timeout may detect a stalled or defective animation, but it must not determine normal title duration.

If the animation fails to reach completion within a generous diagnostic bound, report a failure rather than silently advancing to the next attract phase.

## 5. ROM-backed animation progression

Use the existing local Atari disassembly:

`Reference/arcade/Tempest Rom Source code.md`

Focus only on the title animation routines already identified.

Relevant locations:

- Rectangle geometry: `$34AA`
- TEMPEST logo geometry: `$3F4E`
- Shared scale/layer helper: `$B15A`
- Rectangle animation: `$B102`
- Logo animation: `$B131`

Relevant ROM animation state:

- `$014D`
- `$014E`

The previous investigation established that these values control the scale range and progression.

### Focused correction requirement

Determine how the ROM's logo phase changes the lower and upper scale extents until the layered title converges into its final presentation.

Translate that progression into the existing C# animation model.

Do not reproduce unnecessary 6502 hardware structures.

Do not restart the broad ROM investigation.

The objective is to correct the demonstrated missing final progression.

## 6. Required animation stages

The complete animation should include:

### Stage A: Rectangular tunnel

- Large nested colored rectangles.
- Explicit repeated vector geometry.
- Progressive contraction toward the center.

### Stage B: Small TEMPEST logo

- Tiny central TEMPEST lettering appears.
- ROM-derived letter geometry.
- Initial overlapping color layers.

### Stage C: Expanding multicolored title

- TEMPEST lettering grows.
- Multiple colored scale copies remain visible.
- The distinctive layered arcade appearance is preserved.

### Stage D: Layer convergence

- The scale range narrows according to the ROM-informed progression.
- Colored copies converge or disappear through the correct rendering behavior.
- The title approaches its final large size.

Do not invent a generic fade-out unless the ROM or sampled frames support it.

### Stage E: Final white TEMPEST outline

- Large, clean ROM-derived lettering.
- White vector strokes.
- No persistent multicolored title layers.
- Correct approximate screen placement.
- White copyright text.

This final presentation must resemble Neal's supplied MAME final frame.

The title sequence must not end while the logo is still in its intermediate multicolored expansion phase.

## 7. Authorized visual references

Neal's MAME title-sequence frames are located at:

`.\UserData\Video\TitleSequence\`

This directory is explicitly authorized for bounded inspection.

The final MAME frame is:

`AttractMode-frame_2302.png`

Use it as the primary final-state visual reference.

The previously sampled intermediate frames establish the earlier animation stages.

### Image-analysis boundaries

You may inspect a small targeted sample, including:

- One or two rectangle frames.
- One or two small-logo frames.
- One or two expanding-logo frames.
- A few late convergence frames.
- The final frame 2302.

Prefer approximately 8–12 frames total.

If the exact convergence transition is unclear, inspect a few additional frames from the same authorized directory.

Do not:

- Open all approximately 500 frames.
- Generate full contact sheets.
- Run exhaustive image-processing loops.
- Analyze unrelated repository images or screenshots.
- Search outside the authorized directory.
- Modify the original frames.

The frames are visual evidence, not animation assets.

Do not implement a screenshot slideshow.

## 8. Correct final title scale and placement

Use the final MAME frame as the visual target.

The final title should be substantially larger than the current C# candidate.

Preserve:

- ROM-derived letter geometry.
- Letter spacing.
- Relative stroke proportions.
- Centered presentation.

Adjust the existing geometry transformation only as justified by the ROM scale progression and visual reference.

Do not introduce arbitrary per-letter coordinate corrections.

Do not change the accepted global display camera or viewport.

Do not modify gameplay projection.

## 9. Correct copyright presentation

The final MAME frame shows:

`© MCMLXXX ATARI`

in white.

Required:

- White copyright text in the final title state.
- Placement closer to the MAME reference.
- Stable positioning independent of logo scale.
- No overlap with the title.
- Existing vector lettering retained.

Do not introduce a new elaborate copyright color-cycle system.

Intermediate copyright colors may remain a simple ROM-informed project translation.

The final white appearance is the important acceptance target.

## 10. Preserve renderer architecture

Continue using the existing title-rendering interface and pure vector geometry generation.

The renderer should remain:

- Deterministic.
- Fixed-step driven.
- Independent of wall-clock time.
- Independent of gameplay simulation.
- Bounded in vector output.
- Testable without Raylib.

Use a small explicit animation-state representation if needed.

The completion indication should be based on the animation's actual terminal state.

Avoid adding a generic animation framework.

Do not redesign AttractFlowCoordinator beyond the minimal completion-handling change.

## 11. Attract coordinator integration

The title phase must now advance based on animation completion rather than a fixed 500-tick duration.

Preserve:

- The existing attract phase order.
- Four demonstration recordings.
- Natural recording endpoints.
- 15-tick black transitions.
- 700-tick leaderboard.
- Start interruption.
- Silent audio.
- Normal gameplay startup.
- Command-line behavior.
- Post-game return.

Only the title phase's completion condition should change.

Ensure:

1. The title animation starts from its initial state each time.
2. Elapsed title ticks advance deterministically.
3. Completion occurs once.
4. The coordinator advances to the next attract phase.
5. The next title cycle starts cleanly.
6. Start can interrupt at any point, including the final title state.

Do not allow the title phase to become an infinite loop.

## 12. Automated validation

Add focused tests covering:

### Animation progression

- Rectangle stage.
- Small-logo appearance.
- Multicolored expansion.
- Layer convergence.
- Final white outline.
- Correct stage ordering.
- Deterministic progression.
- Terminal completion indication.

### Final frame

- Final logo uses ROM-derived geometry.
- Final scale is substantially larger than the previous candidate.
- Final title color is white.
- No intermediate colored layers remain.
- Final copyright is white.
- Final copyright position is stable.
- All vector coordinates are finite.
- No unintended clipping.

### Completion behavior

- Title duration is not constrained to 500 ticks.
- Completion occurs from animation state.
- Coordinator advances only after completion.
- No premature transition.
- No repeated completion event.
- Repeated attract cycles restart the animation correctly.
- Start interruption remains responsive.

### Regression protection

- Existing attract demonstration order remains unchanged.
- Black transitions remain 15 ticks.
- Leaderboard remains 700 ticks.
- Silent audio remains correct.
- Normal gameplay audio restoration remains correct.
- Command-line configuration remains correct.
- Leaderboard and Game Over behavior remain unchanged.

Run focused title and attract tests, relevant neighboring rendering regressions, a fresh Release build, and `git diff --check`.

Use explicit timeouts.

Do not run extended gameplay campaigns or unrelated full test suites.

Do not launch the interactive game for Neal's manual acceptance.

## 13. Scope restrictions

Do not modify:

- Enemy behavior.
- Gameplay timing.
- The accepted 20 Hz firing cadence.
- Level configurations.
- Test Player strategy.
- Recorded-input files or formats.
- Leaderboard ranking or persistence.
- HUD rendering.
- Game Over presentation.
- MAME MCP.

Do not implement:

- Random attract demonstrations.
- Adaptive self-play.
- Machine learning.
- New title audio.
- New gameplay controls.
- New attract presentations.
- Bitmap animation.
- Phosphor persistence or bloom effects.

Preserve all pre-existing worktree and index changes.

Do not stage, commit, or push.

## 14. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create a corresponding concise date-prefixed correction report under:

`AI-Logs/Reports`

Do not modify historical reports.

Include:

### Root cause

- Why the previous animation ended prematurely.
- How the ROM progression reaches the final title state.
- What was missing from the first implementation.

### Correction

- Files changed.
- Revised animation stages.
- Scale/layer convergence.
- Final title geometry and color.
- Copyright correction.
- Natural completion mechanism.
- Coordinator integration.

### Validation

- Focused test results.
- Attract regression results.
- Release build result.
- Diff integrity.
- Any blocked or incomplete validation.

### Manual acceptance

Mark as PENDING.

Provide the exact launch command:

`dotnet run --project src\Tempest.Game`

Neal will evaluate:

1. Full rectangular tunnel animation.
2. Small logo appearance.
3. Multicolored logo expansion.
4. Layer convergence.
5. Final large white title.
6. Copyright appearance.
7. Natural animation duration.
8. Transition to the next attract demonstration.
9. Start-key responsiveness.
10. Preservation of accepted attract behavior.

Do not claim manual acceptance before Neal confirms it.

## 15. Completion criteria

The candidate is ready for manual acceptance when:

1. The animation is no longer constrained to 500 ticks.
2. All ROM-informed visual stages complete.
3. The multicolored title converges into the large white final outline.
4. Copyright text matches the final MAME presentation.
5. The title reports natural completion.
6. The attract coordinator advances only after completion.
7. The accepted attract sequence remains unchanged otherwise.
8. Relevant automated validation passes.
9. No gameplay or leaderboard behavior changes.

If a required correction or validation step fails, report the actual limitation and stop.

Do not begin another broad investigation or correction cycle automatically.

Stop after implementation, automated validation, and reporting.

TEMPEST-END-ATARI-TITLE-NATURAL-COMPLETION-CORRECTION
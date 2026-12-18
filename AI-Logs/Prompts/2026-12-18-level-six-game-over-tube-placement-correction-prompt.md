# Tempest C#: Correct Level 6 Game Over Tube Placement Regression

**Task type:** Focused diagnosis, correction, and automated validation

**Scope:** Level 6 tube presentation during the Game Over transition

**Objective:** Ensure the tube retains its correct active-gameplay placement when Level 6 enters Game Over.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not automatically appended context.

If exactly one valid token cannot be found, stop before any project or repository action and explain why.

## 1. Accepted baseline

The Tempest C# leaderboard and active gameplay HUD have passed Neal's manual acceptance.

Confirmed:

- Leaderboard qualification works.
- Initials entry works.
- All eight high scores persist between launches.
- Leaderboard presentation is accepted.
- White highlighting of the qualifying score is intentional.
- Active gameplay HUD alignment is accepted.
- HUD rendering looks perfect to Neal.
- No further leaderboard or HUD changes are requested.

**Treat these systems as frozen for this milestone.**

The accepted production gameplay range is Levels 1–99.

The production enemy-firing cadence remains 20 Hz.

Do not reopen timing, leaderboard, or HUD development.

## 2. Reported regression

Neal discovered a rendering regression specific to Level 6 during Game Over.

The Level 6 tube changes its apparent screen placement when the game enters the Game Over presentation.

This is incorrect.

**The tube must retain the same presentation geometry, scale, perspective, orientation, and screen position that it had during normal Level 6 gameplay.**

Only the intended Game Over presentation elements should change.

Neal does not know whether this defect was introduced by recent changes or existed previously.

Do not assume the HUD or leaderboard changes caused it.

Identify the actual cause from current code and evidence.

## 3. Authorized screenshots

Two screenshots are explicitly authorized for inspection.

### Incorrect placement

`.\UserData\Screenshots\GameOver-Level-6.png`

This shows the Level 6 tube during Game Over with incorrect placement.

### Correct placement

`.\UserData\Screenshots\Level-6-proper-Tube-Rendering.png`

This shows the intended Level 6 tube placement.

**The second screenshot is the authoritative visual target.**

Compare the two images directly.

Focus on:

- Tube apex position.
- Tube rim position.
- Vertical placement.
- Overall scale.
- Perspective.
- Alignment relative to the screen and HUD.

Do not assume that a difference in screenshot timing or transient gameplay objects represents a tube-geometry defect.

### Image-analysis restrictions

You may inspect only these two explicitly identified screenshots.

Do not search for, enumerate, inspect, or analyze other repository screenshots, images, video frames, contact sheets, or visual assets.

Do not modify the supplied screenshots.

Do not generate additional screenshots or contact sheets unless explicitly necessary for a narrowly scoped automated regression fixture and permitted by the existing project instructions.

No broad image analysis is authorized.

## 4. Diagnose the presentation discrepancy

Begin with a bounded examination of the existing Level 6 rendering and Game Over transition paths.

Determine:

1. Which presentation parameters are used during normal Level 6 gameplay.
2. Which parameters are used when Level 6 enters GameOverPresentation.
3. Whether the Game Over transition changes or replaces any tube presentation state.
4. Whether a default projection, camera, viewport, scale, or vertical offset is being substituted.
5. Whether the rendering path uses a different transform or composition during Game Over.
6. Whether Level 6's reusable tube-shape presentation configuration is preserved.

Compare the effective transforms before and after the transition.

Prioritize the first demonstrated difference capable of explaining the incorrect placement.

### Important architectural constraint

Tempest Levels 1–16 define the reusable tube-shape cycle.

Later levels reuse those shapes.

Do not introduce a Level-6-only coordinate correction if the actual defect concerns shared presentation-state handling.

If the correction belongs to the reusable tube-shape or common Game Over rendering path, implement it there.

Do not alter accepted tube geometry or gameplay coordinates.

## 5. Identify the root cause before editing

Before making a production change, establish:

- The relevant rendering or transition method.
- The incorrect state or transform.
- Why normal gameplay renders correctly.
- Why Game Over produces different placement.
- The smallest correction that preserves the intended presentation state.

Do not immediately change numerical offsets.

Do not fit a new projection formula to the screenshots.

Do not introduce a compensating vertical translation simply to make the Game Over screenshot look correct.

The intended correction is to preserve or reuse the already-correct active-gameplay tube presentation.

If the cause cannot be established within a bounded investigation, stop and report the limitation rather than experimenting with arbitrary values.

## 6. Implement the smallest correction

Once the cause is established, make the smallest maintainable code change necessary.

Required behavior:

- Level 6 tube placement remains unchanged when entering Game Over.
- Tube scale remains unchanged.
- Tube perspective remains unchanged.
- Tube orientation remains unchanged.
- The accepted Game Over text and celebration continue normally.
- The accepted HUD remains unchanged.
- The accepted leaderboard remains unchanged.

Do not alter gameplay model geometry.

Do not change enemy, projectile, collision, or player behavior.

Do not introduce a new presentation mode or lifecycle state.

Use existing rendering architecture.

Add a concise maintainability comment only where the reason for preserving presentation state would otherwise be unclear.

## 7. Automated regression validation

Add focused regression coverage for the demonstrated defect.

### Level 6

Verify that the effective tube presentation parameters remain equivalent between:

1. Active Level 6 gameplay.
2. GameOverPresentation.
3. Any subsequent Game Over phase where the tube is intentionally visible.

Compare the actual presentation inputs or resulting geometry used by the renderer.

Do not merely assert that the same configuration object exists if the rendering path can still apply a different transform.

### Control levels

Use a small representative set of already accepted tube shapes to ensure the correction does not introduce a shared rendering regression.

Prefer one other open tube and one enclosed tube where relevant.

Do not run a full 99-level visual investigation.

### Existing behavior

Verify that:

- The accepted Game Over sequence remains unchanged.
- The HUD remains unchanged.
- The leaderboard remains unchanged.
- Tube presentation remains correct during ordinary gameplay.
- No unrelated presentation or gameplay behavior changes.

Run focused tests, relevant neighboring regression tests, an appropriate Release build, and `git diff --check`.

Use bounded execution.

Do not run extended headless gameplay campaigns unless a specific focused test requires a short bounded scenario.

Do not launch the interactive game for Neal's manual acceptance.

## 8. Scope restrictions

Do not modify:

- Leaderboard ranking or persistence.
- Initials entry.
- Leaderboard presentation.
- Accepted active gameplay HUD.
- Game Over text or celebration effects.
- Game Over animation timing.
- Gameplay geometry.
- Enemy behavior.
- Player movement.
- Collision behavior.
- Level configurations.
- Test Player strategy.
- Recorded-input playback.
- MAME MCP.
- The accepted 20 Hz firing cadence.

Do not investigate unrelated visual defects.

Do not recalibrate other tube shapes.

Do not stage, commit, or push.

Preserve all pre-existing worktree and index changes.

## 9. Documentation and reporting

Save this prompt under `AI-Logs/Prompts`.

Create a corresponding concise date-prefixed correction report under `AI-Logs/Reports`.

Do not modify historical reports.

The report must include:

### Root cause

- Relevant files and methods.
- Confirmed incorrect behavior.
- Why the Game Over presentation differed.
- Whether the defect was demonstrably introduced recently or its origin remains unknown.

Do not speculate about the regression's history without evidence.

### Correction

- Files changed.
- Exact presentation-state correction.
- Why the correction preserves normal gameplay placement.
- Whether the fix applies through shared tube-shape infrastructure.

### Validation

- Focused test results.
- Representative control-level results.
- Release build result.
- Diff integrity.
- Any blocked or incomplete validation.

### Manual acceptance

Clearly mark manual acceptance as PENDING.

Provide the exact command Neal should use to launch Level 6.

Identify the expected Game Over behavior.

Do not claim that Neal has accepted the correction until he confirms it.

## 10. Completion criteria

The candidate is ready for manual acceptance when:

1. Level 6 uses the same tube placement during Game Over as during normal gameplay.
2. The correction addresses a demonstrated presentation-state discrepancy.
3. No arbitrary Level 6 offset is introduced.
4. The accepted Game Over sequence remains unchanged.
5. The accepted HUD and leaderboard remain unchanged.
6. Representative other tube shapes show no new rendering regression.
7. Relevant automated validation passes.
8. The correction report identifies the root cause and actual validation results.

If the cause remains uncertain or validation is blocked, stop and report the limitation.

Do not begin another investigation or correction cycle automatically.

Stop after implementation, automated validation, and reporting.

TEMPEST-END-LEVEL-SIX-GAME-OVER-TUBE-PLACEMENT-CORRECTION
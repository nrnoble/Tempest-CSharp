# Tempest C#: Implement Full Arcade-Style Attract Mode

**Task type:** Bounded implementation and automated validation

**Milestone:** Full arcade-style attract mode

**Objective:** Implement Neal's explicitly specified attract sequence using four existing gameplay recordings, the accepted leaderboard, and the supplied title PNG.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not automatically appended context.

If exactly one valid token cannot be found, stop before any project or repository action and explain why.

## 1. Accepted baseline and authority

The leaderboard, active gameplay HUD, and Game Over presentation milestones are complete, manually accepted, documented, committed, and pushed.

Do not modify their accepted behavior.

The existing production campaign supports Levels 1–99.

The accepted enemy-firing opportunity cadence remains 20 Hz.

The current Test Player remains unchanged.

The previous attract-mode investigation is available at:

`AI-Logs/Reports/2026-12-18-arcade-attract-mode-investigation-report.md`

Use its architectural findings where useful.

However, **Neal's explicit attract sequence in this task supersedes the investigation's recommendations concerning demonstration selection, presentation order, and timing.**

Do not repeat the ROM investigation.

Do not use MAME MCP.

## 2. Exact attract-mode sequence

Implement the following repeating sequence.

All durations are measured in existing C# fixed simulation ticks at 60 Hz.

### Cycle 1: Level 7 demonstration

1. Black screen: **15 ticks**
2. Play `level-7-1.json` until recorded input ends.
3. Black screen: **15 ticks**
4. Display leaderboard: **700 ticks**
5. Black screen: **15 ticks**
6. Display title screen: **500 ticks**

### Cycle 2: Level 1 demonstration

1. Black screen: **15 ticks**
2. Play `level-1-1.json` until recorded input ends.
3. Black screen: **15 ticks**
4. Display leaderboard: **700 ticks**
5. Black screen: **15 ticks**
6. Display title screen: **500 ticks**

### Cycle 3: Level 2 demonstration

1. Black screen: **15 ticks**
2. Play `level-2-1.json` until recorded input ends.
3. Black screen: **15 ticks**
4. Display leaderboard: **700 ticks**
5. Black screen: **15 ticks**
6. Display title screen: **500 ticks**

### Cycle 4: Level 5 demonstration

1. Black screen: **15 ticks**
2. Play `level-5-1.json` until recorded input ends.
3. Black screen: **15 ticks**
4. Display leaderboard: **700 ticks**
5. Black screen: **15 ticks**
6. Display title screen: **500 ticks**

After Cycle 4, return to Cycle 1 and repeat indefinitely until the player starts a game or exits the application.

**Do not reorder, omit, or combine these phases.**

The black-screen transitions are intentional.

Do not substitute ROM-derived timing values.

## 3. Required files

All attract assets are located under:

`.\src\Tempest.Game\AttractMode\`

### Recorded gameplay

- `level-7-1.json`
- `level-1-1.json`
- `level-2-1.json`
- `level-5-1.json`

### Title image

- `AttractMode-Title.png`

Use these exact files.

Do not substitute other recordings or title assets.

Do not create additional recordings.

Do not modify the supplied recordings.

### File validation

Before implementation, verify that all five files exist.

Inspect only the recording metadata and content necessary to determine:

- Starting level.
- Saved seed.
- Required gameplay configuration.
- Recorded tick count.
- Playback compatibility.
- Natural recording endpoint.

Do not assume all recordings begin at Level 1.

Do not assume their lengths are identical.

If a recording is incompatible with current playback infrastructure, identify the specific incompatibility and determine whether existing supported playback mechanisms can handle it without altering the recording.

Do not silently substitute another recording.

If a required asset is missing or unusable, stop and report the blocker.

## 4. Application startup

For ordinary default application startup:

**Enter attract mode immediately.**

The first presentation must be the 15-tick black screen preceding the Level 7 recording.

Do not start a normal player-controlled game automatically.

After the black screen, begin the Level 7 recording.

Preserve existing development and diagnostic launch modes.

Explicit direct-level launches, headless tests, development playback, and other existing command-line workflows must retain their current behavior unless attract mode is explicitly requested.

Do not make existing automated tests unexpectedly enter an infinite attract loop.

## 5. Demonstration playback

Reuse the existing deterministic C# gameplay playback infrastructure.

Each recording must:

1. Initialize a fresh demonstration game.
2. Restore its recorded starting level, seed, and compatible configuration.
3. Apply recorded inputs at their intended simulation ticks.
4. Render the ordinary visible gameplay presentation.
5. Continue until the recorded input reaches its natural endpoint.
6. End without handing control to live player input.
7. Release the demonstration session.
8. Advance to the next 15-tick black screen.

The recording's endpoint determines demonstration duration.

Do not impose a separate fixed gameplay-demonstration duration.

Do not restart the recording automatically if it ends before the expected gameplay outcome.

Do not let the demonstration continue indefinitely after recorded input ends.

### Playback compatibility

Preserve the accepted recorded-input timing and simulation semantics.

Do not modify the recording format.

Do not alter gameplay timing to make recordings work.

Do not implement frame-offset compensation.

If a recording cannot reproduce its intended sequence, report the specific problem rather than changing accepted gameplay.

## 6. Demonstration isolation

Attract demonstrations must be isolated from real player sessions.

Ensure:

- Demo scores never enter the persistent leaderboard.
- Demo completion never triggers initials entry.
- Demo Game Over does not invoke the ordinary human post-game controller.
- Demo lives and level progression do not affect a subsequent real game.
- Demo random state does not leak into live gameplay.
- Demo inputs are not recorded as new player recordings.
- Demo sessions cannot overwrite existing recordings.
- Demo playback cannot modify persistent leaderboard data.
- Demo sessions do not change persistent game settings.

Use a separate TempestGame instance for each demonstration.

Discard that instance when its recording ends or the player starts a real game.

Do not add attract-specific behavior branches throughout enemy or combat classes.

## 7. Leaderboard presentation

Reuse the existing accepted leaderboard implementation.

Display it for exactly **700 fixed ticks** during each cycle.

Requirements:

- Show the current persisted top eight scores.
- Use the accepted leaderboard layout and colors.
- Do not highlight a qualifying player entry during attract mode.
- Do not enter initials-entry mode.
- Do not change ranking or persistence.
- Do not modify the accepted leaderboard renderer.

The attract leaderboard must be display-only.

Use an appropriate read-only leaderboard screen model.

Do not route attract presentation through the human post-game qualification controller.

## 8. Title presentation

Use the supplied image:

`.\src\Tempest.Game\AttractMode\AttractMode-Title.png`

Display it for exactly **500 fixed ticks**.

### Title rendering requirements

- Load the PNG using the existing application asset-loading conventions.
- Preserve its aspect ratio.
- Fit it appropriately within the accepted application presentation.
- Avoid stretching or clipping.
- Use a black background where needed.
- Release graphical resources correctly.
- Preserve existing window and display behavior.

The supplied PNG is the complete title presentation for this milestone.

**Do not implement the animated vector title yet.**

The title presentation should be isolated behind a small rendering boundary so the PNG can later be replaced with a rendered animation without redesigning the attract sequence.

### Visual-analysis restriction

The title PNG is explicitly authorized for inspection.

Do not search for, enumerate, open, inspect, or analyze unrelated repository images, screenshots, video frames, contact sheets, or visual assets.

No other image analysis is authorized.

## 9. Black-screen transitions

Each black-screen phase lasts exactly **15 fixed ticks**.

During these phases:

- Render a completely black screen.
- Do not render the HUD.
- Do not render the leaderboard.
- Do not render the title.
- Do not render gameplay.
- Do not advance demonstration gameplay.
- Do not retain visible content from the preceding phase.

The attract controller must still process Start and Escape input during black screens.

Avoid off-by-one timing errors.

## 10. Player input

Neal explicitly confirmed:

**Use the existing Start keys.**

Reuse the application's existing Start/restart input mapping, including the established R/P aliases where applicable.

Do not invent a new Start key.

Do not change existing key bindings.

### Start behavior

At any point during attract mode, including:

- Black screens.
- Recorded gameplay.
- Leaderboard.
- Title screen.

Pressing an existing Start key must:

1. Immediately interrupt attract mode.
2. Discard the active demonstration, if any.
3. Discard pending demonstration input.
4. Clear stale spinner/mouse movement.
5. Construct a fresh normal player-controlled game.
6. Begin normal gameplay at Level 1.
7. Preserve ordinary player controls.

The Start keypress must be consumed by the attract controller.

It must not accidentally trigger a second action on the first live gameplay frame.

### Escape behavior

Escape exits the application using the existing supported quit mechanism.

### All other input

During attract mode, ignore:

- Spinner movement.
- Left/right movement controls.
- Fire.
- Super Zapper.
- Other gameplay inputs.

Do not allow those inputs to affect the demonstration or start a game.

Preserve the existing Enter/Return behavior if it is already assigned to quitting.

Do not repurpose Enter as Start.

## 11. Front-end coordinator

Implement a small, maintainable attract/front-end coordinator.

It should own:

- Current attract phase.
- Current demonstration index.
- Phase tick counter.
- Active demonstration session.
- Transition decisions.
- Start interruption.
- Return to normal gameplay.

The four demonstrations should be defined in one ordered configuration list.

Do not implement four separate hardcoded control-flow branches.

Prefer a data-driven sequence using the supplied recording paths.

### Suggested phases

- BlackTransition
- AttractDemo
- AttractLeaderboard
- AttractTitle
- PlayerGame
- PlayerPostGame

Use existing project naming conventions where appropriate.

Do not create a generic state-machine framework.

Do not move combat simulation into the coordinator.

Keep the distinction between presentation sequencing and gameplay simulation clear.

## 12. Return to attract mode after a real game

Preserve the accepted real-player Game Over and leaderboard flow.

A completed real game must still:

1. Display the accepted Game Over presentation.
2. Perform high-score qualification.
3. Allow initials entry when qualified.
4. Preserve timeout behavior.
5. Save the updated leaderboard.
6. Display the accepted post-game leaderboard.

After the completed post-game leaderboard has remained inactive for **700 fixed ticks**, return to attract mode at the beginning of Cycle 1.

An existing Start key during the permitted post-game state must continue to start a fresh real game.

Do not interrupt active initials entry merely because an attract timer expires.

Do not change accepted Game Over animation timing or leaderboard behavior.

## 13. Future demonstration flexibility

Neal's longer-term goal is to select demonstrations from:

- Randomly selected recorded gameplay files.
- A future adaptive Test Player capable of playing selected levels.

Do not implement either feature now.

However, keep demonstration selection separate from the attract presentation sequence.

The attract controller should not depend on the internal details of a particular recording.

The future replacement of deterministic playback with adaptive gameplay should not require rewriting black-screen, leaderboard, or title sequencing.

Avoid speculative abstractions beyond what this separation actually requires.

## 14. Automated validation

Add focused tests for:

### Sequence and timing

- Initial 15-tick black screen.
- Level 7 demonstration first.
- Correct recording order: 7, 1, 2, 5.
- Correct transition after each recording endpoint.
- Exactly 15 black ticks between presentations.
- Exactly 700 leaderboard ticks.
- Exactly 500 title ticks.
- Return to Level 7 after Level 5.
- No off-by-one errors.

### Playback

- Each recording initializes at its intended level.
- Each uses its recorded seed/configuration.
- Recorded inputs are consumed at the correct ticks.
- Natural playback completion advances the attract sequence.
- No live-input handoff occurs.
- Missing or invalid recordings fail clearly.

### Input

- Start works during every attract phase.
- Escape exits.
- Other gameplay inputs are ignored.
- Start input does not leak into the new game.
- Stale spinner input is discarded.

### Isolation

- Demo scores never enter the leaderboard.
- Demo completion never starts initials entry.
- Demo playback never writes recordings.
- Demo random state is isolated.
- Real gameplay starts with a fresh Level 1 session.
- Post-game leaderboard returns to attract mode after the specified idle period.

### Rendering

- Black screens contain no previous presentation.
- Existing leaderboard renderer remains unchanged.
- Title image preserves aspect ratio and fits the display.
- Gameplay presentation remains unchanged.

Run relevant focused tests, appropriate integration/regression tests, a Release build, and `git diff --check`.

Use explicit timeouts.

Because this milestone changes application startup and session ownership, include a bounded automated startup smoke test that confirms the default application enters attract mode rather than immediately starting player gameplay.

Do not run unnecessary extended campaigns.

Do not launch the interactive game for Neal's manual acceptance.

## 15. Scope restrictions

Do not modify:

- Enemy behavior.
- Gameplay timing.
- The accepted 20 Hz firing cadence.
- Level configurations.
- Collision behavior.
- Accepted leaderboard ranking or persistence.
- Accepted HUD presentation.
- Accepted Game Over presentation.
- Test Player strategy.
- MAME MCP.
- Existing recording files.
- Existing recording formats.

Do not implement:

- Random demonstration selection.
- Adaptive self-play.
- Machine learning.
- Animated title rendering.
- Coin/credit accounting.
- New gameplay controls.
- Additional attract recordings.

Do not inspect unrelated visual assets.

Preserve all pre-existing worktree and index changes.

Do not stage, commit, or push.

## 16. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create a corresponding concise date-prefixed implementation report under:

`AI-Logs/Reports`

Do not modify historical reports.

The report must include:

### Implementation

- Files changed.
- Attract coordinator design.
- Recording integration.
- Title PNG rendering.
- Leaderboard reuse.
- Input interruption.
- Demo isolation.
- Post-game return behavior.

### Validation

- Automated test results.
- Startup smoke-test result.
- Release build result.
- Diff integrity.
- Any blocked or incomplete validation.

### Manual acceptance

- Clearly mark as PENDING.
- Provide the exact default launch command.
- State the expected four-demonstration sequence.
- Identify any remaining presentation limitations.

Do not ask Neal to answer questions during unattended execution.

Do not claim manual acceptance before Neal confirms it.

## 17. Completion criteria

The attract-mode candidate is ready for manual acceptance when:

1. Default startup begins with the 15-tick black screen.
2. Recordings play in the exact order 7, 1, 2, 5.
3. Each recording ends at its natural endpoint.
4. Every black transition lasts 15 ticks.
5. The accepted leaderboard displays for 700 ticks.
6. The supplied PNG title displays for 500 ticks.
7. The cycle repeats indefinitely.
8. Existing Start keys interrupt any attract phase and begin fresh Level 1 gameplay.
9. Escape exits normally.
10. Other gameplay input is ignored during attract.
11. Demo sessions cannot affect real scores or persistent data.
12. Accepted real-player Game Over and leaderboard behavior remains intact.
13. Relevant automated validation passes.

If a required asset, recording, or validation step fails, stop and report the exact limitation.

Do not substitute assets or alter accepted gameplay to force success.

Do not begin another investigation or correction cycle automatically.

Stop after implementation, automated validation, and reporting.

TEMPEST-END-FULL-ARCADE-ATTRACT-MODE-IMPLEMENTATION
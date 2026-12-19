# Tempest C#: Hold the Final White TEMPEST Frame for Three Seconds

**Task:** Focused implementation correction and automated validation.

**Objective:** Preserve the existing manually accepted Atari title animation, but hold its actual final white TEMPEST frame on screen for exactly three seconds before advancing the attract sequence.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

If the token check fails, stop before any project action and explain why.

## 1. Accepted baseline

Neal manually tested and accepted the corrected ROM-informed title animation. Preserve its accepted geometry, colors, scaling, positioning, and progression.

The existing animation:

- animates the rectangular tunnel;
- introduces the small TEMPEST logo;
- expands the multicolored layered lettering;
- converges into the final large white TEMPEST outline;
- displays the white copyright text;
- uses natural animation completion rather than the former 500-tick limit.

Do not modify the animation itself. Only add the requested final-frame hold.

## 2. Exact required behavior

At the 60 Hz fixed-step cadence, the terminal presentation must remain visible for 180 ticks:

1. Let the existing animation reach its actual terminal state.
2. Display the large white TEMPEST lettering, white copyright, and black background.
3. Begin the 180-tick hold when the terminal frame is first displayed.
4. Keep that exact presentation throughout the hold.
5. Do not advance animation state during the hold.
6. Do not create additional animation progression frames.
7. Do not replace the terminal frame with a black, empty, or other frame.
8. Advance normally after 180 displayed terminal frames.

The first displayed terminal frame counts as the first of the 180 frames. Account for the application's update/draw ordering to avoid 179- or 181-frame results.

## 3. Implementation approach

Inspect:

- `AttractTitleAnimationState`
- `AttractTitleVectorRenderer`
- `AttractFlowCoordinator`

Identify terminal-state and completion handling. Preserve the renderer's terminal state and terminal geometry/colors. Track the hold separately from animation progression, and advance the coordinator only after the completed terminal frame has remained visible for 180 ticks.

Animation completion and final-frame hold completion are separate conditions. Do not reintroduce the removed artificial 500-tick limit.

## 4. Preserve accepted attract behavior

Do not change:

- demonstration order: Levels 7, 1, 2, 5;
- recorded demonstration playback or natural endpoints;
- 15-tick black transitions;
- 700-tick leaderboard presentation;
- Start interruption;
- silent attract audio and gameplay audio restoration;
- command-line gameplay configuration;
- post-game return to attract;
- gameplay or firing cadence;
- leaderboard, HUD, or Game Over presentation.

Start interruption must remain immediately responsive during the hold.

## 5. Focused automated validation

Add or adjust focused tests verifying:

1. terminal animation state remains unchanged;
2. terminal state contains white TEMPEST lettering and white copyright;
3. first terminal display starts the hold;
4. all 180 displayed hold frames are identical;
5. no animation progression occurs during the hold;
6. no blank or black-only replacement appears;
7. the coordinator does not advance early;
8. it advances immediately after frame 180;
9. Start interrupts during the hold;
10. subsequent cycles restart title animation correctly.

Include first-frame and final-two-frame boundaries using the application's update/draw ordering.

Run focused title and attract-coordinator tests, a fresh Release build, and `git diff --check`. Use bounded execution. Do not run unrelated suites or gameplay campaigns.

## 6. Scope restrictions

Do not:

- reinvestigate Atari ROM behavior;
- inspect MAME screenshots;
- change title geometry, colors, copyright position, or speed;
- introduce animation stages;
- modify unrelated rendering or gameplay infrastructure;
- modify MAME MCP;
- stage, commit, or push.

Preserve pre-existing worktree and index changes.

## 7. Documentation and reporting

Save this substantive prompt in `AI-Logs/Prompts/` and create a concise paired correction report in `AI-Logs/Reports/`.

Record changed files, terminal-frame preservation, hold tracking, off-by-one prevention, test/build results, and unresolved issues. Do not modify historical reports. Mark manual acceptance of the final hold **PENDING**. Do not launch the interactive game.

Provide the normal launch command:

```powershell
dotnet run --project src\Tempest.Game
```

## 8. Completion criteria

The correction is ready for Neal's manual acceptance when:

1. the animation plays exactly as before;
2. the final white frame appears normally;
3. the exact presentation remains for three seconds;
4. no additional/replacement frame appears during the hold;
5. the attract sequence advances afterward;
6. Start remains functional;
7. focused validation passes.

Stop after implementation, validation, and reporting. Do not initiate further corrections automatically.

TEMPEST-END-ATARI-TITLE-FINAL-WHITE-FRAME-HOLD

# Tempest: Read-Only Fullscreen and Mouse Capture Investigation

## Mandatory task-integrity check

Read the entire user-provided task before accessing any tools, files, commands, or repository resources.

Locate exactly one standalone completion token beginning with `TEMPEST-END-` near the end of this task.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on a line by itself.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the user's completion token do not invalidate it.

This check detects incomplete or truncated user tasks, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action.

## Objective

Investigate two proposed usability improvements to the Tempest C# game's normal visible application.

1. **F3:** Toggle between windowed presentation and borderless fullscreen.
2. **F4:** Release mouse capture so Neal can use other desktop applications, then automatically restore capture when Tempest regains focus.

**This is a read-only feasibility and architecture investigation. Do not implement changes.**

## 1. F3: Borderless fullscreen

Determine whether the existing Raylib window can reliably toggle between:

- The accepted windowed presentation.
- Borderless fullscreen covering the current monitor.

Required intended behavior:

- Press F3 to enter borderless fullscreen.
- Press F3 again to restore the original windowed mode.
- Preserve the original window size and position.
- Avoid display-resolution changes.
- Preserve Tempest's portrait aspect ratio.
- Avoid stretching or distorting tube geometry.
- Preserve normal gameplay and input behavior.

Prefer borderless fullscreen over exclusive fullscreen unless technical evidence supports another approach.

Investigate:

- Raylib 8.1 window-state APIs.
- Window resizing and monitor dimensions.
- DisplayConfiguration.
- Portrait viewport calculations.
- VectorRenderer coordinate transforms.
- Window restoration behavior.
- Multi-monitor considerations.
- Existing F3 assignments.

Determine whether fullscreen requires changes to the current fixed display configuration or whether existing viewport calculations can adapt safely.

Do not assume fullscreen can be implemented merely by resizing the window.

## 2. F4: Mouse release and recapture

Investigate a control allowing Neal to temporarily release the mouse from Tempest.

Intended behavior:

1. Tempest normally captures the mouse for spinner-style movement.
2. Neal presses F4.
3. The cursor becomes visible and can leave the Tempest window.
4. Neal can select another desktop application.
5. Tempest remains released while another application has focus.
6. When Tempest regains focus, normal mouse capture is restored automatically.

F4 is a release request, not a permanent toggle.

Investigate:

- Current mouse capture and cursor visibility.
- Raylib cursor APIs.
- Existing mouse-delta handling.
- Focus detection.
- Keyboard focus.
- Existing F4 assignments.
- Input-state reset behavior.
- Mouse recapture after focus regain.

The first mouse movement after recapture must not produce an unintended large Blaster movement.

Do not introduce global keyboard hooks or system-wide input interception.

## 3. Focus behavior

Determine the current behavior when Tempest loses focus.

Specifically:

- Does normal gameplay continue?
- Does the visible adaptive Test Player continue?
- Does recorded playback continue?
- Are held keys cleared?
- Does mouse input stop?
- Is the game automatically paused?
- What happens when focus returns?

Distinguish existing accepted behavior from potential improvements.

Do not recommend changing background gameplay or pause semantics unless necessary for safe mouse release and recapture.

## 4. Compatibility

Evaluate the proposed controls in:

- Normal manual gameplay.
- Visible adaptive Test Player.
- Recorded-file playback.
- Attract mode.
- Paused gameplay.
- Existing speed controls.

Preserve:

- F9 live pause.
- Existing playback pause and stepping.
- Up/Down speed adjustment.
- Existing keyboard and spinner controls.
- Deterministic simulation behavior.
- Existing windowed presentation.

The independent headless runner and offline MP4 exporter must remain unaffected.

## 5. Architecture and implementation options

Compare the smallest practical approaches for:

### Fullscreen

- Raylib borderless-window state changes.
- Borderless fullscreen using monitor dimensions.
- Exclusive fullscreen only if necessary.

### Mouse capture

- Existing Raylib cursor capture/release APIs.
- Focus-event-driven recapture.
- Any necessary mouse-delta reset.

For each approach, identify:

- Technical feasibility.
- Required code changes.
- Regression risks.
- Platform limitations.
- Maintenance complexity.

Recommend the simplest reliable implementation.

Do not automatically favor a proposed approach if source evidence supports a better one.

## 6. Investigation boundaries

Inspect only relevant source, including:

- Program window initialization and main loop.
- DisplayConfiguration.
- VectorRenderer.
- InputSystem.
- Existing window/focus handling.
- Relevant Raylib-cs 8.1 APIs.
- Existing control tests.

Use the current active repository source.

Ignore unrelated open editor files and repository artifacts.

Do not inspect screenshots, images, video frames, contact sheets, or unknown visual assets.

Do not launch the interactive game.

Do not modify production source, tests, README, or durable documentation.

Do not install dependencies.

Do not stage, commit, or push.

Any optional diagnostic command must be bounded and noninteractive.

## 7. Required report

Provide a concise technical report answering:

1. Is F3 borderless fullscreen feasible?
2. Can the original window size and position be restored reliably?
3. Can the existing portrait presentation remain geometrically correct?
4. Is F4 mouse release feasible?
5. Can mouse capture safely resume on focus regain?
6. What focus and input-state risks exist?
7. Are F3 or F4 currently assigned?
8. What is the smallest maintainable implementation?
9. What focused tests are needed?
10. Are any user decisions required before implementation?

Clearly distinguish verified findings from untested expectations.

Include a bounded implementation plan for a future separately authorized milestone.

Do not implement that plan.

## 8. Exact AI-log deliverables

Save this substantive prompt as:

`AI-Logs/Prompts/2026-12-27-fullscreen-mouse-capture-feasibility-investigation-prompt.md`

Save the paired report as:

`AI-Logs/Reports/2026-12-27-fullscreen-mouse-capture-feasibility-investigation-report.md`

These are the only repository file writes authorized.

Do not modify historical reports.

## 9. Completion

Report:

- Fullscreen feasibility.
- Mouse-release feasibility.
- Recommended architecture.
- Expected code changes.
- Input/focus safeguards.
- Regression-testing requirements.
- Remaining uncertainties.
- Whether implementation is ready for Neal's authorization.

Stop after the investigation.

**Success criterion:** Determine whether Tempest can safely support F3 borderless fullscreen and F4 temporary mouse release with automatic recapture, while preserving accepted gameplay, rendering, and input behavior.

TEMPEST-END-FULLSCREEN-MOUSE-CAPTURE-FEASIBILITY

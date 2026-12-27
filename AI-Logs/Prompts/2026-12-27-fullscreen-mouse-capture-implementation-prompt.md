# Tempest: Implement F3 Borderless Fullscreen and F4 Mouse Release

## Completion-token and task-integrity rule

Locate exactly one standalone completion token beginning with `TEMPEST-END-`.
The token must contain only uppercase ASCII letters, digits, and hyphens and
appear on a line by itself. Missing, malformed, incomplete, or duplicated tokens
require stopping before repository action.

## Objective

Use the accepted feasibility investigation at
`AI-Logs/Reports/2026-12-27-fullscreen-mouse-capture-feasibility-investigation-report.md`
to implement a visible candidate with two controls:

1. F3 toggles Raylib borderless fullscreen.
2. F4 temporarily releases mouse capture and capture is restored automatically
   when Tempest regains focus.

Do not pursue unrelated calibration or presentation redesign.

## F3 requirements

- Remove borders/title bar and use the current monitor without changing its
  display resolution.
- Fit the complete 3:4 portrait presentation uniformly into the visible host.
- Scale gameplay, HUD, overlays, enemies, score, lives, and all visible menus
  together. Do not stretch the portrait viewport across a landscape host.
- Use one responsive visible-host layout for gameplay, visible adaptive play,
  recording playback, attract mode, leaderboard, starting-level selection,
  overlays, and diagnostics.
- At 1600x1280, reproduce the accepted 960x1280 viewport, left 320, output
  scale 1.6, and existing cameras exactly.
- Save and restore original width, height, position, and relevant monitor
  information. Restore through a bounded state mechanism if Raylib applies the
  transition across a frame boundary.
- Use `ToggleBorderlessWindowed()`, not exclusive fullscreen.
- Preserve complete-frame screenshots, including fullscreen side margins.

## F4 and focus requirements

- A focused F4 press releases capture once, enables and shows the cursor, and
  allows movement outside Tempest.
- Repeated F4 presses while released are inert.
- Keep capture released while unfocused and recapture on the first focus regain.
- Suppress mouse gameplay movement while released.
- Discard pending mouse deltas at transitions and suppress the first sample after
  recapture.
- Reset stale held-key/repeater and press-edge state at focus transitions.
- Apply mouse filtering at the input-acquisition boundary so simulation and
  recording receive the same effective input.
- Do not pause/resume gameplay because of focus or F4.
- Preserve local keyboard input and do not install global hooks.

## Preservation constraints

Do not change adaptive strategy, simulation, enemies, RNG, production levels,
recording formats/playback controls, headless campaigns, Option C, speed
controls, or audio behavior.

The offline MP4 path must retain its hidden 1600x1280 render texture, 960x1280
RGB crop, FFmpeg path, and deterministic output. The responsive visible layout
must not enter that path.

Preserve unrelated tracked/untracked files, especially the separate uncommitted
`tests/Tempest.Game.Tests/AttractModeTests.cs` correction. Do not stage, commit,
or push.

## Required automated validation

Add focused tests for:

- F3/F4 rising edges and repeated-key behavior.
- Saved geometry and exact bounded restoration.
- Accepted 1600x1280 equivalence.
- 1920x1080, portrait, ultrawide, and unusual dimensions.
- 3:4 aspect, centering, camera/scissor agreement, and no clipping/distortion.
- F4 release, blur persistence, focus recapture, delta discard, first-sample
  suppression, held-key reset, and normal input recovery.
- Relevant rendering, input, pause/speed, playback, attract, leaderboard,
  starting-level, and MP4 export regressions.

Run bounded targeted commands, an appropriate fresh Release build, and
`git diff --check`. Do not launch the interactive game.

## Manual acceptance

After automated validation, stop and provide the exact normal launch command.
Neal must manually inspect F3 scaling/restoration and F4 release/select-app/
focus-return behavior. Automated geometry is not visual acceptance.

## Documentation and records

- Update README with F3/F4 controls.
- Add concise maintainability comments for responsive layout, window-state, and
  focus-transition behavior.
- Save this prompt as
  `AI-Logs/Prompts/2026-12-27-fullscreen-mouse-capture-implementation-prompt.md`.
- Save the paired candidate report as
  `AI-Logs/Reports/2026-12-27-fullscreen-mouse-capture-implementation-report.md`.
- Do not modify historical reports or durable behavior docs before manual
  acceptance.

## Required closeout

Report implementation, files, layout/input behavior, exact validation, build,
limitations, manual command, and acceptance status.

TEMPEST-END-FULLSCREEN-MOUSE-CAPTURE-IMPLEMENTATION

# Tempest: Correct F4 Mouse Recapture and Confinement

## Objective

Correct the confirmed defect in the current uncommitted F3/F4 candidate. F3
borderless fullscreen is accepted and must remain unchanged. F4 currently
releases the mouse correctly, but recapture can hide the cursor without restoring
GLFW confinement. Also add deliberate left-click recapture while Tempest remains
focused.

## Required behavior

- F4 releases the mouse, shows the cursor, and allows focus and cursor movement
  outside Tempest.
- On focus regain, restore actual Raylib mouse confinement and cursor hiding after
  at most one bounded deferred frame.
- A deliberate left click inside the already-focused released application
  recaptures the mouse.
- Recapture must discard stale mouse delta, suppress the recapture click, and
  prevent an unintended shot, menu choice, or Blaster jump.
- Movement alone must not recapture.
- Gameplay remains active while unfocused; keyboard input remains local to the
  focused window; normal sensitivity and recording semantics remain unchanged.
- Apply capture-state and delta suppression at the input-acquisition boundary.
- Preserve F3 window restoration, responsive portrait layout, gameplay/HUD
  geometry, attract/leaderboard presentation, screenshots, and MP4 dimensions.
- Do not use a Windows-specific confinement workaround unless Raylib support is
  demonstrably insufficient.

## Scope

Inspect and change only the relevant mouse-capture, focus/window loop, input
acquisition, and focused test paths. Do not modify adaptive strategy, gameplay
mechanics, enemy behavior, fixed-step simulation, level configuration, recording
formats, playback controls, headless campaign code, Option C reconstruction, F3
presentation, or MP4 export. Preserve unrelated tracked and untracked work,
including the separate `AttractModeTests.cs` correction.

## Validation

Add focused coverage for release visibility, F4 idempotence, focus loss, focus
regain, native capture request, cursor hiding not proving capture, bounded
deferred recapture, click recapture and consumption, first-delta suppression,
normal input resumption, stale-input reset, and unchanged F3 behavior. Run
focused regressions, a Release build, and `git diff --check`. Do not run the full
solution suite.

## Manual acceptance and records

Do not launch the interactive game. After automated validation, provide the
normal launch command. Neal will verify windowed release/focus recapture,
click-to-recapture without gameplay activation, and the same sequence in F3
fullscreen. Save the paired report at
`AI-Logs/Reports/2026-12-27-f4-mouse-recapture-confinement-correction-report.md`.
Do not modify historical reports or durable behavior notes. Do not stage,
commit, or push.

TEMPEST-END-F4-MOUSE-RECAPTURE-CONFINEMENT-CORRECTION

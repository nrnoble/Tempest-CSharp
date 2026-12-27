# Fullscreen and Mouse Capture Feasibility Investigation

## Executive summary

- **F3 borderless fullscreen is feasible**, but only if the visible host layout becomes responsive. The present 1600x1280 host, 960x1280 portrait viewport, camera offsets, and scissor rectangles are fixed constants. Merely calling Raylib's borderless toggle would resize the OS window without preserving the accepted presentation on arbitrary monitor dimensions.
- **F4 temporary mouse release is feasible** with Raylib's existing cursor unlock/lock APIs and local `IsWindowFocused()` polling. No global keyboard hook or system-wide interception is needed.
- **Original window size and position can be restored by design**, but this needs application-owned snapshots plus a `SetWindowSize`/`SetWindowPosition` restore. The installed Raylib-cs API documentation verifies the toggle and sizing APIs; exact cross-platform restoration is not runtime-verified by this read-only investigation.
- **The portrait presentation can remain geometrically correct** by uniformly fitting the 600x800 logical portrait surface inside the current host, centering it, letterboxing/pillarboxing as required, and deriving all portrait cameras/scissors from that fitted rectangle.
- **Implementation is ready for Neal's authorization.** No gameplay geometry or simulation rules need change.

Evidence labels in this report:

- **VERIFIED**: established by the active repository source or installed Raylib-cs 8.1 XML API documentation.
- **UNTESTED EXPECTATION**: strongly supported by the API behavior but not exercised by this read-only, no-launch investigation.
- **UNKNOWN**: not established by the permitted evidence.

## Starting state and authority

- Task class: read-only feasibility/architecture investigation.
- Completion token: exactly one valid standalone token, `TEMPEST-END-FULLSCREEN-MOUSE-CAPTURE-FEASIBILITY`.
- Current branch/upstream: `master...origin/master`.
- Current HEAD: `8c3d25b2273d3c15ad8df4835a4765a6c8d3811b`.
- Pre-existing tracked modification preserved: `tests/Tempest.Game.Tests/AttractModeTests.cs`.
- Pre-existing untracked material was preserved, including `.cursor/`, AI-Logs records, `TEMP/`, `UserData/`, and test-result artifacts.
- No production source, test, README, durable documentation, or Git state was changed. Only the two explicitly authorized AI-log files are written.
- No interactive application was launched and no dependencies were installed.

## Verified current behavior

### Window and display

- `Program` creates a fixed 1600x1280 Raylib window through `VectorRenderer.ScreenWidth/ScreenHeight` in [Program.cs](../../src/Tempest.Game/Program.cs).
- [DisplayConfiguration.cs](../../src/Tempest.Game/Rendering/DisplayConfiguration.cs) fixes:
  - host: 1600x1280;
  - portrait logical canvas: 600x800;
  - portrait viewport: 960x1280 at left 320, top 0;
  - uniform portrait output scale: 1.6;
  - portrait playfield zoom and centered camera placement.
- [VectorRenderer.cs](../../src/Tempest.Game/Rendering/VectorRenderer.cs), leaderboard, attract title, starting-level selection, and attract HUD all consume the fixed viewport/camera/scissor values directly.
- **VERIFIED:** the accepted drawing path uses a `BeginMode2D` camera plus host-space scissor; it is geometrically correct only for the current fixed 1600x1280 host.
- **VERIFIED:** resizing the window without replacing or recalculating that host layout can clip, pillarbox incorrectly, or leave the accepted portrait content at the old coordinates. Therefore a fullscreen implementation is not safe as a resize/toggle alone.

### Installed Raylib-cs 8.1 window APIs

The installed package XML for Raylib-cs 8.1 verifies these APIs:

- `ToggleBorderlessWindowed()`: "Toggle window state: borderless windowed, resizes window to match monitor resolution."
- `ToggleFullscreen()`: "Toggle window state: fullscreen/windowed, resizes monitor to match window resolution."
- `GetScreenWidth()` / `GetScreenHeight()`.
- `GetRenderWidth()` / `GetRenderHeight()` (HiDPI-aware).
- `GetCurrentMonitor()`, `GetMonitorPosition(index)`, `GetMonitorWidth(index)`, `GetMonitorHeight(index)`.
- `GetWindowPosition()`, `SetWindowPosition(x, y)`, `SetWindowSize(width, height)`.
- `IsWindowResized()`, `IsWindowFocused()`, `IsWindowState(flag)`.
- `ConfigFlags.BorderlessWindowMode`.

**VERIFIED:** `ToggleFullscreen()` is inappropriate because its documented behavior changes the display resolution to the window resolution. Borderless windowed mode matches the requirement to avoid display-mode changes.

### Existing cursor and mouse input

- `Program` calls `DisableCursor()` immediately after `InitWindow()` and calls `EnableCursor()` only during final cleanup.
- Installed Raylib-cs 8.1 documents:
  - `DisableCursor()`: disable/lock cursor.
  - `EnableCursor()`: enable/unlock cursor.
  - separate `ShowCursor()`, `HideCursor()`, and `IsCursorHidden()`.
- [InputSystem.cs](../../src/Tempest.Game/Systems/InputSystem.cs) acquires mouse movement with `Raylib.GetMouseDelta().X` for gameplay, leaderboard, and starting-level selection. `DiscardMouseDelta()` is currently used for pause/non-player paths.
- **VERIFIED:** F3 and F4 are not assigned. Existing function-key assignments are F9 live pause, F10 live screenshot, and a development/paused-playback F12 screenshot diagnostic.

## Focus behavior

### What continues today

- The visible main loop does not skip updates merely because the window is unfocused.
- Normal manual gameplay still invokes `TempestGame.RunOneStep(...)` each unpaused frame.
- The visible adaptive Test Player advances through `VisibleAdaptivePlayerController.Step(...)` each unpaused frame.
- Active recorded-file playback advances one recorded tick per unpaused frame.
- Attract mode continues its timed transitions, demonstration, player game, and other phases unless F9 has paused it.
- There is no focus-loss pause transition and no focus-gain resume transition.

These are **VERIFIED** source behaviors. They are not new acceptance claims about perceptual behavior on a desktop.

### Input and focus gating today

- `ReadLiveControls()`, `ReadSpeedControls()`, and `ReadPlaybackControls()` poll `IsWindowFocused()` before consuming F9/F10, Up/Down, and playback controls.
- `HeldKeyRepeater.Observe(...)` resets when its `enabled` input is false, so focused speed/pause-step repeat state is prevented from continuing through focus loss.
- `ReadPlayer()`, `ReadLeaderboard()`, the menu input helper, `RestartPressed()`, `ReadQuitReason()`'s Enter branch, and fire checks do **not** explicitly check focus.
- Raylib is a local-window input API rather than a global hook, so keyboard events are expected to be delivered only to the window. However, this investigation did not run a platform test and therefore does not establish how every held-state, button, gamepad axis, or pending mouse delta behaves at blur/restore.
- Mouse input is not explicitly disabled while focus is absent. There is no focus-triggered mouse-delta discard or recapture state machine.

**Risk:** after an F4 release/focus cycle, a residual or cursor-warp delta can enter `ReadPlayer()` unless the implementation deliberately consumes and suppresses it.

## Feasibility answers

1. **Is F3 borderless fullscreen feasible?** Yes, using `ToggleBorderlessWindowed()`, but the active display layout must be dynamic.
2. **Can original size and position be restored reliably?** Yes as an application contract: snapshot `GetScreenWidth()`, `GetScreenHeight()`, and `GetWindowPosition()` before entering, then toggle out and explicitly restore size and position. Raylib-toggle restoration alone is an **UNTESTED EXPECTATION**, so the app should not depend on it.
3. **Can portrait presentation remain correct?** Yes. Fit a 3:4 logical viewport uniformly to the current host dimensions, center it, and use one scale for tube and HUD. This preserves geometry and substitutes letterboxing/pillarboxing for stretching.
4. **Is F4 mouse release feasible?** Yes. F4 should call `EnableCursor()` once and set a local "released" state; it is not another toggle.
5. **Can capture resume safely?** Yes with a focus-edge state machine: after transition from unfocused to focused, call `DisableCursor()`, consume the pending delta, and suppress the first post-recapture mouse-delta read.
6. **What are the focus/input risks?** Residual deltas, press/hold edges surviving focus changes, and processing normal movement/fire while released. The implementation should explicitly neutralize live mouse movement and reset acquired-input edges around capture transitions without pausing the simulation.
7. **Are F3/F4 assigned?** No.
8. **Smallest maintainable implementation?** One visible-window controller/state object plus a dynamic pure display-layout calculation. Keep fixed accepted dimensions for window startup and hidden export.
9. **Focused tests needed?** Pure layout fit/camera/scissor tests, restoration-state tests, F3/F4 key-edge mapping, focus/release/recapture transitions, one-frame delta suppression, and compatibility tests for pause/playback/speed semantics.
10. **User decisions?** None is blocking. The recommended black letterbox/pillarbox behavior and automatic recapture on the next focus transition follow directly from the requested behavior.

## Architecture options

### Fullscreen: Raylib borderless toggle plus responsive layout

- **Feasibility:** High.
- **Required changes:** Add F3 edge handling to the visible loop; snapshot/restore window geometry; calculate a fitted visible layout from current screen/render dimensions; route all visible cameras/scissor rectangles through it.
- **Regression risk:** Medium, because several presentation surfaces currently consume shared static geometry. A single central layout is required to keep gameplay, HUD, leaderboard, title, and starting-level screens aligned.
- **Platform risk:** Low to medium. Monitor selection and HiDPI interpretation need a bounded Windows manual check across the active monitor setup.
- **Maintenance:** Lowest reliable option.

### Fullscreen: manual borderless window sizing

- **Feasibility:** High. Use the active monitor index, monitor dimensions/position, `UndecoratedWindow`/`BorderlessWindowMode`, and `SetWindowSize`/`SetWindowPosition`.
- **Benefit:** More explicit control over target monitor and restoration.
- **Regression risk:** Slightly higher because the application must implement state already exposed by `ToggleBorderlessWindowed()`.
- **Maintenance:** Medium. This is a fallback if Raylib's toggle does not preserve the exact monitor/restore behavior in runtime testing.

### Exclusive fullscreen

- **Feasibility:** High in Raylib.
- **Recommendation:** Reject.
- Raylib documents that `ToggleFullscreen()` resizes the monitor to match the window resolution. This violates the explicit no-display-resolution-change requirement and is unnecessary for the use case.

### Mouse: cursor lock/unlock plus focus edge

- **Feasibility:** High.
- **Required changes:** Local F4 state, focus-edge observation, cursor lock/unlock, and input-delta reset/suppression.
- **Regression risk:** Low if the state object is testable and normal simulation/recording remain outside it.
- **Maintenance:** Low. It uses existing Raylib window-local APIs and does not change simulation code.

## Recommended implementation

### Visible host layout

Introduce a pure, immutable visible host layout that accepts host width/height and produces:

- fitted 600x800 portrait rectangle;
- viewport left/top/width/height;
- uniform portrait scale;
- playfield camera;
- HUD camera;
- legacy 4:3 camera.

For the accepted 1600x1280 host, the calculation must produce exactly the existing:

- 960x1280 viewport;
- left 320, top 0;
- scale 1.6;
- existing playfield and HUD cameras.

The startup and hidden export paths should continue to use the accepted fixed dimensions. The visible runtime should refresh the active layout when:

- F3 toggles borderless mode;
- `IsWindowResized()` reports a host change;
- a meaningful monitor/host size change is detected.

All visible draw surfaces must consume the same layout, including:

- gameplay renderer;
- portrait HUD/overlay;
- leaderboard;
- attract title and black/gameplay/HUD transitions;
- starting-level selection;
- playback paused overlay;
- screenshots, as policy-appropriate full-host captures.

The offline MP4 exporter should remain on the fixed 1600x1280 render texture and fixed 960x1280 crop. It should not read the visible active layout. The headless runner initializes no presentation and remains unchanged.

### Window state

Use a small visible-window controller with:

- `IsBorderlessFullscreen`;
- captured windowed `width`, `height`, and position;
- captured monitor index for diagnostics/decision tests;
- F3 one-shot processing.

On enter:

1. accept F3 only while focused;
2. snapshot current `GetScreenWidth()`, `GetScreenHeight()`, and `GetWindowPosition()`;
3. call `ToggleBorderlessWindowed()`;
4. recalculate layout from the actual host dimensions after the transition.

On exit:

1. call `ToggleBorderlessWindowed()`;
2. explicitly call `SetWindowSize(savedWidth, savedHeight)`;
3. explicitly call `SetWindowPosition(savedX, savedY)`;
4. restore the accepted fixed layout if dimensions match, otherwise calculate the fitted current layout.

Whether order 2/3 needs a frame boundary is an **UNTESTED EXPECTATION**; use the future diagnostic to verify.

### Cursor capture state

Use a small focus/cursor state machine with:

- `Captured` (normal startup/default state);
- `ReleasedPendingBlur`;
- `ReleasedUnfocused`;
- then `Captured` on the first focused transition.

Behavior:

- Startup: `DisableCursor()`.
- Focused F4: call `EnableCursor()` once, mark release requested, and suppress mouse delta.
- F4 while already released has no further effect.
- Focus loss: keep the released state and do not recapture.
- First regain: `DisableCursor()`, clear temporary input edges, consume pending mouse delta, and suppress/neutralize the next mouse-delta sample.
- Normal Alt-Tab when F4 was not requested: do not change the accepted background simulation semantics. Still explicitly reset pending mouse/capture edges on focus transition if needed for safe input.
- Keyboard/gamepad behavior while another application has focus must remain neutral; this can be enforced at the input-acquisition boundary without pausing simulation.

The suppression must be applied at the mouse-delta acquisition layer, not as a special `PlayerInput` correction after recording, so recordings and live simulation continue to consume the same effective input.

## Compatibility

| Mode | Simulation while unfocused | Planned window/capture behavior |
|---|---|---|
| Normal manual game | Continues, as today | F3/F4 available while focused; released mouse does not produce spinner movement |
| Visible adaptive Test Player | Continues, as today | Window controls available; adaptive input unaffected |
| Recorded-file playback | Advances while unpaused, as today | Window controls available; pause/step and recorded inputs preserved |
| Attract mode | Timed/demo/player flow continues, as today | Window controls available on all presentations |
| Paused gameplay | No simulation step except explicit step | F3/F4 still usable; F9 pause state preserved |
| Up/Down speed | Focus-gated today | Preserve repeat/reset and focus gating |
| Headless runner | N/A | Unaffected |
| Offline MP4 exporter | N/A | Fixed hidden 1600x1280 render and 960x1280 crop remain unchanged |

## Bounded future implementation plan

1. Add a pure display-layout value type and replace fixed visible viewport/camera consumers with its calculated values.
2. Preserve accepted constants for startup, hidden export, and offline output; add equivalence tests at 1600x1280.
3. Add a visible-window controller for F3 and explicit windowed-state restoration.
4. Add focus/capture state to F4 handling, including cursor lock/unlock and one-sample delta suppression.
5. Add focused, noninteractive unit tests.
6. Run focused display/input/playback/export tests, then the full relevant regression suite and non-incremental Release build because the shared visible composition root/presentation paths are affected.
7. Run `git diff --check`.
8. Provide Neal with a bounded manual acceptance command. The agent must not launch the interactive game.

## Focused test requirements

- F3/F4 have no existing assignment and only map on press edges.
- Repeated F4 requests do not toggle capture.
- `Unfocused -> Focused` recaptures only after a prior release request and remains released throughout blur.
- Pending mouse delta is consumed/suppressed before the first accepted spinner movement.
- F3 snapshot/restore state preserves exact window width, height, and position.
- Window layout at 1600x1280 exactly matches all accepted current values.
- Uniform fit remains 3:4 for representative landscape, portrait, ultrawide, and unusual odd-sized hosts.
- Cameras, scissor rectangles, and all non-gameplay attract/leaderboard screens share the same fitted viewport.
- F9 pause, playback Space/Left/Right behavior, and Up/Down speed repeat remain unchanged.
- Recorded input determinism is unchanged when window/capture controls are not exercised.
- Hidden MP4 export still emits exactly 960x1280 RGB frames.
- Optional integration diagnostic: one bounded run verifies F3 on the active monitor, F3 restoration, F4 release, focus switch, recapture, and no first-move spike. This is runtime/manual evidence, not implied by the unit tests.

## Remaining uncertainties

- **UNTESTED EXPECTATION:** Raylib/GLFW's exact borderless toggle timing and target monitor in multi-monitor and HiDPI configurations.
- **UNTESTED EXPECTATION:** whether calling `SetWindowSize()`/`SetWindowPosition()` immediately after toggling out is sufficient or must occur on the next frame.
- **UNTESTED EXPECTATION:** Windows desktop decoration, taskbar/work-area, display scaling, and OS window-position adjustment after an exact saved-position restore.
- **UNKNOWN:** user-preferred handling if the active monitor is smaller than the original 1600x1280 restored window. The safest implementation is to restore the exact requested coordinates and dimensions and let the OS handle/clamp; an intentional fallback policy requires manual acceptance.
- **UNKNOWN:** whether live screenshots during fullscreen should retain a full-monitor file or be cropped to the portrait viewport. Geometry is unaffected, but screenshot dimensions change unless this is specified.

## Readiness and next step

**READY FOR SEPARATE IMPLEMENTATION AUTHORIZATION.**

The recommended approach is bounded: Raylib borderless windowed mode, application-owned geometry restoration, one responsive visible layout, and a local F4 focus/capture state machine. No changes to simulation timing, campaign progression, pause semantics, headless playback, or offline MP4 rendering are required.

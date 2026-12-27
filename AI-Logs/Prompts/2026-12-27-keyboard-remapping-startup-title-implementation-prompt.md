# Tempest: Keyboard Remapping and Startup Title Animation

## Objective

Implement one bounded usability milestone containing:

1. Keyboard control remapping.
2. Displaying the existing Tempest title animation when the game normally launches, before attract-mode gameplay begins.

This is an implementation candidate for Neal's manual evaluation. Do not stage, commit, or push.

## Keyboard remapping

Implement these keyboard assignments:

- `1`: Start game.
- `F3`: Preserve borderless fullscreen toggle and windowed restoration.
- `F4`: Preserve mouse release and automatic recapture.
- `F5`: Move existing F9 pause/resume behavior to F5.
- `F6`: Move existing F10 screenshot behavior to F6.

The `1` key must replace the existing keyboard start-game assignment and invoke the complete existing start-game path, including starting-level selection, score/lives initialization, gameplay entry, and attract-mode interruption. Do not introduce a new start-game path. Preserve existing non-keyboard start controls as needed.

Pause must preserve the existing pause semantics, presentation, gameplay state, playback-specific behavior, focus, and mouse capture. F9 must no longer activate pause.

Screenshot must preserve the existing format, destination, filename generation, capture behavior, and error handling. F10 must no longer activate the live screenshot command.

Do not reopen or redesign the accepted F3/F4 behavior.

## Startup title animation

Inspect the current attract-mode state machine and title lifecycle. Prefer initializing normal startup at the existing title-animation stage and reuse its timing, rendering, terminal-frame hold, and transitions.

When Tempest launches normally:

1. The existing Tempest title animation appears first.
2. The title animation plays normally.
3. Its completed title remains visible briefly as needed.
4. Normal attract-mode gameplay follows.
5. The existing attract sequence continues.

If a direct title-stage start is unsuitable, play the existing title once, hold the completed frame for approximately three seconds, and enter normal attract mode. Do not duplicate the renderer or create competing startup-animation systems.

Pressing `1` during the startup animation must immediately invoke the existing start-game behavior without waiting for the animation or terminal hold to finish.

## Launch-mode isolation

Apply title-first startup only to normal interactive launches that would otherwise begin in attract mode. Do not change startup behavior for explicit `--level` launches, recorded-input playback, headless gameplay, headless campaign testing, offline MP4 export, or development diagnostics with explicit startup behavior.

The title must not alter simulation state, RNG behavior, gameplay timing, or the adaptive Test Player controller.

## Presentation safeguards

Preserve title artwork and animation, attract gameplay presentation, fullscreen layout, original windowed presentation, tube geometry and perspective, HUD, leaderboard, colors, timing, and F3/F4 behavior. Do not introduce new effects, geometry, or animation redesigns.

## Focused automated validation

Add or update tests covering:

- `1` invokes the existing start path.
- Starting-level selection remains unchanged.
- F5 invokes existing pause/resume and F6 invokes existing screenshot behavior.
- F9/F10 no longer invoke those commands.
- F3/F4 remain functional.
- Existing non-keyboard controls remain unchanged.
- Normal interactive startup begins with the title animation.
- The title lifecycle completes and attract gameplay follows.
- `1` interrupts the title presentation.
- Existing attract cycling remains functional.
- Explicit direct-level, playback, and headless startup behavior remain unchanged.

Run bounded focused tests for startup/attract mode, selection, input mapping, pause/screenshot, and F3/F4 handling. Run an appropriate Release build and `git diff --check`. Do not run broad unbounded suites or repeat historical investigations.

## Documentation

Update README with:

- `1`: Start game.
- `F3`: Borderless fullscreen.
- `F4`: Release mouse.
- `F5`: Pause/resume.
- `F6`: Screenshot.

Remove obsolete F9/F10 current-control instructions where they describe previous assignments. Briefly describe normal startup title behavior. Do not update durable acceptance records before Neal accepts the candidate.

## AI records and Git protection

Save this prompt as:

`AI-Logs/Prompts/2026-12-27-keyboard-remapping-startup-title-implementation-prompt.md`

Save the paired report as:

`AI-Logs/Reports/2026-12-27-keyboard-remapping-startup-title-implementation-report.md`

Do not modify historical reports. Inspect starting Git state and preserve unrelated tracked/untracked files. Preserve the separate uncommitted correction in `tests/Tempest.Game.Tests/AttractModeTests.cs`; if modification is required, isolate it without overwriting unrelated work. Do not inspect unrelated visual assets. Do not stage, commit, or push.

## Manual acceptance

After automated validation, stop without launching the interactive game and provide the exact normal launch command. Neal will verify title startup and transition, `1` start behavior, starting-level selection, F5/F6, accepted F3/F4, and unchanged gameplay. Manual acceptance remains pending.

Report implementation status, changed files, mapping changes, selected startup approach and rationale, automated validation, Release build, limitations, exact manual command, and acceptance status.

TEMPEST-END-KEYBOARD-REMAPPING-STARTUP-TITLE-IMPLEMENTATION

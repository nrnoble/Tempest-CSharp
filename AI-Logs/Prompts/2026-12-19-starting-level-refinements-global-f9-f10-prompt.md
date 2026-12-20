# Tempest C#: Starting-Level Selection Refinements and Global Pause/Screenshot Controls

## Task class

Focused implementation correction and automated validation. Do not perform Git
closeout, stage, commit, or push.

## Objective

Correct the accepted starting-level selection presentation, temporarily disable
its automatic countdown, and extend accepted F9 pause/resume and F10 screenshot
capture across every visible attract/application presentation.

## Accepted baseline and preservation

Preserve:

- The exact 28 ROM-derived starting levels and completion bonuses.
- Spinner navigation with clamped boundaries and horizontal scrolling.
- Fire confirmation and selected-level startup.
- One-time additive completion-bonus behavior.
- Existing gameplay, lives, enemy behavior, firing cadence, and level data.
- Explicit `--level N` compatibility, headless modes, recording, and playback.
- Attract order, leaderboard, title geometry/progression, final white-title hold,
  PRESS START overlay, and existing Start behavior.
- Existing F9 gameplay pause and F10 gameplay capture behavior.

Only inspect the explicitly authorized
`UserData/Screenshots/StartScreenClipped.png` visual reference. Do not inspect
other images, videos, recordings, or protected assets. Do not launch MAME or use
MAME MCP.

## Required corrections

1. Display exactly four complete fixed-size starting-level choices. Keep every
   visible level, tube, bonus, and highlight inside the portrait viewport.
   Preserve all 28 choices, clamped scrolling, and a final visible window of
   63, 65, 73, and 81.
2. Render every bonus as uninterrupted decimal digits without spaces or commas.
3. Disable the automatic selection countdown by default through a named
   configuration constant while retaining the existing ten-second implementation
   for future reactivation. Do not decrement, display, or confirm from elapsed
   time while disabled. Spinner and Fire remain active.
4. Use one application-level pause gate for F9 across black transitions,
   attract gameplay, attract leaderboard, animated title, final title hold,
   starting selection, player gameplay, Game Over, and post-game leaderboard.
   Freeze all simulation/presentation timers, continue rendering the exact
   paused state, ignore gameplay/menu input while paused, discard accumulated
   mouse input, and resume without catch-up.
5. Read F10 once at the application-control boundary and capture the current
   rendered frame in every presentation, including while paused, through the
   existing screenshot mechanism and naming/destination policy.

## Validation

Add or adjust focused tests for:

- Four visible choices and the correct first/final windows.
- All 28 choices, complete viewport bounds, unchanged choice scale, and
  scrolling/clamping.
- All bonus text values and forbidden separators.
- Disabled-default and retained enabled countdown behavior.
- Countdown freeze while paused.
- Pause coverage and rejected input in every application phase.
- Game Over presentation/animation freeze.
- Screenshot requests in every phase, paused capture, one request per keypress,
  and no advancement.
- Existing input, attract, title, playback, screenshot, leaderboard, score, and
  completion-bonus contracts.

Run focused relevant tests with explicit time bounds, a fresh non-incremental
Release build, and `git diff --check`. Do not run unrelated full suites or
launch the interactive game.

## Reporting and manual acceptance

Create a matching concise implementation report under `AI-Logs/Reports/`.
Preserve unrelated tracked, staged, and untracked work. Mark manual acceptance
PENDING. Give the launch command:

`dotnet run --project src\Tempest.Game`

Do not claim manual acceptance. Neal will verify the four columns, clipping,
bonus format, disabled countdown, Fire, global F9/F10, and preserved gameplay.

TEMPEST-END-STARTING-LEVEL-REFINEMENTS-GLOBAL-F9-F10

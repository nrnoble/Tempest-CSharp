# Tempest: Remove Enter-to-Exit Behavior

## Objective

Implement one narrowly scoped keyboard correction: remove the existing Enter-to-exit
behavior without modifying the accepted keyboard remapping or startup title animation.

## Required behavior

- Main Enter/Return must not terminate Tempest during normal gameplay, attract gameplay,
  startup title animation, paused gameplay, starting-level selection, or other normal
  interactive presentation states.
- Numeric keypad Enter must not terminate Tempest where the input system distinguishes it.
- Do not add or substitute another keyboard exit shortcut.
- Preserve normal operating-system window-close functionality.
- Preserve leaderboard initials entry: Enter confirms the selected character, keyboard
  letter entry, spinner and Fire selection, blank initials, ordering, dates, and score
  handling remain unchanged.
- Preserve Start on `1`, F3 borderless fullscreen, F4 mouse release, F5 pause/resume,
  F6 screenshot, starting-level selection, startup title animation, attract sequence,
  gameplay controls, and recording/playback controls.

## Implementation constraints

- Inspect and remove only the application-exit mapping and directly associated obsolete
  logic.
- Prefer the smallest maintainable correction; avoid broad input-system refactoring.
- Preserve specialized Enter behavior rather than disabling the key globally.
- Do not alter application lifecycle, shutdown cleanup, or operating-system close handling.
- Preserve the separate uncommitted correction in
  `tests/Tempest.Game.Tests/AttractModeTests.cs` untouched.
- Preserve unrelated tracked and untracked files.
- Do not stage, commit, or push.
- Do not launch interactive gameplay.

## Validation

Add or update focused tests for gameplay, attract mode, startup title, paused gameplay,
keypad Enter, leaderboard confirmation, starting-level selection, `1`, F3/F4/F5/F6, and
window close. Run only bounded relevant tests, an appropriate Release build, and
`git diff --check`. Do not run the full solution suite.

Review README for obsolete Enter-to-exit instructions. Defer durable behavior-spec and
development-note updates. Save the paired report at
`AI-Logs/Reports/2026-12-27-enter-exit-key-removal-report.md`.

After automated validation, provide the exact normal game launch command and keep manual
acceptance PENDING.

TEMPEST-END-ENTER-EXIT-KEY-REMOVAL

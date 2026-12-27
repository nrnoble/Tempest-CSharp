# Tempest: Final Closeout of Keyboard Remapping and Startup Title Animation

## Objective

Perform one consolidated closeout of the accepted keyboard remapping, startup
Tempest title animation, and Enter-to-exit removal. Neal completed manual
acceptance. No additional implementation, investigation, or manual gameplay
testing is authorized.

## Accepted behavior

- `1`: use the existing game-start and starting-level-selection sequence.
- F3: toggle accepted borderless fullscreen.
- F4: release mouse capture.
- F5: pause/resume.
- F6: capture a screenshot.
- Retire F9 pause and F10 screenshot behavior.
- Main Enter/Return and keypad Enter do not request application exit.
- Preserve Enter confirmation during leaderboard initials entry, Raylib
  Escape/window close, and normal operating-system close behavior.
- Do not add another keyboard exit shortcut.
- Normal interactive startup reuses the existing title animation and renderer,
  holds the completed title for the existing interval, transitions into
  attract gameplay, and lets `1` enter the existing start sequence during the
  title.
- Preserve explicit direct-level, playback, headless, diagnostic, and offline
  MP4 startup, gameplay simulation, RNG, and adaptive Test Player behavior.

## Historical records and documentation

Review and preserve, without modifying:

- `2026-12-27-keyboard-remapping-startup-title-implementation-prompt.md`
- `2026-12-27-keyboard-remapping-startup-title-implementation-report.md`
- `2026-12-27-enter-exit-key-removal-prompt.md`
- `2026-12-27-enter-exit-key-removal-report.md`

Treat their validation as historical evidence, not closeout reruns. Update
`TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md`, and update README
only where needed. Classify the behavior as accepted, project-selected rather
than Atari arcade-verified.

## Worktree and validation protection

Inspect branch, upstream, HEAD, tracked changes, index, and relevant untracked
files before staging. Starting HEAD from the prior milestone was
`e4e1b1454cbd10377902e243abb284c44de6cf4c`; use the actual state. Preserve the
separate uncommitted correction in
`tests/Tempest.Game.Tests/AttractModeTests.cs` exactly; do not modify, stage,
restore, or delete it. Preserve all unrelated tracked and untracked contents.

Review the implementation, run only an appropriate bounded focused regression
selection if needed, complete a Release build if necessary, run
`git diff --check`, selectively stage the exact publication set, review the full
staged diff, and run `git diff --cached --check`. Do not run the full solution
test suite and do not launch interactive gameplay or repeat manual acceptance.

## Authorized publication

Stage only accepted keyboard/startup/Enter implementation and focused tests,
necessary documentation, and these three prompt/report pairs:

1. Keyboard remapping and startup title implementation.
2. Enter-to-exit removal.
3. This consolidated closeout.

Stage AI-Logs files explicitly, with `-f` where required, and do not broadly
force-add directories. Do not use `git add .`, `git add -A`, `git clean`, hard
reset, or broad restoration commands.

After validation and staged review, create one consolidated commit with subject
`Close out accepted keyboard and startup refinements` and push it to
`origin master`. Verify the full commit hash and subject, push result, local
HEAD equality with `origin/master`, 0 ahead/0 behind, clean index, and preserved
unrelated tracked/untracked work.

## Required closeout record

Save this prompt at
`AI-Logs/Prompts/2026-12-27-keyboard-startup-final-closeout-prompt.md` and the
paired report at
`AI-Logs/Reports/2026-12-27-keyboard-startup-final-closeout-report.md`.
The report must state manual acceptance, documentation, validation actually
performed, exact committed file set, commit and push evidence, synchronization,
preserved unrelated work, and any blockers.

TEMPEST-END-KEYBOARD-STARTUP-FINAL-CLOSEOUT

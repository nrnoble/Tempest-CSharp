# Tempest C#: Add Keyboard Support to Leaderboard Initials Entry

## Mandatory task-integrity check

Read the entire user-provided task before taking any action. Verify exactly one
complete standalone `TEMPEST-END-...` completion token near the end before
accessing the repository. The token must contain only uppercase ASCII letters,
digits, and hyphens after the prefix.

## Objective

Add keyboard letter selection and Enter confirmation to the existing Tempest
leaderboard initials-entry system. This is an additive input feature.

Preserve the current spinner and Fire controls exactly as they work today.
The player must be able to use:

- Keyboard letters A-Z to select an initial.
- Enter to confirm the currently selected initial.
- Spinner to cycle through available initials.
- Fire to confirm the currently selected initial.

Do not redesign the leaderboard. Do not modify scoring, qualification,
persistence, or presentation. Do not commit or push. Neal will manually test
the implementation before closeout.

## Required keyboard behavior

During initials entry, pressing A-Z:

1. Selects that letter in the current position.
2. Updates the existing displayed/highlighted selection.
3. Does not confirm the letter.
4. Does not advance to the next position.

Selection is case-insensitive. Use the existing initials-selection state and
do not introduce a keyboard-only buffer.

Enter confirms the current letter, advances to the next position, uses the
existing confirmation behavior, and submits after the third initial. It must
work regardless of whether the letter came from keyboard or spinner. For
example, N/Enter, R/Enter, N/Enter produces `NRN`.

## Spinner, Fire, and mixed input

Preserve spinner cycling, wraparound, highlighting, Fire confirmation,
position advancement, third-initial completion, and leaderboard submission.
Keyboard and spinner selection must share the same current-letter state.

Support:

- Keyboard selection followed by Fire.
- Spinner selection followed by Enter.
- Keyboard selection followed by spinner adjustment.
- Spinner selection followed by keyboard replacement.
- Mixed methods across all three initials.

Switching input methods must not reset the selected letter or require an input
mode.

## Enter scope and precedence

Enter confirms initials only while leaderboard initials entry is actively
accepting input. Outside initials entry, preserve normal Enter behavior.
In particular, Enter remains the normal game-exit command in applicable
states. Do not globally remap or modify normal gameplay exit handling.

While initials entry is active, initials confirmation takes precedence and
must not exit. After submission or whenever initials entry is inactive, no
stale state may intercept Enter.

## Inspection and integration

Inspect only the relevant leaderboard qualification, initials state, spinner
selection, Fire confirmation, keyboard routing, Enter-to-exit handling, and
focused tests. Identify the smallest integration point. Prefer extending the
existing input-handling path to creating a new subsystem. Do not conduct a
broad input architecture investigation or modify unrelated controls.

Use the project's existing keyboard-input abstraction. Recognize A-Z without a
new library. Nonalphabetic keys must not select initials. Holding a letter
must not advance positions. Holding Enter must not confirm multiple positions;
release and a subsequent press permit another confirmation. Preserve existing
edge-detection conventions.

## Lifecycle preservation

Keep the existing three-initial workflow:

1. Keyboard or spinner selects; Enter or Fire confirms position one.
2. Keyboard or spinner selects; Enter or Fire confirms position two.
3. Keyboard or spinner selects; Enter or Fire confirms and submits position
   three.

Do not change the initial count, accepted character set, score qualification,
ranking, or persistence. Do not add backspace editing.

Do not alter spinner gameplay movement, gameplay Fire, Super Zapper, coin/start,
attract-mode interruptions, recording playback, Adaptive Test Player input,
pause, screenshot capture, or other menus/screens.

## Focused automated tests

Add focused coverage for:

- A, N, Z and uppercase/lowercase selection.
- Selection without position advancement.
- Nonalphabetic input rejection.
- Enter after keyboard and spinner selection.
- Exactly one-position Enter advancement.
- Held Enter suppression.
- Three-initial submission.
- Keyboard selection followed by Fire.
- Spinner selection followed by Enter.
- Keyboard/spinner replacement and adjustment.
- Mixed methods across all initials.
- Enter non-exit while active and preserved exit behavior afterward.
- No stale initials state intercepting Enter.

Run relevant existing tests for leaderboard qualification, submission,
spinner input, Fire confirmation, keyboard input, game exit, and attract-mode
routing. Do not run broad solution suites.

## Build and repository safety

Perform a fresh Release build, run relevant focused tests, and run
`git diff --check`. Changes must be limited to initials input, necessary
state-specific keyboard routing, focused regression tests, and related
maintainability comments. Do not launch interactive gameplay.

Use the current active source. Expected baseline:
`0ad8ada063e47533cb658715fcd9c57a1d557a5c`.

Verify actual Git state. Do not reset, clean, stash, delete unrelated files,
create another worktree, stage, commit, or push. Preserve unrelated
historical/untracked files. Do not inspect `TEMP/myNotes.md` or unrelated
scratchpads. No image/frame analysis is authorized.

Give all potentially long commands explicit bounds and do not repeat failed
build/test loops. If validation is blocked, preserve the worktree and report
the exact operation and completed versus unverified work.

## Manual acceptance

Neal will manually test:

1. N selection and Enter confirmation.
2. R selection and Enter confirmation.
3. N selection and Enter submission as `NRN`.
4. Existing spinner and Fire operation.
5. Mixed keyboard/spinner/Fire input.
6. Enter precedence during initials entry.
7. Enter exit behavior elsewhere.
8. Unchanged leaderboard presentation and persistence.

Do not launch the interactive game. Provide the normal verified launch command.
Manual acceptance remains pending until Neal reports the result.

## Reporting and completion

Create a matching concise implementation report under `AI-Logs/Reports`.
Do not rewrite historical reports. Report changed files, implementation,
Enter routing, spinner/Fire preservation, mixed input, focused tests, Release
build, limitations, manual command, acceptance status, and repository
disposition.

The candidate is ready for manual acceptance only when all requested
mechanical behavior is implemented, focused tests pass, the Release build
succeeds, `git diff --check` passes, no unrelated source changes occur, no
commit/push occurs, and manual launch instructions are provided.

TEMPEST-END-LEADERBOARD-KEYBOARD-INITIALS-ENTRY

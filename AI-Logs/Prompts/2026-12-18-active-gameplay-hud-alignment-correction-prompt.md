# Tempest C#: Active Gameplay HUD Alignment Correction

Task type: Focused visual correction and automated validation

Scope: Active gameplay HUD only

## Objective

Match Neal's manually corrected HUD screenshot while preserving accepted
leaderboard and gameplay behavior.

## Completion-token preflight

The substantive task includes exactly one standalone token at the end of this
prompt. The token uses the required `TEMPEST-END-` prefix and contains only
uppercase ASCII letters, digits, and hyphens.

## Accepted baseline and protected behavior

The arcade leaderboard has passed Neal's manual acceptance, including
post-game display, top-eight qualification, initials entry, eight-score
persistence, accepted presentation, and intentional white highlighting of the
qualifying score. Do not modify leaderboard screen rendering or behavior.

Preserve gameplay, scoring, bonus lives, enemy behavior, player movement, tube
geometry, camera projection, screen dimensions, Test Player behavior, recorded
input playback, and the accepted 20 Hz enemy-firing cadence.

## Authorized visual evidence

Inspect and compare only:

- `UserData\Screenshots\HUD-Correction.png` as the authoritative target.
- `UserData\Screenshots\HUD-Uncorrected.png` as the current reference.

Do not modify these files or inspect any unrelated visual assets.

## Required active-HUD corrections

1. Add visible vector-font spacing between the high-score digits and initials.
   Do not insert spacing characters into leaderboard initials or stored data.
2. Align the rightmost high-score digit horizontally with the displayed current
   level number. Changing high-score length must not move the level counter.
   Keep initials to the right with the visible gap.
3. Move the active score left to match the target while preserving its value,
   calculation, formatting, color, scale, and glyph style.
4. Remove leading zeros from active gameplay levels: 1-9 display as one digit;
   10-99 display as two digits. Preserve the level value and progression logic.
5. Preserve vertical placement, scale, color, and the accepted gameplay
   presentation. Do not move the tube or redesign the HUD.

Use the existing Atari-style vector HUD and dynamic high-score sourcing. Use a
small set of maintainable alignment anchors and avoid trial-and-error
coordinates or a new layout system.

## Automated validation

Update focused HUD rendering tests to verify:

1. A visible high-score/initials gap.
2. Rightmost high-score digit alignment with the level.
3. Stable alignment for different high-score lengths.
4. Correct active-score placement.
5. Level formatting from 1 through 99 without leading zeros for 1-9.
6. Dynamic high-score and initials values.
7. Unchanged leaderboard rendering.
8. HUD stability outside the corrected elements.

Use existing rendering test infrastructure; do not add screenshot comparison.
Run relevant focused tests, an appropriate Release build, and `git diff --check`
with bounded execution. Do not run extended campaigns, unrelated full suites, or
launch the interactive game.

## Reporting and Git protection

Create this prompt file and a corresponding concise date-prefixed report in
`AI-Logs/Reports/`. Report changed files, alignment and formatting changes,
focused test and build results, limitations, and the exact manual launch
command. Mark manual acceptance as PENDING. Preserve unrelated worktree/index
changes. Do not stage, commit, or push.

TEMPEST-END-ACTIVE-GAMEPLAY-HUD-ALIGNMENT-CORRECTION

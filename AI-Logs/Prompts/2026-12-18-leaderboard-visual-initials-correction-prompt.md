# Tempest C#: Leaderboard Visual Fidelity and Factory Initials Correction

## Task class and scope

Focused implementation correction and automated validation. Refine the
accepted arcade leaderboard presentation to match the explicitly authorized
MAME reference while correcting reversed factory initials. Do not redesign or
reimplement the accepted leaderboard.

Accepted production checkpoint: Levels 1-99; Level 99 terminal; Level 100+
unsupported. No level, enemy, firing, gameplay, HUD, bonus-life, Game Over,
restart, Test Player, or recording behavior may change.

## Authorized visual evidence

Inspect and modify neither reference image. Compare only:

- `TEMP\Screenshots\MAME-Leaderboard-2.png`
- `UserData\Screenshots\Leaderboard-CS.png`

Account for the different output resolutions by matching relative portrait
layout, not raw pixels. Do not inspect any other visual assets.

## Required presentation correction

- Keep the independent vector leaderboard renderer and existing vector font.
- Reduce and reposition the red `HIGH SCORES` heading.
- Compact the eight blue rows, including rank, initials, and score spacing.
- Render `1.` through `8.` with aligned columns.
- Remove `1 PLAYER`, `PRESS R TO RESTART`, and `CREDITS 1` from the
  leaderboard screen.
- Add the red `PRESS START` text without changing the accepted R/P restart
  mapping.
- Use live top-score/initials and completed-score state in the green upper
  status area. Do not create a credit or coin subsystem.
- Add cyan `BONUS EVERY 20000` near the bottom as display text only.
- Preserve qualification highlighting, three-character initials entry,
  cursor, timeout, persistence, and all game-state behavior.

## Factory initials correction

Correct the ROM-reversed factory initialization so display order is:

- EJD, DES, RRR, MPH, DFT, SDL, MJP, BEH

Do not reverse during rendering, JSON serialization/deserialization, or
player initials entry. Preserve legitimate player records. Do not infer that a
saved entry is a factory default from score alone. Because valid existing
records do not carry factory provenance, do not perform an automatic migration
when identity is ambiguous.

## Validation

Add focused coverage for:

- all eight corrected factory initials and explicit EJD/DES cases;
- player-entered initials and ordinary JSON round trips;
- unchanged existing saved data, including legacy reversed-looking initials;
- qualification, ranking, entry timeout, persistence, and restart behavior;
- eight rendered ranks with periods;
- required and removed top/bottom text;
- compact layout and independent rendering.

Run the relevant bounded focused tests, a fresh Release build, and
`git diff --check`. Do not run extended gameplay campaigns or unrelated full
suites unless a specific regression requires them.

## Manual boundary and Git safety

Do not launch the interactive game. Stop after automated validation and report
the exact launch command. Manual visual and gameplay acceptance remains
pending. Preserve all pre-existing tracked and untracked work. Do not stage,
commit, or push.

Create the paired implementation report with changed paths, design, persisted
data treatment, validation, limitations, manual command, and acceptance
status. Preserve historical reports.

TEMPEST-END-LEADERBOARD-VISUAL-AND-INITIALS-CORRECTION

# Tempest C#: Implement Configurable Score-Based Bonus Lives

## Task class and scope

Focused candidate gameplay implementation and automated validation. Do not perform
Git closeout: no staging, commit, or push. Preserve all pre-existing worktree and
index changes.

Current production scope is Levels 1-99; Levels 1-99 remain accepted compatibility
behavior, and Level 100+ remains unsupported. This milestone must not change enemy
behavior, firing cadence, level configurations, scoring limits, leaderboard
persistence, attract recordings, title animation, F9/F10 behavior, or unrelated
presentation/gameplay systems.

## Objective

Award additional Blaster lives immediately whenever accumulated score reaches a
configured threshold and display the active bonus-life configuration on the
leaderboard.

Add `--BonusLives` with exactly these values:

- `0`: score-based bonus lives disabled
- `5000`
- `10000`
- `15000`
- `20000`

Omission defaults to `20000`. Reject missing, duplicate, inline, negative,
fractional, non-numeric, or unsupported values using existing error-reporting
conventions.

## Gameplay requirements

- Award lives as part of synchronous score processing, including multiple
  thresholds crossed by one score addition.
- Reflect awards in the normal player-life count before later death processing.
- Use the existing score and life infrastructure; do not add a separate counter
  or delayed-life queue.
- Prevent duplicate awards across deaths, reconstruction, level transitions,
  pause/resume, rendering, and repeated score processing.
- Reset threshold tracking for each new game.
- Diagnostic `--StartingScore` establishes the initial baseline and must not
  retroactively award historical thresholds. Later additions award newly
  crossed thresholds.
- Starting-level completion bonuses use the same score-addition path and can
  award multiple lives after successful completion only.
- Preserve initial lives, ordinary death/re-entry, Game Over, scoring, maximum
  score behavior, and simulation timing.
- Preserve any earned lives in logical state even if existing HUD presentation
  caps the number of displayed reserve-life symbols.

## Leaderboard requirements

Display one centered cyan message at the existing size and vertical position:

- `BONUS EVERY 20000` by default
- `BONUS EVERY 5000`
- `BONUS EVERY 10000`
- `BONUS EVERY 15000`
- `BONUS EVERY 20000`
- `NO BONUS LIVES` for zero

The message must come from the same effective configuration as gameplay across
attract-mode leaderboard, post-game display, and initials-entry surfaces where
displayed. Preserve row layout, ranking, alignment, persistence, qualification,
and all accepted colors. Every supported interval remains leaderboard-eligible.

## Recording and attract requirements

Preserve accepted recorded attract demonstrations and their deterministic
playback. Legacy recordings without bonus-life metadata must retain pre-feature
behavior. New recordings store and restore the effective interval. Do not modify
or regenerate accepted recording assets.

## Validation requirements

Add focused automated coverage for:

- default, all supported values, disabled mode, and invalid CLI values
- exact, exceeded, and multiple threshold crossings
- duplicate prevention after simulation, rendering, pause/resume, death,
  level transition, and new-game reset
- immediate availability in the one-life-remaining death sequence
- starting-level completion bonus interaction
- `StartingScore` baseline behavior
- leaderboard text, centering, unchanged layout, and qualification
- recording persistence and legacy playback compatibility
- direct startup and existing CLI/attract compatibility

Run affected Release tests, a fresh non-incremental Release build, and
`git diff --check`. Do not launch the interactive game.

## Reporting and handoff

Save the paired implementation report at
`AI-Logs/Reports/2026-12-20-configurable-score-based-bonus-lives-report.md`.
Record changed paths, design, focused tests, Release build, remaining limitations,
manual-acceptance status, final Git state, and manual launch commands:

```text
dotnet run --project src\Tempest.Game -- --BonusLives 5000
dotnet run --project src\Tempest.Game -- --BonusLives 0
dotnet run --project src\Tempest.Game -- --level 9 --StartingScore 19000 --BonusLives 20000
```

Manual acceptance remains PENDING until Neal confirms it. Stop after
implementation, focused validation, and paired reporting.

TEMPEST-END-CONFIGURABLE-SCORE-BASED-BONUS-LIVES

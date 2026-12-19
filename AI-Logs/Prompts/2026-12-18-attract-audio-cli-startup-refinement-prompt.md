# Tempest C#: Attract-Mode Audio Suppression and Command-Line Startup Refinements

## Task type

Focused candidate implementation and automated validation.

## Milestone

Full attract-mode refinement.

## Objective

Suppress every attract-mode presentation's audio output and allow ordinary
gameplay command-line configuration options to enter attract mode while
remaining available to the fresh player-controlled game started by Start.

## Completion-token preflight

This is a substantial Tempest task. Exactly one standalone completion token is
provided at the end of this prompt. The accepted production range is Levels
1-99, with Level 99 terminal and Level 100+ unsupported.

## Accepted baseline

The existing four-recording attract sequence has been manually accepted:

1. Level 7 recording.
2. Level 1 recording.
3. Level 2 recording.
4. Level 5 recording.
5. Repeat.

Preserve 15-tick black transitions, natural recording endpoints, the 700-tick
leaderboard, the 500-tick title display, assets, Start-key mapping, Escape/quit
behavior, leaderboard behavior, Game Over flow, and post-game return to attract.

## Required refinement A: Attract audio suppression

- Use the existing audio architecture through a centralized output/session mute.
- Recorded gameplay, black transitions, leaderboard, and title phases must be
  silent.
- Do not alter sound-generation routines, recorded input, simulation, volume,
  pitch, Pulsar timing, SoundTouch processing, or normal asset loading.
- Starting a real player game must consume Start, discard the demonstration,
  clear stale player input and pending attract audio, unmute, construct a fresh
  `TempestGame`, and preserve normal gameplay audio.
- Returning to attract mode after the completed real game must mute and clear
  output again.

## Required refinement B: Gameplay command-line configuration

- Ordinary gameplay configuration options must no longer bypass attract mode.
- Parse all options through the existing parser and preserve the resulting
  configuration.
- Keep demonstration recordings independent of player-game options.
- The representative acceptance case is `--level 10 --lives 5`: launch into
  attract mode, keep the accepted demonstration sequence, then Start a fresh
  Level 10 game with five lives and normal audio.
- No-argument startup remains attract followed by a fresh default Level 1 game.
- Do not add a second parser or hardcode only Level and Lives.
- Use one existing player-game construction path for normal direct and
  Start-triggered construction.

## Specialized modes

Headless execution, explicit file playback, explicit recording workflows,
input/gameplay diagnostics, isolated test scenarios, and specialized diagnostics
that require immediate execution must retain their established behavior and must
not be forced through attract mode.

## Implementation boundaries

Keep the change localized to startup policy, the command-line/parser mode
distinction, attract flow coordination, existing audio output/session
management, the Start-to-player factory, and focused tests.

Do not modify enemy behavior, firing cadence, gameplay timing, levels,
collisions, Test Player strategy, recordings, recording format, leaderboard
ranking/persistence, HUD, Game Over, or MAME MCP. Do not inspect visual assets.
Do not stage, commit, or push.

## Validation and reporting

Run focused attract tests, neighboring audio/startup/playback/leaderboard/input
regressions, an appropriate fresh Release build, and `git diff --check`. Do not
run the full suite solely to reconfirm the previously reported unrelated
failures.

Save this substantive prompt and a corresponding implementation report in the
dated `AI-Logs/Prompts/` and `AI-Logs/Reports/` locations. Record changed files,
audio and command-line design, validation, exact `--level 10 --lives 5` result,
Release build, diff integrity, and manual acceptance as PENDING. Provide the
exact launch command for manual acceptance and do not launch the interactive
game.

Preserve all pre-existing tracked, staged, and untracked work. Stop after
implementation, automated validation, and reporting.

TEMPEST-END-ATTRACT-AUDIO-AND-CLI-STARTUP-REFINEMENT

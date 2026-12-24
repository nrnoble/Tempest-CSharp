# Tempest C#: Test Player Default Lives and --lives Option

## Objective

Implement only the adaptive Test Player starting-life configuration milestone:

1. Change the visible and headless adaptive Test Player default from 20 to 3 lives.
2. Enable the existing `--lives N` option in both adaptive modes.
3. Preserve the selected count in v2 gameplay recording metadata and playback.
4. Keep ordinary human gameplay, bonus lives, damage, Game Over, invincibility, progression,
   adaptive strategy, RNG behavior, and recording inputs unchanged.

## Scope and compatibility

- Reuse the existing positive-integer `--lives` validation and supported range.
- Reject missing, duplicate, zero, negative, and non-integer Test Player values consistently.
- Do not silently replace explicit values.
- Preserve visible options including `--level`, `--speed`, `--test-player-seed`, and
  `--record-gameplay <filename>`.
- Preserve bounded headless execution and existing deterministic campaign scenarios.
- Make any established 20-life automated scenarios explicit instead of relying on the old default.
- Existing v2 recordings, including recordings with 20 starting lives, must remain playable.
- Do not add recording fields or alter controller input timing/decisions.

## Repository protection

Inspect and preserve the starting worktree, including unrelated tracked and untracked files.
Do not reset, clean, stash, create a worktree, stage, commit, or push.
Do not modify adaptive strategy, enemy behavior, collision, production level data, bonus-life
rules, RNG behavior, MAME integration, ROM/reference assets, or unrelated historical reports.
No image or interactive-game analysis is authorized.

## Validation

Run focused bounded tests for:

- Visible and headless default/explicit life counts.
- Invalid and missing `--lives` values.
- Ordinary human default, normal damage, Game Over, and bonus-life preservation.
- v2 recording metadata and playback for 3, 5, and 20 lives.
- Existing deterministic adaptive scenarios with intentional 20-life configuration.

Run a fresh non-incremental Release build and `git diff --check`.
Do not run another full 99-level campaign or unrelated full solution suites.
Do not launch the interactive game.

## Reporting and acceptance

Create a matching date-prefixed report under `AI-Logs/Reports/` describing changed files,
implementation behavior, recording compatibility, explicit 20-life scenarios, validation,
release build, limitations, and final Git state.

Mark:

**MANUAL ACCEPTANCE: PENDING for the starting-lives configuration change.**

All previously accepted adaptive gameplay strategies remain manually accepted.
Provide the verified visible launch commands for default, 5-life, 20-life, and 5-life recording
use. Stop after focused implementation, bounded validation, and reporting.

TEMPEST-END-TEST-PLAYER-STARTING-LIVES-CLI

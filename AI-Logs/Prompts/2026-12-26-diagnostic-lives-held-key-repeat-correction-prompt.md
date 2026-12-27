# Tempest: Correct Diagnostic Display and Add Held-Key Repetition

## Objective

Refine the current uncommitted gameplay observation-control milestone by:

1. Correcting incomplete `Speed:` vector-font rendering.
2. Adding a live `Lives:` diagnostic immediately above `Speed:`.
3. Adding controlled held-key repetition for Up/Down speed adjustment and paused Right Arrow stepping.

Preserve the manually accepted calculations, pause behavior, playback navigation, adaptive Test Player strategy, fixed-step simulation, and all production gameplay behavior.

## Diagnostic requirements

- Investigate the actual vector-font construction path.
- Render the complete `Speed` label, colon, percentage sign, and current integer percentage.
- Render `Lives: N` immediately above `Speed: N%` in the far-left diagnostic area.
- Read lives directly from the active `TempestGame`.
- Respect initial lives, death, bonus-life awards, playback reconstruction, pause, and stepping.
- Preserve colors, alignment, in-game HUD lives, and existing development diagnostics.
- Add tests against the actual vector-text path, not formatted strings alone.

## Held-key requirements

- Initial Up, Down, or paused Right press acts immediately.
- Repetition uses an initial delay and a bounded fixed interval.
- Up/Down adjust by exactly one integer percentage point and retain the 25%-400% limits.
- Paused Right advances exactly one ordinary update per action and keeps pause active.
- Visible adaptive Test Player steps execute its normal adaptive decision.
- Playback retains Space pause, Right forward, Shift+Right grouped forward, Left reverse, and Shift+Left reverse behavior.
- Stop immediately on release, focus loss, pause transition, mode transition, or disabling.
- Do not use one action per rendered frame or generate catch-up loops.
- Handle simultaneous speed keys deterministically.

## Scope and validation

- Do not modify production levels, enemy behavior, adaptive strategy, scoring, death handling, bonus lives, recording formats, reconstruction, or the independent headless runner.
- Use the active uncommitted implementation and preserve unrelated work.
- Add focused diagnostic, repeat, normal-step, adaptive-step, and playback regressions.
- Run bounded focused tests, an appropriate Release build, and `git diff --check`.
- Do not run the full solution test suite merely for this correction.
- Do not launch the interactive game.
- Do not stage, commit, push, or modify historical reports.

## Documentation and completion

- Update README with concise diagnostics and held-key instructions.
- Add maintainability comments only for non-obvious repeat timing or rendering logic.
- Save this prompt and a paired correction report under the date-prefixed AI-Logs paths.
- Defer durable behavior-specification and development-note acceptance updates.
- Stop after automated validation with a manual checklist for Neal.

## Manual acceptance required

1. Confirm `Lives: N` appears above `Speed: N%`.
2. Confirm both labels render completely.
3. Hold Up and Down and verify repeated 1% changes.
4. Pause normal gameplay and hold Right to advance repeatedly.
5. Repeat with the visible adaptive Test Player.
6. Confirm lives update after death or a bonus life.
7. Confirm recorded playback navigation remains correct.

TEMPEST-END-DIAGNOSTIC-LIVES-SPEED-AND-KEY-REPEAT-CORRECTION

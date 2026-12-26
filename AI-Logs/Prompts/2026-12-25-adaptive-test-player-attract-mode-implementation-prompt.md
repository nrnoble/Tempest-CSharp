# Tempest C#: Replace Attract-Mode Playback with Adaptive Test Player

## Objective

Replace only the recorded-gameplay input source used by attract mode with the
existing accepted adaptive Test Player. Preserve the attract sequence,
recording/playback features, gameplay mechanics, controller strategy, transition
rendering, audio behavior, interruption handling, and all unrelated behavior.

## Required behavior

- Select a fresh, independent Level 1-16 starting level uniformly for every
  demonstration. Repeats are allowed.
- Do not perturb production gameplay RNG merely to select the starting level.
- Use the normal production start path, normal enemy behavior, normal damage,
  ordinary deaths/reconstruction, default lives, Super Zapper behavior, scoring,
  and collision rules. Invincibility must remain disabled.
- Reuse `VisibleAdaptivePlayerController` and
  `AdaptiveOffensivePlayerPolicy`; do not create an attract-only AI or scripted
  input sequence.
- Keep a fresh game/controller lifecycle for every demonstration and allow a
  Game Over to remain terminal and visible.
- Continue through level completion, tube exit, starfield, and the complete
  next-level approach. Show the Blaster's arrival at the destination tube, stop
  before destination-level active gameplay advances, then enter the existing
  15-tick black transition and existing leaderboard.
- Preserve coin/start interruptions, pause, screenshot, audio-session behavior,
  starting-level selection, and normal player-game input routing in every
  attract state.
- Do not add a production gameplay timeout, stall recovery, reset, replacement
  seed, hidden invincibility, or watchdog.
- Keep ordinary recording/playback code, CLI options, formats, tests, and
  historical files supported. Remove only attract-specific playback loading and
  wiring.
- The level selector must be injectable in focused tests so all 16 levels and
  repeated selection can be exercised deterministically.

## Validation

- Verify every Level 1-16 adaptive demonstration reaches the destination arrival
  with bounded development tests; a development test bound must not become a
  runtime timeout.
- Verify fresh controller state, normal damage/invincibility state, no Game Over
  recovery, one visible destination-arrival frame, no destination gameplay step
  before handoff, and black/leaderboard sequencing.
- Verify ordinary recording/playback and the accepted exit/approach transition
  remain functional.
- Run focused tests only, a fresh non-incremental Release build, and
  `git diff --check`.
- Do not run the broad solution suite, the 50-death stress test, MAME work, or
  interactive gameplay.

## Repository constraints and closeout

- Expected baseline: `4c87651e7360ff4841dc453e25c8f130b0ebfdef` on `master`,
  synchronized with `origin/master`, with unrelated untracked material
  preserved.
- Do not reset, clean, stash, delete unrelated files, stage, commit, or push.
- Save a matching concise implementation report under `AI-Logs/Reports`.
- Manual visual acceptance is required after automated validation. Do not
  launch the game; provide the normal attract-mode launch command.
- Manual acceptance remains pending. Stop before Git closeout.

TEMPEST-END-ADAPTIVE-TEST-PLAYER-ATTRACT-MODE-IMPLEMENTATION

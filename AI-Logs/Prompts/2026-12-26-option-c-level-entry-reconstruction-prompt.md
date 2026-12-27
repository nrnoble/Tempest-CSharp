# Tempest: Implement Deterministic Level-Entry Reconstruction (Option C)

## Objective

Implement Option C: fast headless reconstruction followed by visible adaptive
Test Player continuation. Reproduce a later campaign level without visibly
replaying preceding levels.

Use the accepted same-instance investigation design: initialize the normal
adaptive Test Player from the original seed/start/lives, run the existing
fixed-step simulation without rendering, preserve the original `TempestGame`
and `AdaptiveOffensivePlayerPolicy`, stop immediately after the controller
observes natural entry into the requested displayed level, attach normal
presentation/audio without resetting gameplay, open paused at
`LevelState.Approach`, and continue ordinary adaptive decisions after unpause.

Do not instantiate a fresh game or policy at the target, reseed the RNG, reset
policy state, use direct-level reconstruction, or duplicate level initialization.

## Command-line requirements

Preferred launch:

```powershell
--visible-test-player --reproduce-level N --test-player-seed SEED
```

Support the original campaign starting `--level`, `--lives`, seed, applicable
existing gameplay configuration, and the Level 99 terminal boundary. The target
must be reachable by natural progression from the original start. Reject
invalid and incompatible combinations clearly. Do not substitute direct-level
startup when reconstruction fails.

## Exact boundary and presentation handoff

Stop on the exact first post-transition boundary after the production transition
creates the requested level. Preserve displayed level, `LevelState.Approach`,
level/tube/effective configuration, RNG state, score, lives, player state,
Super Zapper, global tick, controller/policy state, startup configuration,
terminal boundary, and pending transition objects.

The renderer must use the reconstructed game. Rendering/audio initialization
must not reset gameplay or replay historical audio. Existing visible controls
remain active, but the session begins paused.

## Progress, cancellation, and bounds

Print seed, current/requested level, global tick, and elapsed time. Support
graceful Ctrl+C cancellation. Use explicit wall-clock and simulation/tick
bounds, terminate meaningfully if the target is unreachable, and never run
indefinitely.

## Deterministic validation

Compare uninterrupted and reconstructed campaigns at early, middle, and
high-level targets. At the entry boundary compare level/state, global tick,
score/lives, player lane/position/depth, Super Zapper, effective RNG-dependent
configuration, pending approach, and persistent controller/policy state.
Continue a bounded portion and compare every adaptive input and relevant
simulation outcomes. Include a deterministic production-collision death where
practical. Exact reproduction is required; do not weaken discrepancies.

Preserve headless campaign execution, failure recording/playback,
`--playback-file`, visible adaptive play, manual play, all 99 production
levels, strategy, enemy behavior, timing, randomness, configurations, and
recording formats.

## Validation and acceptance

Run focused reconstruction and applicable regression tests, plus a fresh
Release build and `git diff --check`. Avoid broad or unbounded suites. Do not
launch the interactive game.

After validation, provide an exact manual launch command, reconstruction
entry information, manual acceptance checklist, elapsed/performance
observations, and unresolved limitations. Durable behavior-specification and
development-note closeout updates remain deferred until Neal accepts the
implementation.

## Records and Git

Update README with concise usage. Save this prompt and a paired implementation
report under `AI-Logs/Prompts/` and `AI-Logs/Reports/`. Do not modify
historical reports. Do not stage, commit, or push. Stop after automated
validation and manual handoff preparation.

TEMPEST-END-OPTION-C-LEVEL-ENTRY-RECONSTRUCTION

# Tempest: Gameplay Speed Display and Paused Single-Step Controls

## Objective

Implement precise interactive gameplay observation controls without changing
gameplay mechanics or fixed-step semantics:

1. Increase/decrease current gameplay speed with Up/Down Arrow in exact 1%
   increments.
2. Show `Speed: N%` in the existing far-left diagnostic information area.
3. Advance exactly one simulation tick with Right Arrow while normal gameplay or
   the visible adaptive Test Player is paused.

Use the current active source at accepted commit
`6d7bb64c77f9ecdeb2821188f84752bd6b1237eb` as the baseline. Preserve accepted
recorded-file playback controls, including Right forward stepping, Left reverse
stepping, and Shift+Left five-frame reverse navigation.

## Scope and constraints

- Apply speed adjustment consistently to normal live gameplay, visible adaptive
  Test Player, and recorded-file playback.
- Preserve `--speed` initialization and the accepted 0.25x through 4.0x limits.
- Use a stable percentage representation so repeated changes do not drift.
- Change only real-time presentation pacing; do not modify the fixed simulation
  timestep, game rules, RNG consumption, enemy behavior, adaptive policy,
  recording format, or production level configuration.
- Paused Right Arrow remains one normal simulation update, leaves pause latched,
  and renders the resulting state. For the Test Player, execute the normal
  policy decision and corresponding update.
- Suppress Right Arrow's ordinary movement meaning only while it is serving as
  the paused-step command. Unpaused controls remain unchanged.
- Investigate live reverse stepping only through existing safe infrastructure;
  do not add snapshots, continuous live recording, or reverse simulation.
- Do not stage, commit, push, launch the interactive game, inspect visual
  assets, or modify unrelated tracked/untracked files and historical reports.

## Validation and documentation

Add focused tests for speed initialization/display, exact adjustments, drift,
limits, mode consistency, fixed-step preservation, paused one-tick stepping,
ordinary/adaptive update paths, unchanged unpaused controls, and existing
playback navigation. Run bounded focused validation, a Release build, and
`git diff --check`; do not run the full solution suite.

Update README with concise controls. Create this prompt and a paired
implementation report under AI-Logs. Leave durable behavior-specification and
development-note updates pending Neal's manual acceptance.

Stop after automated validation and provide exact non-interactive launch
commands for half-speed normal play, normal-speed visible Test Player, and
recorded-file playback, plus a concise manual checklist.

TEMPEST-END-GAMEPLAY-SPEED-AND-PAUSED-SINGLE-STEP

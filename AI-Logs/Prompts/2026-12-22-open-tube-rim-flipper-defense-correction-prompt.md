# Tempest C#: Open-Tube Rim-Flipper Tactical Defense Correction

## Objective

Implement a narrowly scoped correction to the development-only adaptive Test
Player's rim-Flipper defense on open, non-enclosed tubes. Evaluate:

1. Holding and shooting an interceptable Flipper during its flip.
2. Shooting while moving.
3. Briefly waiting for a close reload when the lane remains safe.
4. Timed movement through a pivot lane when production collision timing permits.
5. A bounded, time-aware short defensive route.
6. Ordinary retreat.
7. Super Zapper as the remaining emergency fallback.

Shooting a rim Flipper during a flip is the primary defensive strategy.

## Accepted Baseline

Preserve the manually accepted Levels 1-48 Test Player behavior, including
predictive Flipper targeting, Tanker targeting, precise Fuseball targeting,
Fuseball rim barriers, global Spiker firing, ascending-only Spiker targeting,
Pulsar timing and avoidance, Tanker-released Pulsar anticipation, offensive
route planning, decisive movement, projectile-aware firing, and emergency
defense.

Read the 2026-12-22 open-tube rim-combat investigation report before
implementation. The investigation identified adjacent-only defense, safe-move
priority over hold/fire, no reload wait, and conservative reservation of both
Flipper pivot lanes, but it did not reproduce Neal's exact historical incident.

## Scope and Safety

- Apply the new policy only to production-defined open tubes
  (`Level.Continuous == false`).
- Preserve enclosed-tube decisions exactly.
- Do not modify production movement, collision, Flipper timing, enemy supply,
  tube geometry, firing order, cargo, Fuseball, Spiker, Pulsar, recording
  formats, MAME MCP, ROM/reference assets, or visible campaign scope.
- Do not wrap across open endpoints.
- Do not modify the shared production collision rules.
- Keep planning bounded to short routes and the existing prediction horizon.
- Preserve deterministic behavior and avoid blind firing.
- Use Super Zapper only after ordinary evaluated alternatives fail.
- Do not make proactive crowd-clearing changes or unrelated strategy changes.

## Baseline Scenarios

Establish bounded scenarios for an interceptable rim Flipper, firing during a
pivot, legal movement under a pivot, endpoint pressure from one or two Flippers,
and a genuine emergency. Record state, player lane, threat state, shot state,
legal movement, old decision, legal alternatives, and collision result.

## Implementation Requirements

- Hold and fire when a predicted shot can destroy the threat safely before
  collision.
- Preserve fire-then-move production ordering and shot creation from the
  pre-movement lane.
- Wait no longer than actual shot reload allows, only when the predicted future
  shot and current lane remain safe.
- Treat an active Flipper pivot as temporarily traversable at the modeled
  intermediate ticks, but retain completion-tick collision in the destination
  lane.
- Account for other rim Flippers, projectiles, Fuseball barriers, Pulsar
  hazards, and endpoints throughout each complete planned route.
- Persist a selected short route until complete, unless a material threat
  invalidates it.
- Prefer endpoint clearance when equally short ordinary escape routes exist,
  without asserting that endpoints are universally bad or good.
- Return to ordinary offense after the immediate threat.

## Automated Validation

Add focused contracts for hold/fire, movement/fire and pre-movement shot lane,
bounded reload wait, timed pivot passage, final-pivot danger, blocked routes,
short-route persistence, endpoint behavior, emergency Zapper, and enclosed-tube
preservation. Run the relevant accepted Levels 1-48 Test Player regressions,
production pivot collision contracts, bounded deterministic samples, and a
fresh non-incremental Release build. Run `git diff --check`.

Use explicit tick/process bounds. Do not launch the interactive game.

## Repository Safety

Inspect starting Git state. Preserve unrelated tracked and untracked work. Do
not stage, commit, push, stash, reset, clean, delete, or create another
worktree.

Create matching date-prefixed files under `AI-Logs/Prompts` and
`AI-Logs/Reports`. Do not rewrite historical reports.

## Manual Handoff

Provide verified PowerShell commands for representative open-tube Levels 40,
41, 43, and 47. Do not launch them. Mark manual acceptance pending.

TEMPEST-END-OPEN-TUBE-RIM-FLIPPER-DEFENSE

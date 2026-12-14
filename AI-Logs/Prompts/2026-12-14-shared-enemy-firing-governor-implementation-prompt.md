# Tempest production shared enemy-firing governor implementation

Implement a bounded production correction for the enemy-firing architecture using
the completed ROM investigations and current MAME/C# observations. The objective
is a reusable ROM-shaped firing governor for production Tankers and applicable
Spikers, preserving accepted non-firing behavior. Do not repeat the broad
investigation.

## Required evidence and starting state

Read the current repository instructions and the full reports:

- `AI-Logs/Reports/2026-12-14-enemy-firing-core-timing-investigation-report.md`
- `AI-Logs/Reports/2026-12-14-rom-enemy-species-enm-shoot-investigation-report.md`

Use the local Atari disassembly when verification is needed; do not use an
Internet ROM source. Inspect and preserve the initial Git state and all
pre-existing changes. Do not clean, reset, stash, overwrite, stage, commit, or
push unrelated work.

The established arcade firing architecture has live shooter eligibility,
minimum depth `$30`, per-enemy `shot_delay`, shared `shot_holdoff`, active-shot
pressure thresholds `[00,E0,F0,FA,FF]`, shared shot capacity/projectile slots,
and reload only after successful creation. Random rejection and no available
slot do not reload. Flippers, Tankers, and Spikers use the common ROM governor;
species retain their movement and lifecycle behavior. Exact ROM-pass to C# wall
time is unresolved.

## Implementation boundaries

- Route production Tanker firing through the common governor. Remove dependence
  on random one-or-two-shot ammunition, the independent 16-update cycle, and
  the independent approximately 24% roll. Do not add a lifetime shot limit.
- Route eligible production Spikers through the same governor. Remove the
  generic growth/retreat-only firing opportunity and do not impose a universal
  ascending-only rule.
- Preserve Tanker cargo, movement, admission/hatching, destruction/release,
  level configuration, and all unrelated gameplay.
- Preserve Spiker growth, movement, retreat/re-entry, lane selection, and
  level-specific lifecycle.
- Do not change Flipper firing, movement, flipping, rim pursuit, speed, or
  tube-specific behavior; reuse shared threshold policy without unnecessary
  risk to its existing call surface.
- Preserve the opt-in Level 14 ROM-firing diagnostic already present in the
  worktree as development-only; integrate around it without overwriting it.
- Do not alter the 60-Hz simulation, projectile speed, or tune holdoffs. Keep
  existing ROM-shaped level holdoffs and report timing calibration as pending.
- Do not launch the interactive game or claim arcade-frequency fidelity.

## Tests and handoff

Add deterministic shared-governor tests for depth, zero-shot and pressured
threshold boundaries, capacity, delay reload, random rejection, and readiness
after failure. Add production Tanker and Spiker regressions for shared capacity
and pressure, repeated opportunities after recharge, and removal of the prior
production-only restrictions. Preserve existing Flipper, cargo, and lifecycle
tests. Run focused tests, existing Tanker/Spiker/Flipper tests, bounded
headless production validation, the full suite, a Release build, and
`git diff --check`, with bounded/hang-protected commands.

Document only implementation facts that are justified before manual acceptance.
The paired implementation report must distinguish ROM-BACKED architecture,
PROJECT TRANSLATION, unresolved timing, validation results, remaining
uncertainties, exact manual launch commands, and manual acceptance **PENDING**.
Stop after implementation, validation, report preparation, and manual handoff;
do not commit or push.

Completion token:

TEMPEST-END-SHARED-ENEMY-FIRING-GOVERNOR-IMPLEMENTATION-COMPLETE

# Tempest C# - Shared ExitZoom Perspective Correction Candidate

## Objective

Implement one bounded shared ExitZoom perspective correction candidate from
`AI-Logs/Reports/2026-12-26-all-16-tube-exit-perspective-investigation-report.md`.
Improve the relationship among Blaster presentation depth and the C# camera by
using one deterministic normalized accelerating-progress source informed by the
ROM's coordinated `zoomspd` behavior.

## Required behavior

- Preserve the existing 124-update exit simulation duration, `Player.Depth`
  collision movement, completion, recorded-input behavior, player movement,
  firing, scoring, and LevelApproach.
- Keep presentation interpolation separate from gameplay and collision state.
- Apply one shared model with no per-level camera, shape, focal, or viewport
  patch.
- Preserve ordinary Playing perspective, tube geometry, calibration, palette,
  portrait presentation, open/closed handling, and existing focal compensation.
- Preserve accepted focal-anchor behavior on Levels 5, 8, and 9 while
  identifying any material trajectory change for manual review.
- Retain accepted final exit coordinates and avoid onset, camera-phase, and
  LevelApproach handoff discontinuities.
- Do not clamp the viewport, pin the Blaster, or claim that staying visible is
  intrinsically correct.

## ROM and implementation boundary

The ROM adds one `zoomspd` value to player along-coordinate state and global
projection depth, with acceleration determined by level. Implement a modern C#
translation: normalize the current fixed-step travel, apply a documented
constant-acceleration curve, and derive both rendered Blaster depth and camera
K/ZOffset from that one progress. Do not implement a ROM projection emulator or
replace the established rendering architecture.

## Validation

- Add focused deterministic coverage for progress endpoints, monotonicity,
  finiteness, phase continuity, shared Blaster/camera source use, unchanged exit
  duration/completion, and LevelApproach handoff.
- Cover all canonical Levels 1-16, including geometry ownership and Level 16.
- Compare Levels 12-14 candidate and legacy trajectories at onset, end-Z,
  intermediate, late, and handoff milestones.
- Compare accepted Levels 5, 8, and 9 against the deterministic legacy
  trajectory and identify material numerical changes.
- Run bounded focused Release tests and a fresh non-incremental Release build.
- Do not run broad headless campaigns, inspect images/recordings, generate
  frames, or launch the interactive game.

## Documentation and Git

Create paired records under `AI-Logs/Prompts/` and `AI-Logs/Reports/`.
Do not update durable accepted-behavior documents before Neal manually accepts
the candidate. Do not stage, commit, or push.

## Manual handoff

After automated validation, stop and provide Atari-presentation launch commands
for Levels 12, 13, and 14 plus regression-control guidance for Levels 5, 8, and
9. Manual fidelity acceptance remains pending.

TEMPEST-END-SHARED-EXITZOOM-PERSPECTIVE-CANDIDATE

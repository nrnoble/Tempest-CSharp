# TEMPEST C# — Open-Tube Flipper Interior-Rotation Regression

**Phase:** Focused correction and automated validation. Manual acceptance pending.

## Repository and authority

- Work only in `C:\Users\nrnob\source\repos\Tempest`.
- Verify branch, HEAD, index, tracked worktree, and relevant untracked state.
- Read and follow the current C# repository instructions.
- Do not modify or depend on the C++ repository.
- Preserve unrelated tracked and untracked changes.
- Do not stage, commit, or push.

## Confirmed defect

Neal manually confirmed incorrect Flipper rotation in accepted C# builds for Levels 9
and 10, both below the rim and along the rim. Flippers sometimes take an exterior
arc instead of the tube-interior path.

Representative C++ M28C findings to verify independently against C# geometry:

- Level 9, lane 5 → 4: current approximately 270°, candidate interior approximately 90°.
- Level 10, lane 5 → 4: current approximately 200.740756°, candidate interior
  approximately 159.259244°.

The current endpoint calculation may snap to the destination at transition completion
and conceal the incorrect intermediate trajectory.

## Required investigation

Before production edits:

1. Inspect `CalculateDirectedLaneTransition`.
2. Inspect `CalculateFlipperPivotEndpoints`.
3. Trace actual Levels 9 and 10 geometry.
4. Establish hinge/free endpoint selection.
5. Verify signed direction and sweep magnitude.
6. Determine the tube-interior path from actual geometry.
7. Verify endpoint continuity and the complete rendered Flipper.
8. Investigate implicit interior winding for open tubes.

Do not substitute generic shortest-angle rotation. A shorter arc is wrong if it
leaves the intended tube interior. The M28C report
`2026-12-30-M28C-Flipper-Interior-Rotation-Review.md` may be consulted if locally
available, but is not required and the C++ repository is not authorized.

## Implementation scope

Correct the demonstrated shared open-tube transition defect for:

- Levels 9 and 10.
- Both movement directions.
- Below-rim and rim transitions.

Preserve movement programs, rim speed, lane selection/pursuit, height progression,
tube geometry, and presentation. Avoid compensating offsets or camera changes.
Prefer the smallest maintainable shared correction.

## Required automated validation

Add independent expected-geometry regressions for:

- Level 9 lane 5 → 4 and 4 → 5.
- Level 10 lane 5 → 4 and 4 → 5.
- 25%, 50%, 75%, and immediately-before-completion positions.
- No terminal positional snap.
- Complete rendered Flipper geometry.
- Below-rim and rim transitions.
- Interior-constrained movement.
- Endpoint continuity for all legal directed Level 9 and 10 transitions.
- Bounded checks on open Levels 8, 11, 14, and 15.
- Closed-tube protection, especially Levels 12 and 16.

Run focused tests and relevant shared regressions, then one bounded full Debug suite
if normal project workflow requires it. Do not repeatedly rerun full suites without
a concrete reason.

## Exclusions and acceptance boundary

Do not investigate Spiker projectiles, Fuseball rim-sticking, Tanker cargo, enemy
firing, scoring, Super Zapper, audio, tube geometry/camera calibration, unrelated
Flipper behavior, or Atari ROM behavior. No screenshots, image/frame analysis,
interactive gameplay, or C++ translation.

Stop after implementation and automated validation. Provide exact launch commands
for Level 9 below-rim and rim, Level 10 below-rim and rim, and representative
regressions. Manual acceptance remains pending until Neal confirms it.

## Documentation and Git

Save this substantive prompt and a paired report under `AI-Logs/Prompts/` and
`AI-Logs/Reports/`. Record root cause, formulas, changed paths, independent
numerical expectations, validation, failures/limitations, manual status, and final
Git state. Do not rewrite history, stage, commit, or push.

Report PASS only when the demonstrated correction and required automated validation
pass; otherwise report PARTIAL or BLOCKED precisely.

TEMPEST-END-CSHARP-FLIPPER-INTERIOR-ROTATION

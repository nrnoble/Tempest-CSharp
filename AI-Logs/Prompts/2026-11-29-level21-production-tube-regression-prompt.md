# Level 21 Production Tube Regression — Correction Prompt

Date: 2026-11-29

## Task

Determine why production `--start-level 21` visibly renders a different tube
from accepted production Level 5 despite the current Level 5 ↔ Level 21
effective-output test passing. Correct the smallest production seam and replace
the weak oracle with a regression over the actual production presentation
output.

## Authority and scope

- Read `AI-Logs/Reports/2026-11-29-bounded-level21-implementation-report.md`.
- Accepted Level 5 / canonical Shape 5 is the control; do not alter or redesign
  Level 5 and do not tune Level 21 independently.
- Levels 1–20 are frozen; Level 21 is the presentation-correction scope;
  Level 22+ is unsupported.
- Do not investigate gameplay or enemy behavior, or change gameplay,
  composition, speeds, firing, cargo, Spikers, Pulsars, or progression except
  where required to reproduce the actual Level 21 presentation path.
- Compare production configurations, shape row and logical coordinates, model
  frame, runtime adapter dispatch, projection/camera, calibration, placements,
  perspective, final tube points, and relevant depth registration. Identify
  the first actual production divergence.
- Keep cycle-specific palette/HUD/wave state distinct from the repeated-shape
  presentation invariant. Do not add a Level 21-specific compensation.
- Keep existing local work and protected recordings/assets intact. Do not
  launch the interactive game; do not stage, commit, or push.

## Required validation order

1. Demonstrate the old test gap or production divergence deterministically.
2. Implement the narrow correction.
3. Run actual production-path Level 5 ↔ Level 21 point equivalence.
4. Run exact repeated-pair regressions for 1↔17, 2↔18, 3↔19, 4↔20.
5. Run focused Level 21 presentation/startup coverage.
6. Run accepted-contract presentation coverage for Levels 1–20.
7. Run the Levels 1–16 campaign profile; require 32/32 exact.
8. Run the Level 17-origin recording.
9. Run broader focused presentation regression.
10. Run the full solution suite.
11. Run a fresh Release build.
12. Run `git diff --check`.

Stop on the first meaningful regression. Report the first production
divergence, precisely describe the old test's assertions and omissions, explain
why it passed, document the correction and actual-output oracle, repeated-pair
results, and whether the safeguard now protects future repeated shapes.

## Manual acceptance

After automated validation, provide this command and stop for Neal:

```text
dotnet run --project src\Tempest.Game -- --start-level 21 --lives 10
```

Manual focus: Level 21 tube matches accepted Level 5 / Shape 5 in scale,
placement, perspective, orientation, clipping and extents; Level 21 palette
remains appropriate. Do not request gameplay-mechanics evaluation. State that
gameplay testing remains paused until manual tube acceptance.

TEMPEST-END-LEVEL21-PRODUCTION-TUBE-REGRESSION-COMPLETE

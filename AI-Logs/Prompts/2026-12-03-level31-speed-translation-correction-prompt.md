# Level 31 Speed-Translation Correction

## Task classification

Level 31 candidate bug fix. Levels 1–30 are accepted and frozen; Level 31 is
not manually accepted.

## Objective

Correct only `Level31WaveSelection.MediumFlipperTankerSpeed` from `5f` to
`3.09375f`. The current equal 5-unit Tanker/projectile speeds prevent Tanker
shots from gaining lead. Keep raw Flipper speed `$60` and the Level 31
projectile speed at `5`.

The correction must preserve the Level 31 selector/admission fix, the manual
Pulsar/Fuseball/Spiker maximums of 4/1/1, Level 15 Flipper behavior and
presentation reuse, and accepted Levels 1–30. Preserve Pulsar movement as an
independent behavior if it currently shares the Flipper/Tanker translation.
Do not change shared speed conversion, projectile speed, selectors, species
caps, movement patterns, Level 15, Level 29/30, or implement Level 32.

The controlling authority is
`AI-Logs/Reports/2026-12-03-level31-speed-translation-regression-investigation-report.md`.
Do not repeat speed investigation, MAME use, or Level 20/21 runtime
measurements.

## Validation and manual acceptance

First characterize the existing production Tanker/projectile path; then test
the corrected speed and positive projectile lead through production movement.
Run selector/admission, caps, Tanker cargo, Level 15 behavior/presentation,
Level 29/30, progression/terminal, invincibility, frozen-level, campaign
profile, and protected recording regressions. Run the full solution suite
with a bounded hang timeout, a fresh non-incremental Release build, and
`git diff --check`.

Do not launch the interactive game or MAME. If automated validation passes,
hand off for Neal's manual retest using:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10 --invincible
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
```

Manual acceptance remains pending. Do not stage, commit, or push.

TEMPEST-END-LEVEL31-SPEED-TRANSLATION-CORRECTION-COMPLETE

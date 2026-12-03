# Level 31 Wave-Selector Dispatch Correction

Date: 2026-12-03

## Scope

Correct only the Level 31 enemy-admission selector precedence in
`CreateLevel3MixedEnemy`. Level 31's explicit wave policy must dispatch to
`Level31WaveSelection` before the shared Level 11 parameter-baseline branch.
Preserve `UsesLevel11ParameterDevelopmentBaseline` for its other shared
consumers. Do not redesign selector architecture, change Level 31 configuration
or enemy fundamentals, alter Level 15/Level 11 ownership, implement Level 32,
or address the separate speed concern.

The confirmed defect is that the Level 11 selector forces Spikers up to its
minimum of two while Level 31 rejects any Spiker above its configured maximum
of one. Ready Eggs are consequently retried and rejected as Spikers, serializing
the wave. Add a pre-change production-path characterization and permanent
production-integrated regression proving corrected species concurrency, the
one-Spiker maximum, and unchanged Level 11, Level 15, and Level 30 selector
behavior. Preserve the manually verified Level 31 caps: four Pulsars, one
Fuseball, one Spiker; preserve normal two-Flipper Tanker cargo and Level 15
Flipper/presentation reuse.

## Boundaries

- Treat the 2026-12-03 serialized-admission investigation report as controlling
  defect authority; do not repeat its investigation.
- Keep speed at its current candidate value and record
  `LEVEL 31 SPEED TRANSLATION — SEPARATE MANUAL-RETEST FOLLOW-UP`.
- Do not launch MAME or the interactive game.
- Preserve existing dirty/untracked work. Do not stage, commit, or push.
- Level 31 remains an unaccepted candidate until Neal's manual retest.
- Do not modify protected recordings or regenerate the accepted profile.

## Validation and handoff

Run the bounded pre-change characterization, focused Level 31 dispatch and
admission tests, manual caps and Tanker/cargo coverage, Level 11/15/30
regressions, Level 30→31 progression and Level 31 terminal/Level 32 unsupported
checks, Level 15→31 Flipper and presentation reuse, projectile translation,
global `--invincible` support, frozen Levels 1–30 coverage, the accepted
Levels 1–16 campaign profile, and the protected Level 17-origin recording.
Then run the full solution suite with a bounded hang timeout, a fresh
non-incremental Release build, and `git diff --check`.

If automated validation passes, provide these manual commands and stop:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10 --invincible
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
```

Manual retest should confirm multiple species coexist without a serial
Spiker-only chain; the one-Spiker, four-Pulsar, and one-Fuseball caps; normal
Tanker two-Flipper cargo; Level 15 Flipper behavior; wave completion and Level
31 terminal behavior. Observe climb speed only as a separate follow-up.

Create a paired correction report and Process Audit under `AI-Logs/` using
slug `level31-selector-dispatch-correction`. The report must record the
original dispatch defect, exact change, retained Level 11 baseline, production
regression, accepted-level results, preserved caps, separate speed concern,
validation, manual commands, and pending acceptance. End with exactly one
required disposition token.

TEMPEST-END-LEVEL31-SELECTOR-DISPATCH-CORRECTION-COMPLETE

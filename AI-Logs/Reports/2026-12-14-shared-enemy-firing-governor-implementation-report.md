# Shared Enemy-Firing Governor Implementation Report

**Status: PARTIAL — candidate implementation is not ready for manual testing.**

## Executive summary

Implemented a shared firing governor for production Tankers and Spikers, with
deterministic unit/integration coverage and focused test passes. The required
full suite then failed the accepted `lvl1-16` campaign profile at **Level 3 /
ExitZoom**: expected recording frame 2643 was missing; the last passing
checkpoint was **Level 3 / Playing**. Per the accepted-recording gate, work
stopped at that mismatch. The profile was not regenerated or altered.

The full suite also reported nine other failures. Because the accepted profile
failed, this candidate is **not** handed off for arcade-frequency acceptance.
The Release build and `git diff --check` were not run after the stop condition.
No interactive game was launched.

## Starting state and authority

- Branch: `master`; HEAD: `b513df6eddf85a5df3085ae9fda4f03277ac5b26`;
  upstream: `origin/master`.
- The worktree was already extensively modified and contained unrelated
  untracked files. Existing changes, including the Level 14 development
  diagnostic, were preserved. Neal authorized proceeding with the shared
  firing work while keeping that diagnostic development-only.
- The candidate was based on the current repository instructions, the two
  requested 2026-12-14 enemy-firing investigation reports, current production
  source, and the project-local Atari disassembly. No Internet ROM source was
  used.
- No files were staged; no commit or push occurred.

## Scope and implementation

Added `EnemyFiringGovernor` as the shared production policy for Tanker and
Spiker firing. It applies the ROM-backed pressure thresholds
`00/E0/F0/FA/FF`, a translated host-height cutoff for ROM along `$30`, the
actor's recharge state, active-shot pressure, shared projectile capacity, and
the random firing gate. Rejection or unavailable capacity does not reload the
actor delay; successful creation reloads the configured delay.

Production Tankers now use the shared governor rather than their independent
ammunition/timer/24%-roll firing path. Legacy Tanker ammunition and timer
fields remain for existing development and identity scenarios but do not
control production firing. Tanker movement, cargo, admission/hatching, and
death/release mechanics were not intentionally changed.

Applicable live production Spikers use the same governor while in the existing
`Building` or `Retreating` lifecycle states. The generic production Spiker no
longer depends on its one-off growth/retreat transition for its firing
opportunity. This eligibility mapping is a **PROJECT TRANSLATION**; exact
`$0283/$80` suppression mapping remains unresolved. Spiker growth, movement,
retreat/re-entry, and lane behavior were not intentionally changed.

Flipper firing execution and movement were left in place; only the shared ROM
pressure-threshold definition is reused. The Level 14 firing diagnostic remains
separate and development-only.

The 60-Hz simulation, projectile speed, and existing configured holdoff/
recharge values were not rescaled or tuned. Exact Atari state cadence and
precise repeat-shot timing remain unresolved. The ROM firing architecture and
thresholds are **ROM-BACKED**; host-height and lifecycle mappings are
**PROJECT TRANSLATIONS**. Manual acceptance remains **PENDING**.

## Changed files

Candidate implementation and focused coverage:

- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs` — new shared governor.
- `src/Tempest.Game/Properties/AssemblyInfo.cs` — test visibility for the
  internal governor.
- `tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs` — governor and
  production Tanker/Spiker tests.
- `src/Tempest.Game/Gameplay/Tanker.cs` and
  `src/Tempest.Game/TempestGame.cs` — production firing integration. These
  files also contained pre-existing Level 14 diagnostic work at task start;
  that work was preserved.
- `tests/Tempest.Game.Tests/ArcadeFlipperFiringTests.cs`,
  `Level7SpikerFiringTests.cs`, `Level16ProductionTests.cs`,
  `Level18ProductionTests.cs`, `Level3MixedWaveTests.cs`,
  `Level3TestModeTests.cs`, and `TankerProjectileLeadTests.cs` — focused
  regression expectations and deterministic random scripts updated for the
  new production firing opportunities.

The repository also contains pre-existing modifications and untracked files
outside this candidate. They were not cleaned, staged, or otherwise disturbed.

## Validation

**PASS — expanded Tanker/Spiker regressions:** 494 passed, 0 failed.

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj
  --filter "FullyQualifiedName~Tanker|FullyQualifiedName~Spiker|FullyQualifiedName~Level3MixedWaveTests|FullyQualifiedName~Level3TestModeTests|FullyQualifiedName~Level16ProductionTests|FullyQualifiedName~Level18ProductionTests"
  --blame-hang-timeout 5m
```

**PASS — focused governor, Flipper, Level 7 Spiker, and bounded deterministic
Level 14 production-soak coverage:** 48 passed, 0 failed.

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj
  --filter "FullyQualifiedName~EnemyFiringGovernorTests|FullyQualifiedName~ArcadeFlipperFiringTests|FullyQualifiedName~Level7SpikerFiringTests|FullyQualifiedName~Level14ProductionTests.LevelFourteenProductionSoakConservesReachableSpeciesAndIdentityDeterministically"
  --blame-hang-timeout 5m
```

**FAIL — full automated suite:** 2727 passed, 10 failed, 0 skipped. The
accepted campaign profile failed first at Level 3 / ExitZoom (missing expected
recording frame 2643); last passing checkpoint: Level 3 / Playing. Other
reported failures were:

- `Level15TubeCandidateTests.DirectFuseballShotResolvesItsOriginalIdentity`
- `Level15FuseballPolicyTests.LevelFifteenBaselineSelectsFuseballAndKeepsItNonterminalWhileSupplyRemains`
- `Level15TubeCandidateTests.DirectFuseballReconstructsAsTheSameGenericOriginalAfterDeath`
- `Level15TubeCandidateTests.SeededDirectStartCandidateWaveConservesEveryIdentityBeyondStartup`
- `Level15TubeCandidateTests.DirectFuseballZapResolvesItsOriginalIdentity`
- `Level200PulsarDiagnosticTests.RepeatedPlayerDeathReconstructionKeepsMixedLevel17IdentityThroughProductionAdmission`
- `Level26ProductionTests.ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath` (both parameter cases)
- `Level7ProductionTests.DirectLevel7DiagnosticUsesProductionConfigurationFiringAndFreshReplay`

Command:

```text
dotnet test TempestCSharp.slnx --blame-hang-timeout 5m
```

**NOT RUN:** Release build and `git diff --check`. They were not run after the
accepted campaign-profile mismatch triggered the stop gate. No executable
security block occurred.

## Unresolved issues and disposition

- The campaign recording mismatch and other suite failures must be resolved or
  explicitly dispositioned before this candidate can be considered ready.
  Do not regenerate the accepted recording or rewrite its contract to fit this
  implementation.
- Investigate whether the new firing opportunities are affecting unrelated
  deterministic outcomes, and preserve the authorized firing-only scope.
- Exact arcade repeat-shot cadence and Tanker/Spiker firing frequency still
  require Neal's manual MAME/C# comparison. Do not tune holdoffs autonomously.
- Manual acceptance is **PENDING**. No interactive gameplay was launched.
- No staging, commit, or push occurred.

## Manual handoff commands

After the accepted-contract blocker is dispositioned and automated validation
is complete, use normal production starts with Tankers and Spikers:

```powershell
dotnet run --project src\Tempest.Game -- --level 7
dotnet run --project src\Tempest.Game -- --level 15
```

These are launch instructions only; they were not run here. Compare Tanker
frequency/repeat intervals and Spiker firing while watching cargo, movement,
growth, retreat/re-entry, lane behavior, Flipper firing, projectiles, deaths,
wave completion, and transitions. Manual acceptance remains **PENDING**.

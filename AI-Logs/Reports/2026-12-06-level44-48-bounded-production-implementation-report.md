# Levels 44-48 Bounded Production Implementation Report

Date: 2026-12-06

## Executive summary

Implementation candidate for production Levels 44-48 is complete. The campaign
now resolves directly and naturally through Level 48, while Level 49 remains
unsupported. Automated validation passes. Manual gameplay acceptance remains
pending.

Evidence classifications:

- Configuration: ROM-BACKED from the completed local investigation.
- Maximum Pulsars = 3: Neal's subsequent manual implementation decision.
- Spiker 1.5625f host speed: Neal's subsequent manual decision; PROJECT TRANSLATION
  of `$D8`.
- Level 43 Spiker behavior: accepted PROJECT DECISION / existing production behavior.
- Levels 44-48 implementation: candidate implementation, not final acceptance.

## Starting state

- Branch: `master`
- HEAD: `eb06d33832dcde1fbd7f4eb808a5b10037cfbff9`
- Upstream/tracking: `master...origin/master`
- Starting index: empty
- Pre-existing tracked work: modified `.gitignore`
- Pre-existing untracked work: `.cursor/`, 2026-12-04 workspace-normalization prompt/
  reports, two 2026-12-06 Level 44-48 investigation AI-Logs, and
  `tests/Tempest.Game.Tests/TestResults/`.
- Starting production checkpoint: Levels 1-43 accepted and Level 43 terminal.

## Authority inspected

- `AI-Logs/Reports/2026-12-06-level44-48-rom-configuration-investigation-report.md`
- `AI-Logs/Prompts/2026-12-06-level44-48-rom-configuration-investigation-prompt.md`
- `AI-Logs/Prompts/2026-12-06-level44-48-bounded-production-implementation-prompt.md`
- Existing Level 43 production configuration and tests
- Existing repeated-shape/presentation catalogs
- Existing progression and policy validator

The ROM investigation was not repeated.

## Implementation performed

- Added `Level44Through48WaveSelection` with explicit medium supply,
  hard supply, per-type maxima, cargo vectors, admission helpers, raw
  Spiker speed `$D8`, and 1.5625f host translation.
- Added production configurations for Levels 44-48.
- Extended natural progression 43 -> 44 -> 45 -> 46 -> 47 -> 48.
- Made direct startup resolve Levels 44-48 and reject Level 49.
- Extended the policy/production inventory boundary to Level 48.
- Reused the Level 43 sustained-growth and unselected-lane policy flags.
- Preserved Level 43's existing `$D0` / 1.5f Spiker path.
- Reused the 16-shape cycle for presentations:
  44 -> Shape 12 / owner 12,
  45 -> Shape 13 / owner 13,
  46 -> Shape 14 / owner 14,
  47 -> Shape 15 / owner 15,
  48 -> Shape 16 / owner 16.
- Added the owner-16 repeating-24 lane-angle/cargo movement path for Level 48.

## Exact configuration

| Level | Medium supply | Hard supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Spiker raw | C# speed |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 44 | 33 | 37 | 2 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 45 | 34 | 38 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 46 | 35 | 39 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 47 | 36 | 41 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 48 | 37 | 42 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |

## Spiker reuse

Levels 44-48 set `SuppressInterimSpikerGrowthRetreat` and
`CycleSpikerThroughUnselectedLanes`, reusing the accepted Level 43 policy.
Level 43 remains on `Level27WaveSelection.SpikerSpeedRaw` `$D0` and
`MediumSpikerSpeed` 1.5f. Levels 44-48 use
`Level44Through48WaveSelection.SpikerSpeedRaw` `$D8` and
`MediumSpikerSpeed` 1.5625f.

## Tests added/updated

- Added `Level44Through48ProductionTests` for supply, hard supply, maxima,
  repeated shapes, Spiker behavior/speed, progression, direct startup, cargo,
  and Level 49 rejection.
- Updated direct-start and terminal-boundary assertions for the Level 48 boundary.
- Updated policy inventory, invalid-start, invincible, and repeated-shape
  regressions.
- Existing Level 43 tests remain focused on its 1.5f and accepted lane/growth
  behavior.

## Automated validation

- Focused 44-48 / Level 43 / direct-start tests: PASS, 69/69.
- Policy, startup, and repeated-shape regressions: PASS in focused rerun.
- Complete solution suite: PASS, 2469/2469.
- Fresh Release solution build: PASS, 0 warnings, 0 errors.
- `git diff --check`: PASS.
- Protected gameplay recordings were exercised by the complete test suite where
  applicable; no protected recording was modified.

## Unresolved and manual acceptance

- Manual gameplay acceptance is pending.
- Interactive Tempest was not launched.
- No Level 49 implementation was added.
- Any observed cargo or Spiker discrepancies should be reported as manual
  acceptance findings rather than inferred into accepted behavior.

## Final Git state

- Branch: `master`
- HEAD: `eb06d33832dcde1fbd7f4eb808a5b10037cfbff9`
- Tracking: `master...origin/master`
- Index: empty; no files staged
- Pre-existing `.gitignore`, `.cursor/`, workspace-normalization AI-Logs,
  investigation AI-Logs, and `TestResults/` remain untouched or untracked as
  applicable.
- No commit or push was created.

## Manual direct-start commands

Run one level at a time:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 44
dotnet run --project src\Tempest.Game -- --start-level 45
dotnet run --project src\Tempest.Game -- --start-level 46
dotnet run --project src\Tempest.Game -- --start-level 47
dotnet run --project src\Tempest.Game -- --start-level 48
```

Final status: implementation candidate ready for Neal's manual gameplay testing.

# Bounded Level 28 Implementation Report

Date: 2026-12-02

## Executive summary

**PASS — LEVEL 28 IMPLEMENTATION COMPLETE FOR MANUAL TESTING.**

Manual acceptance remains pending. Level 28 is now the terminal production
configuration; Level 29+ remains unsupported. No commit, push, or staging was
performed.

## Starting authority and checkpoint

- Starting checkpoint: accepted production Levels 1-27.
- Starting terminal: Level 27.
- Superseding authority: `AI-Logs/Reports/2026-12-02-level27-final-closeout-report.md`.
- Candidate scope: displayed Level 28 only.

## Level 28 configuration sheet

| Field | Level 28 value | Authority/source | C# representation |
|---|---:|---|---|
| Displayed/effective level | 28 | ROM cycle/configuration context | `DisplayedLevel=28`, override 28 |
| Progression index | 27 | Project progression mapping | `ProgressionIndex=27` |
| Board/canonical presentation | Level 12 / Shape 12 | Repeating 16-shape presentation | `Level12Production.Definition` |
| Palette | cycle 1 | `RomPaletteCatalog` | `PaletteIndex=1` |
| Ordinary enemy supply | 29 | ROM-BACKED parameter table | `Level28WaveSelection.OrdinaryEnemySupply` |
| Physical enemy slots | 7 | Existing production envelope | `MaximumPhysicalEnemySlots=7` |
| Flipper bounds | 0-5 | ROM-BACKED table; ordinary minimum excludes selection | existing selection seam |
| Tanker bounds | 1-2 | ROM-BACKED table | `Level28WaveSelection` |
| Spiker bounds | 1-1 | ROM-BACKED table | `Level28WaveSelection` |
| Pulsar bounds | 1-3 | ROM-BACKED table | `Level28WaveSelection` |
| Fuseball bounds | 1-3 | ROM-BACKED table | `Level28WaveSelection` |
| Flipper movement | $19 | ACCEPTED Level 12 repeated behavior | `Level12ConstantFlip` |
| Flipper/Tanker host speed | 3.5 | ROM-BACKED raw $92 / existing translation seam | `MediumFlipperTankerSpeed` |
| Spiker host speed | 1.5625 | ROM-BACKED raw $D8 / existing translation seam | `MediumSpikerSpeed` |
| Starting Spike raw | $A8 | ROM-BACKED cycle table | existing inverted host-height translation |
| Tanker cargo raw types | $03, $01 | ROM-BACKED cargo table | existing two-unit cargo lifecycle |
| Pulsar threshold | $A0 | ROM-BACKED table | existing mapped host threshold |
| Pulsar flip rate | $14 | ROM-BACKED table | existing Pulsar movement configuration |
| Fuseball movement | $40 / $C0 | ROM-BACKED table | existing Fuseball configuration inputs |
| Shot holdoff | $14 / 20 ticks | ROM-BACKED data plus PROJECT APPROXIMATION | existing C# tick cadence |
| Enemy-shot capacity | 3 | ROM-BACKED slot last-index $02 | existing shared property |
| Enemy-projectile speed | 5 host units/update | ACCEPTED Levels 21-32 translation | shared `EnemyBulletMovementSpeed` |

## Flipper and presentation reuse

Level 28 reuses `BelowRimFlipperProgram.Level12ConstantFlip` and the
`Level12Production.Definition` presentation. No Level-28-specific tube
geometry, calibration, projection, placement, ExitZoom correction, or Flipper
strategy was added.

## Progression

Natural progression now includes
`Level 27 -> ExitZoom -> Level 28 Approach -> Level 28 Playing`.
Level 28 is terminal and `GetProductionLevel(29)`/direct startup of Level 29
are unsupported.

## Technical-debt branch

No architecture or technical-debt branch was added. Level 28 reuses existing
level-policy and actor seams.

## Validation

- Level 28 focused tests: PASS, 6/6
- Adjacent Level 27/28/direct-start/invincibility gates: PASS, 49/49
- Full solution suite: PASS, 2224/2224
- Campaign/profile and protected recording tests included in the full suite:
  PASS; no protected profile or recording was regenerated.
- Fresh Release build: PASS, 0 warnings, 0 errors
- `git diff --check`: PASS

## Frozen levels

Levels 1-27 remain covered by the existing accepted-contract suite. The only
terminal-boundary changes are the Level 27→28 progression and terminal assertions.

## Git state

No files were staged or committed. The pre-existing `.github/copilot-instructions.md`
worktree modification was left untouched. Unrelated untracked AI-Logs and local
artifacts remain unowned.

## Manual handoff

Direct Level 28:

```text
dotnet run --project src\Tempest.Game -- --start-level 28 --lives 10
```

Natural transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 27 --lives 10
```

Observation mode:

```text
dotnet run --project src\Tempest.Game -- --start-level 28 --lives 10 --invincible
```

Manual acceptance remains pending.

LEVEL 28 STABLE FOR MANUAL TESTING

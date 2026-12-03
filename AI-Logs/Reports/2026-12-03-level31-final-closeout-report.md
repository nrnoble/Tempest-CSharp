# Tempest Level 31 Final Closeout Report

Date: 2026-12-03

## Executive summary

**LEVEL 31 MANUAL ACCEPTANCE — PASS.** Neal reported acceptance after retesting
the selector-dispatch and Flipper/Tanker speed corrections. This closeout
records accepted production Levels 1-31, Level 31 terminal, no current
candidate, and Level 32+ unsupported. No new gameplay investigation, MAME
launch, interactive game launch, or Level 32 implementation was performed.

## Starting state and authority

- Branch: `master`.
- Starting HEAD and `origin/master`:
  `87d5853412f65b584d169d0b0b5d6afaa0b662cc`.
- Starting index was clean. The worktree already contained Level 31 candidate
  source/tests and integration/boundary changes, plus numerous unrelated
  changes and untracked AI records. All were preserved.
- Pre-existing unrelated tracked changes to `.github/copilot-instructions.md`
  and `AI-Logs/Reports/2026-12-02-level30-final-closeout-report.md` were
  excluded. Unrelated AI prompts/reports, Process Audits, Session Thoughts,
  MAME/reference material, protected recordings, screenshots/videos, TEMP,
  private, and user assets were not staged.
- Read the current
  [selector-dispatch correction](./2026-12-03-level31-selector-dispatch-correction-report.md),
  [speed-translation correction](./2026-12-03-level31-speed-translation-correction-report.md),
  [Level 30 final closeout](./2026-12-02-level30-final-closeout-report.md),
  and current durable development/behavior records. Their `MANUAL ACCEPTANCE
  PENDING` candidate statuses are superseded by Neal's explicit Level 31
  manual acceptance for this closeout.
- The original candidate speed/admission defects and accepted corrections
  remain as recorded in the correction reports; no stale candidate
  assumptions were reused.

## Accepted Level 31 configuration and behavior

| Field | Accepted value |
|---|---|
| Displayed/effective level | 31 |
| Progression index / Board index | 30 / 14 |
| Canonical presentation owner / palette | Level 15 / second-cycle index 1 |
| Ordinary original supply / physical enemy slots | 31 / 7 |
| Flippers | 0-5; ordinary selection disabled |
| Tankers / Spikers / Pulsars / Fuseballs | 1-3 / 1-1 / 1-4 / 1-1 |
| MaximumPulsars / MaximumFuseballs / MaximumSpikers | 4 / 1 / 1 |
| Tanker cargo | Two Flipper identities |
| Raw Flipper speed / Flipper-Tanker host speed | `$60` / 3.09375 |
| Enemy projectile speed / configured relative lead | 5 / +1.90625 |
| Pulsar fixed / deep-side speed | 1.375 / 5.0 |
| Starting Spike raw / host translation | `$A0` / approximately 142.857 |
| Spiker speed | 1.5625 |
| Pulsar threshold / pulse beat / flip rate | `$A0` / `$06` / `$14` |
| Fuseball movement inputs | `$C0` / `$C0` |
| Shot holdoff / active enemy-shot capacity | 20 ticks / 3 |

`MaximumPulsars = 4` and `MaximumFuseballs = 1` are manually verified against
MAME and accepted configuration; Spiker maximum remains 1. The Flipper/Tanker
host speed 3.09375 is an accepted practical PROJECT TRANSLATION; raw `$60` is
preserved and is not claimed to literally equal 3.09375. Level 31 Pulsar
deep-side movement remains explicitly 5.0, independent of the corrected
Flipper/Tanker speed. The accepted 5-host-units/update projectile speed is a
PROJECT TRANSLATION, not literal ROM-speed equivalence.

The original selector defect was that Level 31 enabled
`UsesLevel11ParameterDevelopmentBaseline` and `UsesLevel31RomWavePolicy`, but
production `CreateLevel3MixedEnemy` checked the Level 11 baseline first.
Level 31 therefore dispatched through `Level11WaveSelection`, serializing
Spiker admission. Production now gives `Level31WaveSelection` precedence
while retaining the Level 11 parameter baseline for its other shared
consumers. Production-path regressions protect Spiker/non-Spiker coexistence
and selector ownership for Levels 11, 15, and 30.

Level 31 reuses accepted Level 15 Flipper behavior and canonical presentation.
Natural progression is `Level 30 -> ExitZoom -> Level 31 Approach -> Level 31
Playing`; Level 31 is terminal and Level 32+ remains unsupported. The
Levels 27-32 working assumption remains that fundamental enemy behavior is
stable unless Neal observes a concrete discrepancy. Level 32's intended
Flipper relationship is Level 16 behavior, but it is not implemented.
Broader Pulsar behavior and the Level 11/27 rim-entity visual issue remain
deferred.

## Durable documentation and prompt

- Updated `TEMPEST-DEVELOPMENT-NOTES.md` current checkpoint and added accepted
  Level 31 record.
- Added `TEMPEST-BEHAVIOR-SPEC.md` Level 31 final closeout.
- Added paired prompt
  `AI-Logs/Prompts/2026-12-03-level31-final-closeout-prompt.md`.
- The existing `AI-Logs/Copilot.txt` is already tracked and unchanged.

## Validation

| Gate | Result |
|---|---|
| Focused Level 31, Tanker projectile lead, Level 29 and Level 30 tests | **PASS — 33/33** |
| Level 31 configuration, selector coexistence/ownership, caps, cargo, Level 15 Flipper/presentation reuse, progression, terminal, and invincibility checks | **PASS — included in focused tests** |
| Level 29/30 speed regressions | **PASS — included in focused tests** |
| Full solution suite with bounded hang timeout | **PASS — 2,252/2,252** |
| Immutable Levels 1-16 campaign profile | **PASS — included in full suite; all 32 checkpoints/final telemetry matched and test verified profile bytes unchanged** |
| Protected Level 17-origin recording | **PASS — headless playback 2,609/2,609 frames, zero remaining, `RecordingCompleted`, Level 18 `PlayerDying`** |
| Fresh non-incremental Release rebuild | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |
| MAME / interactive game | **NOT RUN**, as required |

Commands:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~Level31ProductionTests|FullyQualifiedName~TankerProjectileLeadTests|FullyQualifiedName~Level29ProductionTests|FullyQualifiedName~Level30ProductionTests"
dotnet test TempestCSharp.slnx --blame-hang-timeout 5m
dotnet run --no-build --project src\Tempest.Game -- --headless-playback TEMP\GameplayRecordings\lvl-17-test.json --json
dotnet build TempestCSharp.slnx -c Release --no-restore -t:Rebuild
git diff --check
```

The campaign-profile test reads the protected recording and checks its
profile bytes remain unchanged. The Level 17-origin playback was headless and
did not write to its recording. Protected assets were not regenerated or
modified.

## Staging, commit, push, and remote verification

**Staging and staged review — PASS.** The index contains exactly 41 authorized
Level 31 closeout paths; `git diff --cached --check` passed and the staged file
list contains no unrelated paths.

- Production (4): `LevelConfiguration.cs`, `LevelProgression.cs`,
  `Level31WaveSelection.cs`, and `TempestGame.cs` under
  `src/Tempest.Game/`.
- Tests (23): `DebugControllerTests.cs`, `DirectLevelStartupTests.cs`,
  `InputDiagnosticTests.cs`, `InvincibleDiagnosticsTests.cs`,
  `Level12ProductionTests.cs`, `Level13ProductionTests.cs`,
  `Level15TubeCandidateTests.cs`, `Level20ProductionTests.cs`,
  `Level21ProductionTests.cs`, `Level22ProductionTests.cs`,
  `Level23ProductionTests.cs`, `Level24ProductionTests.cs`,
  `Level25ProductionTests.cs`, `Level26ProductionTests.cs`,
  `Level27ProductionTests.cs`, `Level28ProductionTests.cs`,
  `Level29ProductionTests.cs`, `Level30ProductionTests.cs`,
  `Level31ProductionTests.cs`, `LevelConfigurationTests.cs`,
  `RomPresentationMetadataTests.cs`, `StartLevelTests.cs`, and
  `TankerProjectileLeadTests.cs`, all under `tests/Tempest.Game.Tests/`.
- Durable documentation (2): `TEMPEST-DEVELOPMENT-NOTES.md` and
  `TEMPEST-BEHAVIOR-SPEC.md`.
- Level 31 provenance records (12): six paired prompts/reports for bounded
  implementation, serialized enemy-admission investigation and correction,
  speed-translation regression investigation and correction, and this final
  closeout, under `AI-Logs/Prompts/` and `AI-Logs/Reports/`.

The pre-existing `.github/copilot-instructions.md` and Level 30 report edits,
unrelated AI prompts/reports, Process Audits, Session Thoughts, MAME/reference
data, protected recordings, screenshots/videos, and TEMP/private/user assets
remain excluded. `AI-Logs/Copilot.txt` is already tracked and unchanged.

The staged review confirmed active Level 31 selector dispatch, host speed
3.09375 with raw `$60`, projectile speed 5, manually accepted caps 4/1/1,
Pulsar deep-side speed 5.0, Level 15 Flipper/presentation reuse, Level 30→31
progression, Level 31 terminal behavior, Level 32 unsupported, and no
Level 32 production.

**Primary production commit — PASS:** `a876f054a437abbf85e202921b976afd9b8ab5d1`,
`Complete accepted Level 31 production`. The closeout report was updated
immediately after the commit. The report-only synchronization commit and
push are the next authorized actions; remote verification and final local
state are not yet captured.

## Final local repository state

Final repository state is captured after push and independent GitHub
verification.

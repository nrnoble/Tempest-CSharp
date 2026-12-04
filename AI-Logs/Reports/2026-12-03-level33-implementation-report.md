# Level 33 Implementation Report

## Executive summary

**Task class:** New-level candidate implementation  
**Objective:** Implement production Level 33 on the adopted architecture, with typed Flipper/Fuseball Tanker cargo, the observed third-cycle palette translation, Level 32→33 progression, validation, regression coverage, and a manual handoff.  
**Disposition:** Automated validation passed. Manual acceptance remains pending; Level 33 is not yet accepted.

## Starting state and authority

- The original worktree contained unrelated local changes. Work was isolated in `C:\Users\nrnob\source\repos\Tempest-Level33`, detached at production `master` commit `8df8ded499074418b9658d54eb56020ae3b784c6`.
- The authorized prompt was preserved at `AI-Logs/Prompts/2026-12-03-level33-implementation-prompt.md` and hash-verified against the supplied task.
- The original worktree and its unrelated files were left untouched. Protected gameplay recordings were only read through a temporary junction, which was removed after each test run.
- The implementation followed the settled Level 33 investigation and approved project translations; no new arcade or ROM investigation was performed.
- At final check, the linked worktree remained detached at the same HEAD, with an empty index. Nothing was staged, committed, or pushed.

## Adopted Level 33 configuration

| Property | Level 33 candidate |
|---|---|
| Displayed level / progression index / effective parameter level | 33 / 32 / 33 (`$21`) |
| Ordinary enemy supply | 33 |
| Canonical tube/presentation owner | Level 1; reuse its geometry, projection, calibration, lane geometry, and entity registration |
| Board / palette cycle | Board 0 / cycle 2 |
| Starting player lane / position | 7 / 0.5 |
| Starting Spikes / Spikers | None / none |
| Flippers | Minimum 0, maximum 5; ordinary direct admission disabled |
| Tankers | Minimum 1, maximum 2 |
| Pulsars | Minimum 1, maximum 3; no Tanker cargo |
| Fuseballs | Minimum 1, maximum 5; direct admission and Tanker cargo enabled |
| Tanker cargo | Exactly two homogeneous Flippers or two homogeneous Fuseballs; vector `[01, 01, 03, 01]`, randomized start with cyclic availability |
| Physical enemy envelope | Existing seven-unit project translation; distinct from the ROM's seven addressable records and separate six-count activation gate |
| Flipper/Tanker practical speed | 3.09375, PROJECT TRANSLATION; preserve raw Flipper/Tanker source value `$94` without claiming a literal conversion |
| Pulsar tuning | Threshold `$A0`; pulse beat `$06`; flip rate `$14`; firing disabled; existing accepted movement semantics |
| Fuseball tuning | Movement flag `$C0`; probability threshold `$C0`; existing Fuseball actor behavior |
| Enemy projectile speed | 5; positive Tanker projectile lead protected |
| Level boundaries | Level 32 progresses to 33; Level 33 is terminal; Level 34+ remains unsupported |

### Palette classification

The cycle-2 host palette is a **PROJECT TRANSLATION based on ARCADE-OBSERVED MAME presentation**, not recovered Atari palette bytes. It maps the tube/rim/rails to yellow, player lane to blue, Tanker outline to cyan, Flipper to green, Pulsar to magenta, Level 33 HUD text to yellow with the observed red text role, and the Fuseball-cargo Tanker marker to red/green/blue/yellow. Cycles 0 and 1 remain unchanged.

## Implementation

### Production files

- `src/Tempest.Game/Levels/Level33WaveSelection.cs` — Level 33 eligibility, caps, seven-unit admission envelope, randomized-start/cyclic homogeneous cargo selection, and cargo capacity.
- `src/Tempest.Game/Levels/LevelConfiguration.cs`, `LevelProgression.cs`, `Level.cs`, and `LevelPolicyValidator.cs` — Level 33 production identity/configuration, natural progression, terminal boundary, cargo/reconstruction capabilities, and validator inventory.
- `src/Tempest.Game/Levels/Level3WaveLedger.cs` — species added to each cargo identity while retaining owner, ordinal, and lifecycle; homogeneous two-unit Tanker pairs are validated.
- `src/Tempest.Game/Gameplay/Tanker.cs` and `Fuseball.cs` — typed Tanker cargo and cargo-aware Fuseball identity using the existing actor.
- `src/Tempest.Game/TempestGame.cs` — Level 33 production selector dispatch; typed cargo selection, release, materialization, capacity admission, pending activation, zap/destruction, death reconstruction, re-entry, identity validation, and terminal resolution. The established Flipper pending-activation list remains `List<Flipper>`; Fuseball cargo uses its own typed list.
- `src/Tempest.Game/Rendering/CyclePaletteResolver.cs`, `AtariHudVector.cs`, and `VectorRenderer.cs` — cycle-2 role colors and a small multicolor center marker only for Fuseball-carrying Tankers.

### Typed cargo and lifecycle

The ledger retains each cargo unit's Tanker/original owner, child ordinal, species, and state. A released Flipper uses the established Flipper factory; a released Fuseball uses the existing Fuseball actor and behavior. Both remain cargo identities through pending activation, active representation, destruction, Super Zapper/stillborn handling, death reconstruction, re-entry, and terminal resolution. Cargo does not become an ordinary original Fuseball, and ordinary/direct Fuseball behavior is unchanged.

The renderer selects the marker from the Tanker's cargo species; the marker does not affect Tanker gameplay. Flipper-carrying Tankers retain their existing appearance.

### Tests changed or added

- Added `tests/Tempest.Game.Tests/Level33ProductionTests.cs` and `Level33CargoLifecycleTests.cs` for production configuration, selector ownership, composition/admission, homogeneous typed cargo, lifecycle, renderer, palette, speed/lead, progression, and terminal-boundary contracts.
- Updated the campaign-boundary and relevant compatibility tests in `DebugControllerTests.cs`, `DirectLevelStartupTests.cs`, `InputDiagnosticTests.cs`, `InvincibleDiagnosticsTests.cs`, `Level12ProductionTests.cs`, `Level13ProductionTests.cs`, `Level15TubeCandidateTests.cs`, `Level20ProductionTests.cs` through `Level32ProductionTests.cs`, `LevelConfigurationTests.cs`, `LevelPolicyValidatorTests.cs`, `RomPresentationMetadataTests.cs`, `StartLevelTests.cs`, and `TankerProjectileLeadTests.cs`.
- The two full-suite failures on the first run were stale invalid-input expectations that treated `33` as unsupported. They now use `34`, which remains unsupported. No production behavior was changed to satisfy those assertions.

## Validation

- **PASS — focused Level 33 tests:** 15 passed in the initial focused run; later selector/cargo coverage was included in the broader 372-test selection.
- **PASS — Level 33 and Tanker projectile-lead regression:** 26 passed.
- **PASS — focused cargo, selector, palette, validator, projectile, Super Zapper, and frozen-level regressions:** 372 passed, 0 failed.
- **PASS — campaign profile:** `CampaignProfileTests`, 5 passed. The protected `lvl1-16` recording was accessed through a temporary read-only junction; no profile or recording was regenerated.
- **PASS — protected Level 17-origin playback:** headless playback of `lvl-17-test.json` completed at boundary 2609/2609 with `RecordingCompleted`; the recording was not modified.
- **PASS — full solution suite:** `dotnet test TempestCSharp.slnx --no-restore --blame-hang-timeout 5min`; 2,291 passed, 0 failed, 0 skipped.
- **PASS — fresh non-incremental Release rebuild:** `dotnet build TempestCSharp.slnx -c Release --no-restore -t:Rebuild`; 0 warnings, 0 errors.
- **PASS — `git diff --check`.**
- Deterministic compatibility was checked with the campaign profile and protected Level 17-origin recording. These checks do not replace Neal's manual acceptance.

## POST-ARCHITECTURE LEVEL 33 IMPLEMENTATION EFFECTIVENESS

- **Extension-safety guide:** Clarified the independent responsibilities of canonical Level 1 presentation, Level 33 gameplay policy, cycle-2 palette, and Level 33 cargo policy.
- **`LevelPolicyValidator`:** Its final production validation accepted the candidate. No confirmed development-time catch by the validator is recorded; do not count final acceptance as evidence that it caught an incomplete configuration earlier.
- **Capability inventory:** Reduced rediscovery by exposing Level 33's displayed/effective identity, policy, supply, species limits, typed cargo species, presentation owner, shape row, palette cycle, and reconstruction capability in the existing inventory.
- **Typed-cargo integration:** Fit the existing identity ledger and actor lifecycle, but required coordinated updates across selection, capacity, materialization, pending activation, zap/destruction, reconstruction, and resolution. A separate Fuseball pending list preserved existing Flipper test seams.
- **Cross-level edits:** Shared production changes were limited to the required typed-cargo lifecycle and Level 33 dispatch. Earlier level configuration and gameplay values were not intentionally changed. Boundary assertions were advanced to the new terminal level. No comparable earlier-level edit-count baseline exists, so a reduction in cross-level edits cannot be quantified.
- **Regression signal:** The first complete suite exposed two stale unsupported-level parser assertions; both were corrected to test Level 34. Subsequent full suites passed. No remaining automated regression was observed.

## Manual handoff and remaining acceptance

Do not treat automated results as gameplay or visual acceptance. Manual testing remains pending. Neal should verify the Level 1 canonical presentation, cycle-2 colors, mixed Level 33 wave and caps, homogeneous Tanker cargo and marker, existing Flipper/Fuseball behavior, death/re-entry and Super Zapper handling, projectile lead, Level 32→33 transition, terminal behavior, and earlier-level compatibility.

Commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 33 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 33 --lives 10 --invincible
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10 --invincible
```

No unresolved implementation blocker is known. Manual acceptance is the remaining gate. The temporary recording junction was removed; the linked worktree is unstaged and uncommitted, and the original worktree remains untouched.

LEVEL 33 STABLE FOR MANUAL TESTING

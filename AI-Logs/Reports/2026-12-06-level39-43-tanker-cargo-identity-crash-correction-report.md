# Level 39-43 Tanker Cargo Identity Crash Correction Report

**Status:** Automated validation PASS; manual acceptance pending.

## Supersession

Supersedes:
- `2026-12-06-level39-43-bounded-production-implementation-report.md`
  - Any pre-correction conclusion that Tanker cargo release was ready for manual
    acceptance. Neal's report exposed a runtime identity-count exception that
    this correction addresses.

Does not supersede:
- The candidate's ROM-backed configuration, selection, and presentation
  findings, or validation unrelated to Tanker cargo release.

## Starting state and authority

- Branch `master`, HEAD `bcccb4efacff43b0be4ed750d4702220dcd8b2c7`, tracking
  `origin/master`; the index was empty.
- The worktree already contained the Levels 39-43 candidate implementation,
  workspace-normalization records, and unrelated changes. Those changes were
  preserved; no files were staged, committed, or pushed.
- Levels 1-38 remain accepted and frozen. Levels 39-43 remain candidate scope;
  no manual acceptance is claimed.
- The prior Levels 39-43 implementation report was treated as historical
  evidence, not as validation of this correction.
- The current project source, task prompt, and the reported production crash
  governed this correction. No ROM or arcade investigation was needed.

## Scope and cause

The reported `InvalidOperationException` occurred when a Blaster shot destroyed
a candidate-level Tanker while physical capacity allowed fewer children than
the Tanker's two owned cargo identities. `ReleaseTankerCargo` computed the
capacity-limited child count, but its capacity-aware ledger materialization
dispatch omitted the Levels 39-43 policy. The fallback release path materialized
the full pair, so the existing identity-count guard correctly threw.

The correction adds `UsesLevel39Through43RomWavePolicy` to the existing
capacity-aware dispatch. The ledger continues to retain both owned identities;
the child that cannot be physically allocated is marked
`NotAllocatedForPhysicalCapacity`. The runtime identity and species checks
remain enabled. No cargo vectors, candidate configuration values, or
Levels 1-38 behavior were changed.

## Files changed for this correction

- `src/Tempest.Game/TempestGame.cs` - include the candidate policy in
  capacity-aware cargo materialization.
- `tests/Tempest.Game.Tests/Level39Through43TankerCargoIdentityTests.cs` -
  deterministic production-selector, release, capacity-boundary, stillborn,
  and death-reconstruction coverage, including Level 38 controls.
- `AI-Logs/Prompts/2026-12-06-level39-43-tanker-cargo-identity-crash-correction-prompt.md`
  - exact supplied prompt, copied without modification.

This report is the paired correction record. Existing candidate and unrelated
worktree changes remain untouched.

## Validation

- **PASS** - focused candidate cargo identity suite: 74 passed, 0 failed.
  Covers production selection and ledger identity ownership, Blaster destruction
  with constrained capacity, natural release, delayed shot activation,
  Super Zapper stillborn resolution, and death reconstruction/re-entry.
- **PASS** - candidate and accepted-boundary regression filter: 129 passed,
  0 failed. Included Levels 39-43 production tests; Level 38 boundary controls;
  relevant Levels 33, 34, and 36-38 cargo/lifecycle tests; and Levels 22-23
  controls.
- **PASS** - protected Levels 1-16 campaign profile tests: 5 passed, 0 failed.
- **PASS** - protected Level 17-origin playback using the established script:
  `& '.\TEMP\GameplayRecordings\HeadlessTest.ps1' 'lvl-17-test.json' 2609`.
  The exact boundary and full playback both completed at 2609/2609 with zero
  frames remaining and `RecordingCompleted`; final state was Level 18
  `PlayerDying`, score 8175, and 8 lives. The script's out-of-range check
  returned its expected exit code 5.
- **PASS** - protected recording SHA-256 values matched the saved workspace
  manifest: `lvl1-16.json`
  `753BE87494690F73BAAB87B0B972EFF2DC7ABFC6EF6AD48117735F1E12E5978A`;
  `lvl-17-test.json`
  `FB0243430B13E4840E97490ABCE0B93A3F947DFF8369AA94D811B78856EE220B`.
- **PASS** - full solution tests with a 10-minute hang bound: 2445 passed,
  0 failed, 0 skipped.
- **PASS** - clean non-incremental Release build: 0 warnings, 0 errors.
  An initial `dotnet clean` invocation included unsupported `--no-restore` and
  was rejected with MSB1001 before cleaning; the clean was rerun without that
  switch, followed by the successful build.
- **PASS** - `git diff --check`.
- No interactive game or MAME was launched. Protected recordings and profile
  were not modified.

## Remaining acceptance and Git disposition

Automated validation establishes the mechanics but does not establish
gameplay-fidelity acceptance. Manual retest is still required on candidate
Levels 39-43; verify a Blaster-destroyed Tanker releases without the exception
and that its selected cargo identities remain correct. Level 38 is the
capacity-policy boundary control.

Suggested direct-start commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 39
dotnet run --project src\Tempest.Game -- --start-level 40
dotnet run --project src\Tempest.Game -- --start-level 41
dotnet run --project src\Tempest.Game -- --start-level 42
dotnet run --project src\Tempest.Game -- --start-level 43
```

No staging, commit, or push was performed or authorized. The candidate remains
unaccepted pending Neal's manual retest.

Blame-enabled test runs produced untracked sequence and hang-dump diagnostics
under `tests/Tempest.Game.Tests/TestResults/`; they were left in place and not
modified.

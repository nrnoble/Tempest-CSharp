# Levels 81-99 enemy admission runtime correction

Date: 2026-12-07

Supersedes:
- `2026-12-07-level81-99-final-combined-production-implementation-report.md`
  - Its validation did not establish that ordinary enemies hatch successfully
    or that the candidate is playable. See the separate findings below about
    effective Tanker speed and the physical-slot policy.

Does not supersede:
- That report's historical test and build results, Level 99 selection decision,
  or pending manual-acceptance status.

## Summary and starting state

Neal reported an unhandled `ArgumentOutOfRangeException` when starting
Level 81. This was a **regression in the uncommitted Levels 81-99 candidate**,
not a change to previously accepted Levels 1-80. Its reported cause is fixed
and tested headlessly; manual verification remains PENDING. No interactive
game was launched.

At the start, branch `master` was at
`525d1e730c44fa5383e7af2f1fa32e53acfa557d`, tracking `origin/master`,
with an empty index and the uncommitted Levels 81-99 candidate in the
worktree. Pre-existing `.gitignore`, `.cursor/`, AI records, and test output
were preserved. No staging, commit, or push was performed.

## Cause and regression mechanism

The candidate added `UsesLevel81Through96RomWavePolicy` to the aggregate
`UsesLevel39Through64RomWavePolicy`. Consequently, normal production Egg
hatching passed displayed Levels 81-99 into
`Level39Through43WaveSelection.SelectOriginalType`. That selector immediately
called `MaximumPulsars`, whose range ended at Level 80, so Level 81 threw
before the first enemy could hatch. The exception's message incorrectly said
the range stopped at 64.

The same integration gap affected other range-dependent species limits,
ordinary supply, and the Tanker cargo vector. Correcting only the first Pulsar
lookup would have exposed subsequent exceptions. Two production Tanker
admission checks also fell back to the older two-Tanker maximum instead of
the candidate's three-Tanker maximum.

The candidate's prior 2,591-test suite passed because its new late-level tests
checked configuration, direct startup, and a synthetically completed Level 99
ledger, but did not advance ordinary production Eggs through hatching. A
successful build or configuration assertion does not exercise that path.
Before the fix, the new headless hatching test reproduced Neal's same
exception at Level 81; direct selector tests also failed at 81, 96, 97, 98,
and 99. A further focused test reproduced rejection of a third selected
Tanker by the second stale cap.

## Correction

- Extended shared supply, Pulsar, Fuseball, Spiker and Tanker limits and
  Tanker cargo-vector dispatch to displayed Levels 81-99 using the candidate
  policy values. Corrected the range messages.
- Used the existing late-cycle cargo vector, which is the same for the
  candidate's effective identities. Displayed 97/98/99 are accepted by the
  shared dispatch; their configured effective identities remain unchanged.
- Routed both selected-Tanker and live-Tanker admission checks to the
  candidate's maximum of three for the 81-99 policy. Earlier levels retain
  their existing branches and limits.
- Added fixed-seed production simulation for every displayed Level 81-99,
  advancing 1,200 ticks and requiring actual enemy hatching, Tanker admission
  and cargo release. Added species/cargo dispatch and third-Tanker
  reconstruction tests, including alias and Level 99 boundaries.

Changed for this correction:

- `src/Tempest.Game/Levels/Level39Through43WaveSelection.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level81Through99ProductionTests.cs`
- paired prompt and this report

These are changes on top of the existing uncommitted candidate; other
candidate and unrelated worktree changes were not part of this correction.

## Validation

- **PASS**: late-level focused tests, including real hatching and cargo:
  14/14.
- **PASS**: combined late-level, shared Levels 39-80 admission contracts and
  accepted campaign profile tests: 46/46. The profile test ran the immutable
  `lvl1-16` recording through all 32 checkpoints and final telemetry.
- **PASS**: full solution suite: 2,600/2,600.
- **PASS**: fresh non-incremental Release solution build, zero warnings and
  errors.
- **PASS**: `git diff --check`.

The initial focused failures were intentional pre-fix reproductions. One
intermediate reconstruction test failed due to a test setup attempting an
Egg-to-Egg transition; the setup was corrected before the final passes.
Tests use a bounded fixed seed; they do not prove every possible wave,
all later lifecycle paths, or arcade fidelity.

## Separate findings requiring follow-up

- **Candidate configuration versus production behavior:** the late-level
  configuration reports Tanker movement of 5.0 or 5.96875, but the
  production Tanker constructor path falls through to the development speed
  of 1.75 for this policy. The candidate report's configured-speed statement
  must not be read as verification of effective Tanker speed. This was not
  changed in the bounded crash correction.
- **Unresolved capacity contradiction:** the candidate policy and previous
  report say six physical slots, while the shared admission and cargo
  helpers used by these levels have a seven-slot constant. The counting
  semantics and effective envelope require independent investigation; this
  correction does not claim six-slot enforcement or resolve ROM equivalence.
- **Cargo re-entry:** the aggregate shared Fuseball factory precedes the
  65-80-specific factory, making that later branch unreachable where the
  aggregate policy is true. Its implications for accepted Levels 65-80 and
  the late candidate require separate investigation; no frozen behavior was
  changed here.

These findings are source-code observations, not new arcade observations.
The prior candidate's composition and speed fidelity remain unaccepted;
automated passing results do not resolve them.

## Manual handoff

Neal can recheck the original crash without any assistant-launched game:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 81 --invincible
```

Verify that ordinary enemies hatch and gameplay continues; also check 97,
98 and 99 as appropriate. Manual gameplay/fidelity acceptance is **PENDING**.
The candidate retains Level 99 terminal/repeating behavior and Level 100+
unsupported. The separate findings above need their own authorized follow-up.

TEMPEST-END-RUNTIME-ERROR

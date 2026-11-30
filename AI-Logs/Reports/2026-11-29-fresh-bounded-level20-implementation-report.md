# Fresh Bounded Level 20 Implementation Report

Date: 2026-11-29

Status: **PASS — stable for manual testing**

## Scope

Implemented a fresh displayed Level 20 production configuration from the
accepted Level 19 boundary using existing Levels 1-19 architecture.

## Starting state

- Branch: `master`
- HEAD before work: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Tracking: `origin/master`
- Pre-existing tracked modifications and untracked AI-Logs/development files
  were preserved.
- Protected recordings, ROM/reference material, TEMP content, and
  `TEMP/myNotes.md` were not modified.

## Removed lineage

No removed Level 20 source, tests, lifecycle policies, envelope mappers,
selectors, or candidate implementation assumptions were restored.

The implementation is fresh production/configuration/test code based on the
accepted generic actor and ledger architecture.

## Accepted architecture reused

- Production Egg/admission and Level 3 wave ledger
- Tanker and two-Flipper cargo ownership/release
- Spiker ascent, persistent Spike growth, retreat, firing, destruction, and
  reconstruction resolution
- Pulsar movement
- Shared enemy-shot capacity and holdoff paths
- Canonical tube and presentation dispatch
- Natural progression and terminal completion

## Level 20 configuration

Added `Level20WaveSelection` and `LevelConfiguration.Level20Production` with:

- Displayed level 20 / effective gameplay parameter level 20
- Ordinary supply 23
- Maximum physical enemy slots 7
- Tankers 1-1
- Spikers 1-2
- Pulsars 2-2
- Fuseballs 0-0
- Ordinary Flipper minimum 0 and selection disabled
- Two Flipper identities owned by Tanker cargo
- Starting Spike raw E0, mapped as lane state to 28.571428 C# height
- Shot holdoff raw 17 / 23 C# ticks
- Enemy-shot last slot 02 / 3 simultaneous shots
- Enemy-shot host movement retained at +3 depth units/tick
- Raw Flipper/Tanker speed A6 / 2.59375 C# speed
- Raw Spiker speed D0 / 1.5 C# host speed through `ActiveSpikerSpeedResolver`
- Raw Pulsar flip threshold 14 / 392.92035 C# threshold
- Medium Pulsar firing disabled
- Canonical Shape 4 geometry, row 3 in zero-based ROM catalog, cycle-1 palette

## Cargo result

Level 20 uses the accepted straight cargo release mapping for normal Tanker
cargo, while preserving two cargo identities outside ordinary supply.
The unresolved alternate shot-slot-specific ROM dispatcher remains excluded
from intended C# behavior as a non-blocking project translation, consistent
with the task boundary.

## Spiker result

Level 20 Spikers use the accepted shared actor and resolver, with 1.5 C#
movement derived through the existing resolver. Production-integrated tests
proved:

- Eligible Spiker admission
- Positive ascent
- Progressive persistent Spike growth
- Retraction and descent to reserve
- Spike and head remain below the rim
- Ordinary destruction/collision surfaces remain available
- Shared firing/capacity configuration

The generic Spiker retreat code now clamps at zero height, preventing a
retreating head from passing below the tube far end in one overshoot step.

## Stability decision

`FRESH LEVEL 20 IMPLEMENTATION STABLE FOR MANUAL TESTING`

Automated fundamentals and accepted regressions pass. Manual arcade-fidelity
acceptance remains pending.

## Validation

- Focused Level 20/direct-start smoke gate: PASS, 33 tests
- Levels 17-20, campaign profile, direct boundary, presentation: PASS, 127 tests
- Full solution suite: PASS, 2,128 tests
- Fresh non-incremental Release solution build: PASS, 0 warnings, 0 errors
- `git diff --check`: PASS

## Unresolved non-blocking translations

- Tanker alternate shot-slot cargo dispatch remains represented
  semantically through the accepted cargo architecture, not by literal
  player-shot-slot coupling.
- Enemy-shot +3 host-depth/tick remains the accepted existing C# translation
  of raw 66.
- The exact live random 23-identity tuple remains dynamic and non-static;
  this implementation does not invent a fixed tuple.

## Remaining manual acceptance

Manual acceptance is pending Neal's gameplay comparison.

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

```text
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

No interactive game was launched by the implementation.

## Git state

No staging, commit, or push was performed.

TEMPEST-END-FRESH-BOUNDED-LEVEL20-IMPLEMENTATION-COMPLETE

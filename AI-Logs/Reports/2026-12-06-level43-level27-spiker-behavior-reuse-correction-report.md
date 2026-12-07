# Level 43 Reuse Accepted Level 27 Spiker Production Behavior

**Status:** Automated validation PASS; manual acceptance pending.

## Executive summary

Level 43 now uses the accepted Level 27 Spiker production semantic of a
required minimum Spiker in the production required-species phase, while
retaining Level 43's maximum of one simultaneous Spiker. The existing shared
Spiker actor and Level 43 cargo, supply, presentation, speed, and progression
configuration remain unchanged.

The correction also reuses the established pending-supply Spiker retreat
restart behavior when an admitted Spiker reaches the reserve state.

## Manual evidence and acceptance status

- Neal manually retested the candidate after the missing-Spiker correction.
- A Spiker could appear, and the Tanker cargo runtime crash remained fixed.
- Levels 39-42 and the rest of Level 43 gameplay passed manual testing.
- The occasional occurrence was not intended and remains rejected.
- Neal decided: Level 43 must reuse accepted Level 27 Spiker production
  behavior/model.
- Levels 39-43 remain unaccepted candidates.
- Levels 1-38 remain accepted production.
- No interactive game or MAME was launched.

## Rejected behavior versus accepted behavior

The preceding Level 43 correction made Spiker reachability possible by adding
it as a generic available choice. That still allowed the 39-43 selector to
choose a different species while a minimum Level 27-style Spiker obligation
was unresolved.

Accepted Level 27 production semantics treat a required Spiker as member of
the required-species set before remaining random/available selection. Level 43
now uses that semantic with `MinimumSpikers(43) = 1` and
`MaximumSpikers(43) = 1`.

This does not force a permanent Spiker or guarantee every frame: it establishes
a required active-minimum admission obligation and preserves normal
destruction, reserve, re-entry, and physical-capacity behavior.

## Fail-first behavioral reproduction

A deterministic test was added to
`tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`.

Before the correction, the test showed the generic-choice distinction directly:
the Level 43 fresh selector could return Pulsar instead of required Spiker
under a deterministic choice that should resolve a minimum obligation. The
test was then refined to compare the accepted Level 27 minimum-one semantics
with Level 43 and to assert deterministic equivalent transitions at
spiker-active state zero.

The test also exercises real Level 43 Egg/admission, ledger commitment,
maximum-one second-Egg rejection, shared Spiker movement and projectile
relationships, retreat/re-entry, resolution, and Levels 39-42 controls.

## Exact semantic owner reused

The exact narrow owners reused are:

- `Level27WaveSelection.MinimumSpikers = 1`
- `Level27WaveSelection.SelectOriginalType` required-species-before-available
  construction
- `Level27WaveSelection.CanAdmitOriginalType` physical-capacity semantics
- the existing `Spiker` actor and `RestartForPendingSupply` lifecycle
- the existing `UpdateSpikers` pending-supply retreat restart path

Level 43 does not copy Level 27 supply, cargo, presentation, Flipper behavior,
Pulsar/Fuseball bounds, or level identity.

## Root cause

The 39-43 selector represented Spiker with `MinimumSpikers = 0` and included
Spiker only in the generic available-species list. This permitted the Level 43
wave to omit required-Spiker participation even though the accepted behavior
is to satisfy one required Spiker before generic species selection.

The original reachability correction proved that a Spiker could be admitted,
but it did not change generic-choice semantics into the accepted minimum-one
production obligation. Manual testing therefore remained occasional.

The recurrent Spiker retreat path also omitted the Levels 39-43 policy from
the existing pending-supply restart dispatch.

## Correction

Production changes:

- Added level-indexed `MinimumSpikers(displayedLevel)` to
  `Level39Through43WaveSelection`.
- Level 43 now adds Spiker to the required-species set while Levels 39-42
  retain minimum zero.
- Level 43 retains maximum one in selector, hatch, and capacity guards.
- Added Levels 39-43 to the existing pending-supply Spiker retreat restart
  branch in `UpdateSpikers`.

No shared Spiker actor behavior was changed.

## Maximum-one and recurrence

- Level 43 `MinimumSpikers = 1`.
- Level 43 `MaximumSpikers = 1`.
- The selector does not add Spiker to available choices after one is active.
- The hatch guard rejects a second active/capacity-ineligible Spiker.
- If an admitted Spiker reaches its retreat reserve state while generic
  pending supply remains, the existing lifecycle restarts it.
- Resolution permits a subsequent required-Spiker admission when the active
  count returns to zero.

## Shared actor preservation

The existing shared `Spiker` actor remains in use. No Level 43 actor,
movement class, projectile speed, firing cadence, or visual implementation
was created. Existing climb, growth, projectile, collision, destruction,
scoring, Spike, Super Zapper, and player-death/re-entry behavior remain
unchanged.

## Levels 39-42 controls

Levels 39-42 remain `MinimumSpikers = 0` and `MaximumSpikers = 0`.
Production selectors and real-production tests prove they cannot select,
allocate, hatch, reconstruct, or re-enter Spikers.

## Tanker cargo crash regression

The accepted capacity-aware Tanker cargo correction remains frozen.
Cargo vectors, capacity-aware dispatch, typed identity validation,
`NotAllocatedForPhysicalCapacity`, and Flipper/Pulsar/Fuseball lifecycle
paths were not modified for this correction.

The focused cargo suite passes 74/74, including the saturated Level 43
physical-capacity disposition.

## Source and test files changed

Production:

- `src/Tempest.Game/Levels/Level39Through43WaveSelection.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`

Tests:

- `tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level39Through43TankerCargoIdentityTests.cs`

Continuity:

- `AI-Logs/Prompts/2026-12-06-level43-level27-spiker-behavior-reuse-correction-prompt.md`
- this report

## Protected deterministic validation

- **PASS** — fail-first/targeted Level 43 production test.
- **PASS** — focused Levels 39-43 production suite: 8/8.
- **PASS** — Level 27 accepted production tests: 7/7.
- **PASS** — Tanker cargo identity suite: 74/74.
- **PASS** — accepted Campaign profile: 5/5.
- **PASS** — protected Level 17-origin playback: 2609/2609 with
  `RecordingCompleted`; final state and telemetry remained unchanged.
- **PASS** — complete solution suite: 2450 passed, 0 failed, 0 skipped.
- **PASS** — fresh clean non-incremental Release build: 0 warnings, 0 errors.
- **PASS** — `git diff --check`.
- No protected asset was regenerated or modified.

## Manual retest

Normal:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10
```

Observation:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10 --invincible
```

Neal should verify practical Level 27-like Spiker participation, never more
than one simultaneous Spiker, normal Spiker movement and Spike growth,
projectile lead, destruction and recurrence, death/re-entry, Super Zapper,
Tanker cargo continuity, Level 43 wave completion, terminal behavior, and
Levels 39-42 no-Spiker controls.

Manual acceptance remains pending.

## Worktree/index state

- Branch: `master`
- HEAD: `bcccb4efacff43b0be4ed750d4702220dcd8b2c7`
- Tracking: `origin/master`
- Index: empty
- Existing candidate, workspace-normalization, `.gitignore`, `.cursor/`,
  protected assets, and unrelated AI/local material remain preserved.
- No staging, commit, or push was performed or authorized.

**NOT COMMITTED / NOT PUSHED**

LEVEL 43 LEVEL 27 SPIKER BEHAVIOR REUSE READY FOR MANUAL RETEST

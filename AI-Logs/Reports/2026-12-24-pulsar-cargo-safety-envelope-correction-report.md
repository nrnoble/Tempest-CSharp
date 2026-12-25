# Pulsar Cargo Safety-Envelope Correction

## Status

**Candidate implementation complete. Automated seed/campaign validation passed.
Manual acceptance remains pending.**

- Prompt:
  [2026-12-24-pulsar-cargo-safety-envelope-correction-prompt.md](../Prompts/2026-12-24-pulsar-cargo-safety-envelope-correction-prompt.md)
- Authority:
  [2026-12-24-seed-224-level-88-avoidable-death-investigation-report.md](./2026-12-24-seed-224-level-88-avoidable-death-investigation-report.md)
- Starting branch/HEAD: `master` /
  `74381e745c9011a3d39567b91a55125b62b3fa32`.
- Starting upstream: `origin/master`.
- Classification: `DEVELOPMENT-ONLY` adaptive-controller correction.

## Root cause and change

The confirmed defect was the controller's defensive use of the exact
current-capacity cargo prediction. That prediction remained correct, but it
could omit a second latent Pulsar when another player shot freed capacity earlier
in the same production update.

The controller snapshot now keeps:

1. `CargoReleaseLanes`: the existing exact projection under current physical
   capacity.
2. `PotentialCargoReleaseLanes`: a separate defensive envelope derived from the
   Tanker's actual `LatentCargoCount`, species, and existing production geometry.

Potential-only lanes affect lane safety only when:

- a shot-driven Tanker release is imminent;
- another active player shot can expand release capacity in that update or a
  planned Tanker shot follows an existing shot;
- the relevant future pulse is destructive; and
- the existing release-height and Pulsar movement horizon makes the cargo
  dangerous.

Exact-capacity lanes retain their prior behavior. Potential cargo alone cannot
be treated as shot-clearable. Potential-only threats are routed through the
existing ordinary survival validation, maneuver cancellation, and Fire
preservation path rather than the immediate materialized-Pulsar defense branch.

No production cargo admission, identity accounting, release geometry, collision
order, RNG, or gameplay entity logic changed.

## Files changed for this milestone

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - Added the separate potential-cargo representation.
  - Populated it from actual latent cargo.
  - Integrated narrowly gated potential lanes into Pulsar last-resort and
    ordinary lane-safety calculations.
  - Preserved aggressive offense and Fire when the combined action survives.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - Added snapshot separation, dangerous Level 88-shaped maneuver cancellation,
    safe-route holding, non-imminent condition, and aggressive-offense coverage.
- `tests/Tempest.Game.Tests/Level36PulsarCargoLifecycleTests.cs`
  - Added production-path coverage proving same-update capacity expansion
    materializes both latent Pulsar cargo units.

Pre-existing unrelated tracked and untracked work was preserved.

## Validation

### Focused tests: PASS

- 50 focused adaptive cargo/Pulsar/survival/validated-action/proactive/maneuver/
  last-resort/Zapper/Fire tests passed.
- All 8 `Level36PulsarCargoLifecycleTests` passed.
- The new snapshot and Level 88 policy tests passed, including movement to a
  legal safe lane, Fire preservation, maneuver cancellation, and subsequent
  safe-lane holding.

One pre-existing active-worktree assertion was separately observed:
`Seed93ExecutesAndReevaluatesFirstValidatedMovement` expected Lane 7 but the
current active source selects Lane 9 at tick 102881. At the traced decision the
Tanker exact and potential lane sets were identical (`[6,8]`), so the mismatch is
not produced by a potential-only lane. The test was not rewritten.

### Seed 224 deterministic campaign: PASS

Command:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release --no-build -- --headless-test-player --test-player-seed 224 --level 1 --lives 3 --headless-timeout-seconds 300
```

Result:

- Outcome: `CompletedThroughTerminalLevel`
- Highest level: 99
- Simulation updates: 151401
- Deaths: 0
- Final lives: 69
- Controller exceptions: 0
- Simulated seconds: 2523.350
- Wall-clock elapsed: 81.672 seconds

The original Level 88 fatal decision no longer caused a death; the controller
continued through the bounded release window and completed the terminal
campaign.

### Small deterministic regression sample: PASS

All three natural Level 1 campaigns completed through Level 99 with zero deaths
and no controller exceptions:

| Seed | Updates | Highest level | Lives | Deaths | Elapsed |
|---:|---:|---:|---:|---:|---:|
| 1 | 151337 | 99 | 67 | 0 | 108.712 s |
| 85 | 151854 | 99 | 69 | 0 | 107.988 s |
| 93 | 150692 | 99 | 70 | 0 | 106.463 s |

### Build and whitespace: PASS

- Fresh non-incremental Release build: 0 warnings, 0 errors.
- `git diff --check`: passed (only pre-existing line-ending warnings for existing
  tracked documents).
- Production gameplay files were unchanged by this milestone.
- No staging, commit, or push occurred.

## Remaining limitations and risks

- The potential envelope is deliberately conservative only when the existing
  snapshot contains a compatible multi-shot release opportunity and a
  destructive pulse. It does not forecast exact collision insertion order.
- The seed 224 correction remains a candidate until Neal manually accepts
  perceived gameplay behavior.
- The separate seed-93 historical tick assertion remains inconsistent with the
  active worktree and was not modified.

## Manual handoff

Do not modify the repository or launch the interactive game from Copilot. Neal
may run:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release -- --visible-test-player --test-player-seed 224 --level 1 --lives 3
```

**MANUAL ACCEPTANCE: PENDING.**

No Git closeout was performed. Levels 1-99 remain the accepted production range;
Level 99 is terminal and Level 100+ remains unsupported.

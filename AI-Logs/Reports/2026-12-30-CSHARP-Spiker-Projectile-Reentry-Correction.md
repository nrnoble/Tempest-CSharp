# C# Spiker Projectile and Lane Reentry Correction

Date: 2026-12-30

## Disposition

**PASS - automated candidate implementation.** Both requested defects were
independently reproduced and corrected. Manual gameplay acceptance remains
**PENDING**.

Completion token: `TEMPEST-END-CSHARP-SPIKER-PROJECTILE-REENTRY`

## Starting state

- Repository: `C:\Users\nrnob\source\repos\Tempest`
- Branch/tracking: `master` / `origin/master`
- HEAD: `baf1d3d41e90c03fd23f7d54ab8ce9e5caf68b36`
- Head subject: `Document Fuseball rim-retreat closeout`
- The index had no staged changes.
- Pre-existing tracked work: `tests/Tempest.Game.Tests/AttractModeTests.cs`
- Substantial unrelated untracked `.cursor/`, AI-Logs, `TEMP`/local, and test
  result material was preserved.

## Reproduction and root causes

### A. Spiker projectiles

The production Spiker firing governor created a projectile at the firing
Spiker's current lane and post-update height, and projectile ownership was
recorded through the existing actor telemetry. Existing projectiles remain
independent after their firing Spiker is destroyed. The reported bottom-lane
shots therefore can be legitimate projectiles fired earlier during a low
retreat, including after the actor disappears; that lifecycle did not require
a creation suppression.

The demonstrated speed defect was independent of origin. Spiker shots used the
shared level projectile rate, normally 3 host units/update. Production Spiker
speeds on affected fallback levels can range above 3, while Level 17 uses
exactly 3. This produced slower, equal, or faster relative projectile travel
depending on the firing actor's configured speed. The old growth-retreat shot
path had the same rate issue.

Existing bullets advance before Spiker movement. Newly created bullets first
move on the following active update. No spawning-position defect was found.

### B. Spiker lane reentry

Affected live Spikers returned to `ReturnedToReserve` and pending-supply
branches called `RestartForPendingSupply()`, which changed lifecycle state but
retained `EdgeIndex`. No random lane call occurred. This affected the
Level 7/10, Level 9, Level 11-14/16, and Level 20-27 live-reentry paths.

Levels 30 and later did not use the corrected affected branches in the same
way. Their production routes and the accepted Level 39+ unselected-lane cycle
were preserved. The existing policy does not prohibit Level 43 from visiting
the full lane cycle under its separate accepted rule.

## Implementation

- `Spiker.ResolveProjectileMovementSpeed` keeps an already-faster configured
  level projectile rate unchanged. When that rate is equal to or below the
  firing Spiker, it assigns the Spiker speed plus a one-host-unit
  `PROJECT TRANSLATION` lead.
- The speed rule is used by both production firing-governor shots and
  growth-retreat shots. Other enemy species retain their configured projectile
  rates.
- `RestartForPendingSupplyAtRandomLane` performs one inclusive random lane
  draw, permits same-lane selection, validates the selector result, and
  restarts the live identity in `Building`.
- Every affected pending-supply branch now uses the random-lane restart.
- The accepted Level 39+ `RestartForPendingSupplyAtNextUnselectedLane` path is
  unchanged.
- No Spike growth, height, shortening, collision, scoring, completion, firing
  cadence, Flipper, Fuseball, Tanker, audio, rendering, or level-configuration
  logic was changed.

## Changed files

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/SpikerProjectileReentryCorrectionTests.cs`
- `tests/Tempest.Game.Tests/Level7SpikerFiringTests.cs`
- `tests/Tempest.Game.Tests/SimulationTests.cs`
- AI-Log prompt/report pair

The pre-existing `AttractModeTests.cs` modification remains unrelated and was
not changed.

## Independent expected behavior and coverage

The focused tests independently assert:

- projectile lane and height equal the firing Spiker's production state;
- actor/projectile telemetry names the same owner and origin;
- projectile movement is strictly greater than the firing Spiker speed for
  affected Levels 4-6, 8, 11-14, 16, and 17;
- already-faster Level 7, 9, 10, 20, and 21 rates remain unchanged;
- the legacy growth-retreat creation path uses the same speed/origin rule;
- a projectile survives production Spiker destruction;
- each affected live reentry makes exactly one lane draw on Levels 7, 9-14,
  16, and 20-27;
- same-lane and different-lane random outcomes are both permitted;
- ten successive fixed-seed reentries are deterministic;
- existing accepted Level 39+ lane-cycle behavior remains covered.

## Validation

The pre-fix focused regression reproduced the defects: affected projectile
comparisons were equal/slower, and affected reentry paths made no additional
lane draw.

PASS:

- Final focused correction class: 49 passed, 0 failed.
- Directly affected firing/reentry suites: 43 passed, 0 failed.
- Shared Spiker/Spike, firing governor, Level 39-48, Flipper interior rotation,
  Fuseball invincibility/terminal movement, and Tanker cargo/projetile
  regressions: 434 passed, 0 failed.
- Levels 30-38 comparison suites: 51 passed, 0 failed.
- Fresh non-incremental Debug solution build: 0 warnings, 0 errors.
- `git diff --check`: PASS.

An initial broader scoped probe also exposed two Level 4 Spike exit
floating-point expectations
(`SpikeExitShotsHitOnlyPersistentSpikesAndCanPreventExitCollision` and
`SpikeExitClearsShortSpikeBeforeContactWhileFireIsHeld`). They are outside the
changed projectile/reentry paths and were left unresolved under the task's
unrelated-failure exclusion. The final shared run excluded
`Level4CandidateTests`. A full solution suite was not run because the prompt
explicitly warned of unrelated prior failures and no concrete new regression
implicated that suite.

No command was canceled, timed out, or blocked. The initial test-only compile
failed until the missing telemetry namespace was added; the final validation
above completed successfully.

## Manual acceptance

Manual acceptance: **PENDING**. Copilot did not launch interactive gameplay.

Use these PowerShell commands from the repository root:

```powershell
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 4
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 9
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 20
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 43
```

Manual checklist:

1. Levels 4 and 17: Spiker shots pull ahead of their firing Spiker; they do
   not appear slower or equal during ascent.
2. Confirm each observed shot begins on the firing Spiker's lane and current
   depth. A shot can remain visible after that Spiker is destroyed or retreats
   out of sight.
3. Levels 9 and 20: allow a surviving Spiker to descend to the bottom and
   climb again. The next lane must reflect a fresh random selection.
4. Repeated same-lane selection can be legitimate. Do not require alternation;
   acceptance is the fresh draw, which is already established by deterministic
   automated tests.
5. Level 43: compare the accepted no-repeat lane-cycle behavior and confirm it
   was not regressed.
6. Verify normal Spike growth, shortening/destruction, scoring, and wave
   completion continue to behave normally.

## Git closeout state

No staging, commit, or push was performed or authorized. Final verification
showed:

- branch `master`, tracking `origin/master`;
- HEAD unchanged at `baf1d3d41e90c03fd23f7d54ab8ce9e5caf68b36`;
- index clean;
- tracked task modifications in `Spiker.cs`, `TempestGame.cs`,
  `Level7SpikerFiringTests.cs`, and `SimulationTests.cs`;
- the pre-existing tracked `AttractModeTests.cs` modification unchanged;
- the task prompt, this report, and the new correction test file untracked;
- all other unrelated untracked material preserved.

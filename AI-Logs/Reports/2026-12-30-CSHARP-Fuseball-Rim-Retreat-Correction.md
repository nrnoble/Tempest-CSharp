# C# Fuseball Rim-Retreat Correction

Disposition: **PARTIAL** — the defect is reproduced, root-caused, corrected, and
passes focused validation; the bounded full-suite run was canceled after
unrelated failures and is not a suite pass. Manual acceptance is **PENDING**.

## Starting state and scope

- Branch: `master`
- HEAD: `b7cf3e5479781a110ef9816fa9360e7d9cc0b420`
- Upstream: `origin/master`
- Starting tracked worktree: modified
  `tests/Tempest.Game.Tests/AttractModeTests.cs` (preserved)
- Numerous unrelated untracked AI logs, `.cursor/`, `Tempest MAME MCP
  Proof-of-Concept Plan.md`, and `tests/Tempest.Game.Tests/TestResults/` were
  present and preserved.
- Correction/implementation scope only. No staging, commit, or push.
- Levels 1-99 remain accepted; Level 99 remains terminal; Level 100+ remains
  unsupported.
- The Flipper interior-rotation correction and all excluded subsystems were not
  modified.

## Reproduction and root cause

The production simulation path was reproduced deterministically with a
stationary Blaster, no player movement or firing, a production Fuseball at the
rim in the Blaster's lane, and equivalent invincibility-off/on cases.

Before correction:

1. `Fuseball.HitsPlayer` detected a valid rim/lane contact.
2. `CheckFuseballsAgainstPlayer` called `Fuseball.BeginPlayerKill`, changing the
   actor to `FuseballState.KillingPlayer`.
3. `KillPlayerFrom` then rejected the death because `--invincible` was active.
4. Gameplay remained `Playing`, but `Fuseball.Update` had only the
   `KillingPlayer` behavior (`W = 3`), so the actor could no longer resume rim
   movement or descend.

The same failing production path was proved at Levels 11 and 22. It is a shared
lifecycle-order defect, not a level-geometry or level-parameter difference.

Invincibility conclusion: **C — invincibility interacts with collision
lifecycle ordering**. It does not intentionally define enemy movement, and it
is not merely exposing an otherwise independent indefinite retreat timer. A
collision transition was committed before the global invincibility gate rejected
the death lifecycle.

With invincibility disabled, the accepted collision path still enters
`PlayerDying` and uses `KillingPlayer`, followed by existing reconstruction.

## Production correction

`TempestGame.CheckFuseballsAgainstPlayer` now calls `BeginPlayerKill` only after
`KillPlayerFrom` accepts the fatal collision.

- Normal collision behavior is unchanged.
- Invincibility leaves the Fuseball in ordinary lateral/rim state.
- No movement speed, cadence, timer, level configuration, retreat timeout,
  identity, completion, audio, rendering, or Flipper behavior was changed.
- A concise comment records why the order matters.

## Focused regression expectations and results

Added production-path contracts in
`tests/Tempest.Game.Tests/FuseballTerminalMovementTests.cs`:

- Level 11, normal collision: `KillingPlayer` and `PlayerDying`.
- Level 11, invincible collision: `Lateral` and `Playing`.
- Level 22, normal collision: `KillingPlayer` and `PlayerDying`.
- Level 22, invincible collision: `Lateral` and `Playing`.
- Invincible Level 11 contact remains eligible to transition to `Descending`
  and then move below rim height.

Validation:

- Reproduction before correction: focused class **FAIL**, 3 failures and 21
  passes; both Level 11 and Level 22 invincible rows failed with
  `Expected: Lateral, Actual: KillingPlayer`.
- Focused Fuseball class after correction: **PASS**, 24/24.
- Affected Fuseball, collision, audio, death/reconstruction, Levels 11/22, and
  accepted Flipper interior-rotation gate: **PASS**, 85/85.
- Debug solution build: **PASS**, 0 warnings, 0 errors.
- Fresh non-incremental Release rebuild: **PASS**, 0 warnings, 0 errors.
- `git diff --check`: **PASS**.

## Full-suite attempt

The bounded full Debug solution test command was started once:

`dotnet test .\TempestCSharp.slnx -c Debug --no-build --nologo --verbosity minimal`

Outcome: **CANCELED / PARTIAL**. It had reported seven unrelated failures by
approximately 7 minutes:

- `BonusLifeTests.BonusLivesComposesWithExistingStartupAndRecordingOptions`
- Two `Level4CandidateTests` Spike-exit numeric assertions
- Four `SimulationTests` exit/projection assertions

No further output or completion occurred during the next three minutes, so the
run was stopped under the stall self-stop rule. The result is not a full-suite
pass. The affected Fuseball gate remained independently green.

## Remaining uncertainty and unrelated findings

- Arcade visual timing of Fuseball rim retreat was not established or changed.
- The existing project translation for ordinary Fuseball movement remains in
  force.
- Level 22 shares the corrected collision path; no higher-level exemption was
  found.
- The seven full-suite failures are outside this correction and were not
  modified. The pre-existing `AttractModeTests.cs` edit remains untouched.

## Manual acceptance handoff

Use the verified Release build and `--invincible` (the supported option is not
`--invincibility`).

Invincible reproduction:

```powershell
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --start-level 11 --lives 10 --invincible
```

Normal collision comparison:

```powershell
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --start-level 11 --lives 10
```

Procedure:

1. Start Level 11 and do not move or fire for up to 90 seconds.
2. In the invincible run, locate a Fuseball entering the Blaster's rim lane.
   It must not latch at the center of the rim; after its rim/lane movement it
   should continue into descent.
3. In the normal run, same-lane rim contact may correctly kill the Blaster and
   reconstruct the wave; that is not evidence of failed retreat.
4. Optionally compare Level 22 by replacing `11` with `22`.

Expected automated facts: invincibility no longer commits `KillingPlayer`, and a
deterministic production Fuseball descends. Still requiring Neal's observation:
perceived rim travel, retreat timing, and playability.

Manual acceptance status: **PENDING**.

## Final repository disposition

Task changes are limited to:

- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/FuseballTerminalMovementTests.cs`
- `AI-Logs/Prompts/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Correction.md`
- `AI-Logs/Reports/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Correction.md`

The unrelated starting modifications and untracked material remain present.
No file was staged, no commit was created, and nothing was pushed.

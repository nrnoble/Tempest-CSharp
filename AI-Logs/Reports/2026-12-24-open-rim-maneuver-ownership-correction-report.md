# Open-Rim Maneuver Ownership Correction

## Summary

- Status: **CANDIDATE IMPLEMENTATION COMPLETE; AUTOMATED VALIDATION PASS**.
- Task class: narrowly scoped adaptive-controller lifecycle correction.
- Scope preserved: no production gameplay, enemy behavior, collision, firing,
  RNG, recording format, MAME, ROM, or reference edits.
- Starting baseline: `master` at
  `74381e745c9011a3d39567b91a55125b62b3fa32`, with the existing tracked and
  untracked worktree contents preserved.
- No files were staged. No commit or push was performed.

## Confirmed defect and correction

The investigation's stale-route diagnosis was confirmed. An active open-rim
defense route could survive a rim-Flipper offensive movement and later request
a non-adjacent lane after offense ended.

The controller now executes both new and continued rim-Flipper offensive
maneuvers through one narrow helper. After the offensive maneuver produces an
actual movement input, the helper cancels
`ActiveOpenRimDefenseManeuver`. Fire-only or non-movement offensive decisions
do not trigger this cancellation.

This ordering preserves:

- offensive maneuver selection and priority;
- offensive route continuation and firing;
- valid defense continuation when no takeover occurs;
- route construction, indices, completion, and endpoint behavior;
- the existing `MoveOneLaneTo` adjacency exception.

The validated ordinary-action and proactive escape-window override path
already clears displaced maneuver and open-rim defense ownership before
constructing the replacement input, so no additional lifecycle change was
required there.

## Changed files

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - shared new/continued rim-offense execution helper;
  - movement-only cancellation of displaced open-rim defense ownership.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - synthetic active-defense to rim-offense takeover test;
  - exact seed-220 ticks 133525-133529 regression contract.
- `AI-Logs/Prompts/2026-12-24-open-rim-maneuver-ownership-correction-prompt.md`
- `AI-Logs/Reports/2026-12-24-open-rim-maneuver-ownership-correction-report.md`

## Focused automated validation

Result: **PASS**.

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-build --filter "FullyQualifiedName~OpenRim|FullyQualifiedName~RimOffense|FullyQualifiedName~Seed220RimOffense|FullyQualifiedName~CompleteRoute|FullyQualifiedName~RoutePlanningUsesACompleteFutureSafeRoute|FullyQualifiedName~ValidatedOrdinary|FullyQualifiedName~ProactiveEscape|FullyQualifiedName~SuperZapper|FullyQualifiedName~BoundedHeadlessMode|FullyQualifiedName~HeadlessMode" --verbosity minimal
```

Result: 103 passed, 0 failed, 0 skipped, 47 seconds.

The synthetic test verifies active defense construction, new offensive
takeover, continued legal offense movement, offense firing, completion, and no
later route revival.

The seed-220 test verifies the original decision sequence:

- tick 133525: defense route `[9,8,7]`, index 1, movement 10 -> 9;
- tick 133526: rim offense takes movement ownership 9 -> 10 and defense is null;
- tick 133527: offense continues 10 -> 11;
- tick 133528: offense fires from lane 11;
- tick 133529: no stale defense resumes and no exception occurs.

## Seed 220 campaign

Command:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-test-player --test-player-seed 220 --lives 3 --headless-timeout-seconds 300
```

Result: **PASS**

```text
HEADLESS-ADAPTIVE-CAMPAIGN seed=220 start=1 outcome=CompletedThroughTerminalLevel ticks=148353 simulatedSeconds=2472.55 elapsed=65.642s level=99 highestLevel=99 score=1313771 lives=68 deaths=0
```

The natural campaign passed the former exception at tick 133529, exceeded Level
96, and completed through the current terminal Level 99 without controller
exceptions.

## Small regression sample

Representative previously exercised seeds also completed cleanly:

- Seed 85: `CompletedThroughTerminalLevel`, 151,854 ticks, highest Level 99,
  69 lives, 0 deaths, 71.875 seconds.
- Seed 93: `CompletedThroughTerminalLevel`, 151,845 ticks, highest Level 99,
  70 lives, 0 deaths, 70.769 seconds.

No controller exception occurred in either run.

## Build and repository checks

Fresh non-incremental Release build: **PASS**

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --verbosity minimal
```

- 0 warnings.
- 0 errors.
- 2.92 seconds.

`git diff --check`: **PASS** with no whitespace errors. Git emitted only existing
line-ending conversion warnings for unrelated documents.

The pre-existing dirty tracked and untracked state remained present. No
unrelated files were reset, cleaned, stashed, deleted, staged, committed, or
pushed.

## Manual handoff

Verified PowerShell command:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 220
```

The interactive game was not launched.

**MANUAL ACCEPTANCE: PENDING for the maneuver-ownership correction.**

The previously accepted aggressive controller strategy remains unchanged.
Automated validation establishes the lifecycle correction and bounded
integrated behavior; it does not establish final perceptual gameplay
acceptance.

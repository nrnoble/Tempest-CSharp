# Level 200 Erroneous Rim-Height Pulsar Eligibility Correction

## Executive summary

Corrected the Level-200-only Pulsar lane eligibility predicate that incorrectly required
`pulsar.Height >= Level.Depth`. The predicate now uses the shared strict height threshold
`Pulsar.IsLanePulsing(pulsar.Height, destructiveActive)` and remains exclusive of
ambiguous lateral-transition and terminal states.

The below-rim live destructive-frame capture is successful and the safe frame provides
a direct A/B comparison. Manual acceptance remains pending.

## Starting state and scope

- Task class: SMALL LEVEL-200-ONLY BUGFIX
- Commit, push, and staging: NOT performed
- Frozen scope: Levels 1-99 unchanged
- Production Level 17 unchanged
- White/green alternation not restored
- Transient color fading not implemented

## Conceptual correction

Neal corrected the interpretation of "fully landed on the lane": it means completion of
lateral transition and definite lane ownership, not outer-rim arrival. Neal also manually
confirmed that the current C# implementation activates the lane presentation when a
Pulsar reaches the rim and that below-rim Pulsars were missing the unsafe presentation.

## Pre-fix predicate

The exact pre-fix Level-200 predicate was:

```csharp
destructiveActive &&
pulsar.Height >= Level.Depth &&
pulsar.State is PulsarState.Climbing or PulsarState.Descending or
    PulsarState.RimPause;
```

Pre-fix reproduction at height 17, Climbing, one edge, and destructive pulse active showed:

- `Pulsar.IsLanePulsing(17, true)` = true
- `PulsarPresentationPolicy.IsSettledLaneEligible(...)` = false
- First false component: `pulsar.Height >= Level.Depth`

The reproduction passed before the production correction, demonstrating the defect.

## Pulsar state-machine interpretation

Actual state transitions establish these lane-ownership meanings:

- `Climbing`: single definite lane; eligible below rim or at rim.
- `Descending`: single definite lane; eligible below rim or at rim.
- `RimPause`: completed/settled rim pause; definite lane ownership; eligible.
- `LanePause`: paused immediately before lateral movement; ambiguous transition state;
  ineligible.
- `Flipping`: actual lateral pivot transition; ineligible.
- `FlippingWithoutClimb`: actual lateral pivot transition; ineligible.
- `Terminal`: noninteractive terminal state; ineligible.

The correction therefore reuses `Pulsar.IsLanePulsing` for the strict `height > 16`
foundation and permits only the definite states `Climbing`, `Descending`, and `RimPause`.

## Minimal source correction

Changed [PulsarPresentationPolicy.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs)
only. The erroneous `pulsar.Height >= Level.Depth` gate was removed and replaced by
`Pulsar.IsLanePulsing(pulsar.Height, destructiveActive)`.

## Focused tests

Added or updated coverage in
[Level200PulsarDiagnosticTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs)
for:

- Below-rim Climbing eligibility
- Strict height threshold at 16, 16.001, 17, 100, and rim height
- Descending eligibility below rim
- Completed-flip `RimPause` eligibility
- `LanePause`, `Flipping`, `FlippingWithoutClimb`, and `Terminal` exclusion
- Destructive/safe lane rendering primitives
- Pre-fix reproduction

Validation result: the focused Level-200 diagnostic class passed 40 tests.

## Live UI validation

Fresh non-incremental Release build succeeded with 0 warnings and 0 errors.

Destructive capture:

- Command family: `dotnet run --configuration Release --project src/Tempest.Game -- ...`
- Simulation tick: 116
- `Pulsing=True`
- `pulsePhase=63`
- Cycle: 72 updates
- Safe interval: 56 updates
- Hazard interval: 16 updates
- Captured Climbing Pulsars:
  - edge 2, height 39
  - edge 2, height 35
- Both are below `Level.Depth` (224) and above 16.
- A LanePause Pulsar at edge 14 remained excluded.
- Screenshot:
  [live-level-200-tick-000116-001.png](/C:/Users/nrnob/source/repos/Tempest/UserData/Screenshots/live-level-200-tick-000116-001.png)
- SHA256: `582E71AC159C40E86EFBF0136D58532FA808CF57C0ECF0252F2F0C930F786E3B`

Safe capture:

- Simulation tick: 300
- `Pulsing=False`
- Screenshot:
  [live-level-200-tick-000300-001.png](/C:/Users/nrnob/source/repos/Tempest/UserData/Screenshots/live-level-200-tick-000300-001.png)
- SHA256: `21F8805D3C848A7904E3C3F51CA0447B558897C72CC624257B935BABC4CB22E6`

Objective pixel comparison:

- Destructive frame: 755 near-white pixels
- Safe frame: 0 near-white pixels
- Destructive lower-center frame: 713 near-white pixels
- Safe lower-center frame: 0 near-white pixels
- Differing pixels: 1763

VSC visually inspected the destructive capture and confirmed visible white presentation
in the occupied lower-lane region, with unrelated lanes retaining ordinary red
presentation. The existing resolved-primitive contract confirms the occupied lane's
two longitudinal boundaries become solid white and its near/top outer-rim connector
is hidden. The safe capture restores ordinary presentation and showed no near-white
pixels.

## Level 17 protection

Level 17 production source was not changed. Its focused production test class passed:
18 tests.

## Recording and playback

Recording/playback focused test coverage passed: 109 tests. The Level-200 diagnostic
round-trip smoke remains part of the focused diagnostic class and passed. Visible
playback uses the corrected eligibility predicate because it consumes the shared
Pulsar presentation policy.

No recording schema changes were made.

## Runtime smoke

The Level-200 diagnostic class passed 40 tests, including:

- Shared destructive cycle
- Below-rim eligibility
- Mid-flip exclusion
- Lane presentation primitives
- Round-trip recording smoke
- Pulsar-only identity and reconstruction coverage

## Broader validation

- Focused Level-200 diagnostic suite: PASS, 40/40
- Level-17 production suite: PASS, 18/18
- Recording/playback suite: PASS, 109/109
- Full solution suite: PASS, 2654/2654
- Fresh Release build: PASS
- `git diff --check`: PASS

## Files changed

- [PulsarPresentationPolicy.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs)
- [Level200PulsarDiagnosticTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs)
- This prompt:
  [2026-12-09-level200-remove-erroneous-rim-height-pulsar-eligibility-prompt.md](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Prompts/2026-12-09-level200-remove-erroneous-rim-height-pulsar-eligibility-prompt.md)

## Manual handoff

Manual acceptance: PENDING

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Neal is asked to confirm:

1. Below-rim settled Pulsars visibly mark their lanes white during the destructive pulse.
2. The near/top rim connector disappears for those lanes.
3. Safe state restores ordinary rails.
4. Mid-flip Pulsars remain non-destructive.
5. Timing, deformation, and audio still look correct.

White/green restoration remains deferred. No staging, commit, or push was performed.

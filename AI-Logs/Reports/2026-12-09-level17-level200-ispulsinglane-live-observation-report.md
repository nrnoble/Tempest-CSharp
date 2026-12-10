# Level 17 vs. Level 200 IsPulsingLane Live-UI Observation

## Executive summary

**Classification: D. Level 17 TRUE does not visibly show the known-good presentation.**

The current real Raylib executable was built in Release and exact-tick capture succeeded.
At natural live tick 76, Level 17 satisfies `PulsingLane` with one climbing Pulsar at
edge 13 and height 21 while `Pulsing=true`. Tick 75 had no shared predicate match,
and tick 77 remained TRUE. The tick 76 PNG is present and non-empty, but the objective
inspection did not clearly show the required known-good Level 17 result:

- destructive/pulse-colored longitudinal boundaries for the affected lane;
- suppression of the affected near/top rim connector.

Because the Level 17 validation frame did not visibly establish the known-good
presentation, the required stop condition was applied. Level 200 was not searched or
captured, and no gameplay or rendering correction was made.

## Starting state

- Branch: `master`
- Tracking: `master...origin/master`
- Starting worktree already contained substantial tracked and untracked changes.
- The task did not stage, commit, push, reset, clean, stash, or overwrite repository work.

## Exact current predicate

The shared predicate is the strict-height and global-pulse check:

`Pulsar.IsLanePulsing(height, pulsing) => height > 16 && pulsing`

The renderer's private lane predicate for edge `E` is:

`game.Pulsars.Any(pulsar => pulsar.EdgeIndex == E && height > 16 && game.Pulsing && [Level 200 settled gate])`

For development-only Level 200, the additional gate is:

`PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, pulsing) =>
 destructiveActive &&
 pulsar.Height >= Level.Depth &&
 pulsar.State is Climbing or Descending or RimPause`

For Level 17, no extra settled gate is applied.

Relevant source:

- `src/Tempest.Game/Gameplay/Pulsar.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs`

## Level 17 first TRUE observation

A fixed-step seed 1981 session-only harness found the same boundary in the real
`TempestGame` fixed-step simulation:

- Level 17 shared predicate TRUE at tick 76.
- Tick 75 was FALSE.

The live Raylib executable then produced exact captures at ticks 75, 76, and 77.

### Tick 75

- Tick: 75
- Displayed level: 17
- Effective presentation level: 17
- `Pulsing`: true
- Pulse phase: 75
- Cycle updates: 181
- Safe updates: 142
- Hazard updates: 39
- Pulsar 1: edge 0, height 9, state Climbing
- Pulsar 2: edge 6, height 3, state Climbing
- Height > 16: false
- Global pulsing: true
- Any lane `IsPulsingLane`: false

Screenshot:

- `UserData/Screenshots/live-level-17-tick-000075-001.png`
- SHA-256: `D85884457BD3ECE0A2805B3D55D70C47438CC669EC34AAF37FFBE57526D29292`

### Tick 76, first confirmed live TRUE

- Tick: 76
- Displayed level: 17
- Effective presentation level: 17
- `Pulsing`: true
- Pulse phase: 76
- Cycle updates: 181
- Safe updates: 142
- Hazard updates: 39
- Pulsar 1: edge 13, height 21, state Climbing
- Height > 16: true
- Global pulsing: true
- Lane/edge match: true
- Level 200 settled gate: not applicable
- Any lane `IsPulsingLane`: true

Screenshot:

- `UserData/Screenshots/live-level-17-tick-000076-001.png`
- SHA-256: `8D9D0C804361241038ACABB1FD36A88501E41F05FBEBCBA60C1AFD6766B6BDE7`

Objective screenshot result:

- The PNG exists, is non-empty, and contains the normal Level 17 tube and actors.
- The screenshot does not visibly establish the two destructive longitudinal lane
  boundaries in the affected lane or clear suppression of the near/top rim connector.
- It is therefore not a successful validation of the known-good Level 17 presentation.

### Tick 77

- Tick: 77
- Displayed level: 17
- Effective presentation level: 17
- `Pulsing`: true
- Pulse phase: 77
- Pulsar: edge 10, height 27, state Climbing
- Height > 16: true
- Global pulsing: true
- Lane/edge match: true
- Any lane `IsPulsingLane`: true

Screenshot:

- `UserData/Screenshots/live-level-17-tick-000077-001.png`
- SHA-256: `A46E8EA59EC20F5354272233368FADAE023C5D49231D7FB0A0CFD2B89F989FB2`

## Level 200 result

No Level 200 TRUE search or capture was performed. The task required stopping when
the known-good Level 17 result was not visibly confirmed.

The seed 1981 fixed-step harness found a separate Level 200 settled TRUE candidate at
tick 631, but this was investigation-only harness evidence and was not used to claim
live Level 200 behavior after the Level 17 stop condition.

## Exact divergence

The first divergence is in the observation evidence:

- Tick 75: the shared height component is false.
- Tick 76: the shared height component, global pulse, and edge match become true.
- The resulting Raylib frame does not objectively show the required known-good pulse
  boundary replacement and rim-connector suppression.

No specific source/rendering defect is claimed beyond the observation pipeline failing
to validate the known-good frame.

## Evidence-supported next correction recommendation

Fix or explain the observation method before making a rendering correction. A narrower
next step should identify a clearly visible destructive Level 17 frame and establish
that it reaches the exact final framebuffer before Level 200 is compared.

## Validation

- Fresh Release build: PASS, 0 warnings and 0 errors.
- Launched executable: `src\Tempest.Game\bin\Release\net9.0\Tempest.Game.exe`
- Launch identity: current repository Release output.
- Live Level 17 exact-tick captures: PASS.
- PNG 75, 76, and 77: PASS, non-empty.
- Visual inspection: completed; Level 17 known-good result not confirmed.
- Raylib process cleanup: PASS; no `Tempest.Game` process remained.
- `git diff --check`: PASS.
- No gameplay recording overwritten.
- No gameplay/rendering correction.
- No staging, commit, or push.

## Instrumentation and artifacts

- Existing `--capture-live-at-tick <N>` seam was used.
- No repository source was instrumented or changed for this run.
- A session-only seed 1981 fixed-step harness was created outside the repository.
- Generated captures:
  - `UserData/Screenshots/live-level-17-tick-000075-001.png`
  - `UserData/Screenshots/live-level-17-tick-000076-001.png`
  - `UserData/Screenshots/live-level-17-tick-000077-001.png`

## Final worktree disposition

The substantial tracked/untracked work present at task start remains present.
The only required AI-Log repository artifacts are the paired prompt and this report.
No source, test, rendering, gameplay, recording, or protected asset change was made
by this investigation.

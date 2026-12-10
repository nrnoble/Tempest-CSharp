# Level 200 Pulsar Safe-Cycle-Boundary Admission Gate Report

Date: 2026-12-09

## Executive summary

PASS - New Level 200 Pulsars now materialize only at the destructive-pulse to safe-cycle transition derived from the existing shared fixed-step pulse state. A ready Egg remains ready and its ledger identity remains unresolved until the next eligible safe-cycle boundary.

## Exact requested rule

Neal's rule is implemented as a PROJECT TRANSLATION: a new Level 200 Pulsar may enter only when `Pulsing` ends on the transition to cycle phase 0. It may not enter during hazard, mid-safe, or final-safe updates. Ready obligations wait until a future safe boundary.

The first Pulsar can enter during the initial no-Pulsar safe-cycle initialization. It receives phase 0 followed by the complete configured safe interval before the first hazard.

## Pre-fix reproduction

A deterministic test prepared an existing Level 200 Pulsar, made an existing Egg ReadyToHatch, set phase 10 in the safe interval, and advanced one update.

- Before the fix: Pulsar count increased from 1 to 2 during mid-safe.
- Red result: `MidSafeReadyPulsarWaitsForNextSafeCycleBoundary` failed with expected 1, actual 2.
- The same test now passes and verifies that the Egg and ledger identity remain unchanged until the next boundary.

## Safe-cycle semantic event

`TempestGame.Level200SafeCycleStartsNow` represents the exact admission event. It is set only in the Level 200 pulse-clock path:
- no-actor initial initialization establishes the initial safe cycle;
- a hazard-to-safe transition occurs when the previous update was pulsating and the incremented phase has left hazard state;
- it is reset at every `RunOneStep`.

No wall-clock, rendering, audio, random timing, or Pulsar-local timer is used.

## Fixed-step ordering

The existing fixed-step order remains:
1. AdvancePulseClock sets the new phase and destructive/safe state.
2. Player and shot updates run.
3. Egg update and ordinary hatching run.
4. The Level 200 Pulsar factory rejects live materialization unless the safe-boundary event is active.
5. Existing Pulsar updates run.
6. Player-Pulsar collision is evaluated.

Therefore a newly admitted Pulsar begins at phase 0 or the initial safe cycle and cannot receive same-update destructive collision before the next hazard interval.

## Admission transition

The gate is in `CreateLevel3MixedEnemy` immediately before MaximumPulsars/capacity checks and before `CommitOriginalAsPulsar`. A denied Egg stays in EggState.ReadyToHatch and its original remains in Level3OriginalState.Egg. There is no species reroll, duplicate, identity destruction, score, or active-state commitment.

## Capacity and concurrency

MaximumPulsars remains 3. At a boundary:
- if capacity is full, admission is denied and the Egg/identity remains waiting;
- capacity that opens midway through a safe cycle does not admit before the next boundary;
- the existing hatch loop and actor-count checks preserve existing one-update concurrency/capacity behavior;
- this update's removal occurs after hatching in the existing fixed-step order, so removal that occurs after the gate does not authorize same-boundary admission.

## First, death/re-entry, and completion

- Initial no-Pulsar initialization establishes phase 0 and allows the first live Pulsar after the initial safe cycle begins.
- Subsequent Pulsars require the destructive-to-safe transition.
- PlayerDying freezes the pulse clock; unresolved Eggs/ledger identities survive reconstruction and are only admitted through the next boundary.
- Waiting identities continue to count as unresolved and block completion exactly like ordinary unresolved identities.
- Existing active Pulsars keep their current movement, collision, rendering, lane, and pulse behavior.

## Source and test changes

- Source: `src/Tempest.Game/TempestGame.cs`
- Tests: `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`
- Prompt: `AI-Logs/Prompts/2026-12-09-level200-pulsar-safe-cycle-boundary-admission-gate-prompt.md`

Added/updated focused coverage for mid-safe denial, hazard/final-safe denial, capacity wait/open ordering, and multiple-ready maximum behavior.

## Validation

PASS:
- red mid-safe reproduction before fix;
- 4 focused boundary tests after fix;
- Level 200 diagnostic suite: 44/44;
- Level 17 production suite: 18/18;
- recording/headless suite selection: 93/93;
- full solution: 2658/2658;
- fresh Release build: succeeded with 0 warnings and 0 errors;
- `git diff --check`: passed.

No interactive game was launched. The bounded automated state trace and diagnostic tests cover phase, hazard state, actor count, waiting Egg state, ledger identity, materialization, capacity, and playback determinism. The manual Level 200 command remains required for human acceptance.

## Production isolation

Levels 1-99 are unchanged by the admission gate. Level 17 has a separate 18-test production pass. Level 200 remains an isolated development/diagnostic direct-start configuration.

## Manual handoff

Manual acceptance: PENDING

Run:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Observe that new Pulsars appear only immediately after destructive pulse end, never mid-safe or during hazard, and that each newly admitted Pulsar receives a complete safe interval.

## Git disposition

No staging, commit, or push was performed.

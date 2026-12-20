# Starting-Level Selection Candidate Implementation Report

## Executive Summary

**CANDIDATE IMPLEMENTED; automated required validation PASS; manual acceptance
PENDING.**

The ordinary attract-mode Start path now opens a deterministic starting-level
selection phase with all 28 ROM-defined choices, five-column navigation, a
600-update countdown, Fire/timeout confirmation, production tube illustrations,
and a one-time selected-level completion bonus. Explicit-level and specialized
startup paths bypass the selector.

No interactive game launch, stage, commit, or push occurred.

## Starting State and Authority

- Task class: focused candidate implementation.
- Current accepted production checkpoint: Levels 1-99; Level 99 terminal;
  Level 100+ unsupported.
- Primary authority:
  `2026-12-19-atari-starting-level-selection-rom-investigation-report.md`.
- The worktree began materially dirty in production, tests, durable documents,
  and AI investigation artifacts. Pre-existing changes were preserved.
- No accepted behavior was reopened by this candidate.

## Implementation

### Catalog and selection state

- Added the exact 28-entry immutable `StartingLevelCatalog`.
- Added `StartingLevelSelectionSession` for selected/visible indices, clamped
  no-wrap movement, five-choice scrolling, 60-Hz countdown, and one-shot Fire
  or timeout confirmation.

### Flow and input

- Added a dedicated `StartingLevelSelection` application phase/presentation.
- `AttractFlowCoordinator` creates a fresh session for ordinary Start and a
  selected-level `TempestGame` only after confirmation.
- Explicit `--level N` / `--start-level N` retains the direct-start path.
- Added dedicated spinner/Fire menu input with a fresh press edge.
- Added a release gate that suppresses held selector Fire until release before
  normal gameplay may fire.

### Rendering

- Added a pure screen model and vector-segment renderer.
- Rendered required labels, five visible level/tube/bonus columns, a white
  rectangular highlight, and the updating `TIME` display.
- Tube illustrations are normalized from the corresponding production
  `LevelConfiguration.Definition` geometry and use the established cycle tube
  palette.

### Bonus lifecycle

- Added session-local `StartingLevelCompletionBonus`.
- Selected normal games carry the selected level and exact table bonus.
- `CompleteSuccessfulExit` adds the points through `ScoreSystem.Add`, marks the
  bonus awarded immediately, and continues normal progression.
- Death/re-entry does not alter pending state; final Game Over does not invoke
  the award path.
- Game reset expires the pending bonus so it cannot leak to a new session.
- Direct-level, recording, playback, headless, and diagnostic sessions receive
  no starting-level bonus.

### Files changed

Production:

- `src/Tempest.Game/AttractMode/ApplicationFlowPhase.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/AttractMode/StartingLevelSelection.cs`
- `src/Tempest.Game/AttractMode/StartingLevelSelectionVectorRenderer.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/Systems/StartingLevelCompletionBonus.cs`
- `src/Tempest.Game/TempestGame.cs`

Tests:

- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- `tests/Tempest.Game.Tests/StartingLevelSelectionTests.cs`

Continuity:

- `AI-Logs/Prompts/2026-12-19-atari-starting-level-selection-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-19-atari-starting-level-selection-implementation-report.md`

## Validation

### Focused feature and attract tests: PASS

- Debug: 57 passed, 0 failed.
- Covered catalog, navigation, window scrolling, countdown, fresh Fire edge,
  release gating, renderer geometry, Fire/timeout flow, selection audio, and
  bonus lifecycle.

### Bounded Release regressions: PASS

- Release: 298 passed, 0 failed.
- Included the new feature/attract tests plus direct startup, gameplay recording,
  progression, death presentation, input, successful exit, Game Over, and
  selected-lives regression tests.

### Fresh Release build: PASS

- Cleaned `TempestCSharp.slnx` Release outputs.
- Rebuilt non-incrementally with:
  `dotnet build TempestCSharp.slnx -c Release --no-restore --no-incremental`
- Result: 0 warnings, 0 errors.

### Diff integrity: PASS

- `git diff --check` completed successfully.

### Additional broader probe

An exploratory filter containing the entire `SimulationTests` class produced
552 passes and one unrelated failure:
`ProductionLifeResetClearsBulletsAndRearmsFreshFlipper` expected an 80-tick
Flipper shot delay and observed zero. The worktree already contains a
pre-existing `EnemyFiringGovernor` cadence change from 27.34375 to 20 Hz; this
milestone did not modify that file or rewrite the test. The bounded task gates
above exclude that unrelated failure and passed.

## Deferred Functionality

Score-threshold extra lives remain intentionally deferred. The completion bonus
uses the normal score-add mechanism but does not grant lives and does not change
current life-allocation policy.

## Manual Acceptance

**PENDING**

No interactive game was launched.

Exact normal launch command:

`dotnet run --project src\Tempest.Game`

Neal must still evaluate:

1. initial selection-screen appearance;
2. five-column layout and horizontal scrolling;
3. spinner feel and selection rectangle;
4. tube illustrations and colors;
5. ten-second countdown;
6. Fire and timeout confirmation;
7. selected-level startup and direct-level bypass;
8. completion bonus timing and one-shot score continuity;
9. ordinary death/Game Over behavior;
10. preservation of accepted attract and gameplay behavior.

## Git Disposition

- No stage, commit, or push.
- Existing unrelated tracked and untracked work remains preserved.

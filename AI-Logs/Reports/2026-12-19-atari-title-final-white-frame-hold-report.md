# Atari Title Final White Frame Hold Correction Report

## Executive summary

**Disposition: CANDIDATE CORRECTION COMPLETE; MANUAL ACCEPTANCE PENDING.**

The accepted ROM-informed title animation is unchanged. Its terminal white
TEMPEST/copyright presentation now remains displayed for exactly 180
fixed-step frames before the attract coordinator advances.

The unique task token
`TEMPEST-END-ATARI-TITLE-FINAL-WHITE-FRAME-HOLD` was verified before repository
action. No interactive game launch, stage, commit, or push was performed.

## Starting state

- Branch: `master`
- Starting HEAD: `e1f04997964006fc0b27361e049d8bd27dd701a9`
- Subject: `Record attract closeout verification`
- Upstream: `origin/master`
- The worktree started dirty with substantial unrelated tracked and untracked
  work. That state was preserved.
- Current production checkpoint: Levels 1-99; Level 99 terminal; Level 100+
  unsupported.

## Correction

The existing update-then-draw loop advances animation time in
`AttractFlowCoordinator.Update` and renders the resulting title frame from
`PhaseElapsedTicks` later in the same application iteration.

The correction:

- adds `FinalWhiteTitleHoldTicks = 180`;
- leaves `PhaseElapsedTicks` pinned at the renderer's actual terminal tick
  throughout the hold;
- tracks displayed terminal frames separately from animation progression;
- counts the first terminal frame in the update that reaches the terminal
  state;
- increments the separate hold count while the next terminal frames are
  displayed;
- transitions only on the update after displayed frame 180;
- resets the hold for subsequent title cycles;
- preserves Start interruption before phase advancement.

This keeps the renderer stateless and continues reconstructing the same
terminal white geometry and white copyright on each held frame. It adds no
frame cache, black replacement, or new animation stage.

## Off-by-one behavior

The update that changes the renderer from the preceding animation state to the
terminal state sets the hold count to 1. That same application iteration draws
terminal frame 1. Further title updates advance the count to 2 through 180,
each followed by the corresponding identical draw. Frame 180 therefore remains
in the title phase; the next update performs the attract transition.

## Files changed

### Production

- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`

### Focused tests

- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- `tests/Tempest.Game.Tests/AttractTitleVectorRendererTests.cs`

### Required AI-Logs

- `AI-Logs/Prompts/2026-12-19-atari-title-final-white-frame-hold-prompt.md`
- `AI-Logs/Reports/2026-12-19-atari-title-final-white-frame-hold-report.md`

The accepted title renderer's geometry, colors, scale, position, and terminal
state implementation were not modified.

## Focused validation

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -p:BaseOutputPath="<alternate-session-output>" --filter "FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~AttractModeTests" --blame-hang-timeout 3m -v minimal
```

Result: **PASS — 58 passed, 0 failed.**

Coverage includes natural terminal-state preservation, terminal white logo and
copyright, identical terminal rendering throughout the hold, exactly 180
displayed frames, fixed terminal animation ticks, first/final-two-frame
boundaries, no early coordinator transition, transition after frame 180,
immediate Start interruption, and title reset on later attract cycles.

## Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental -p:BaseOutputPath="<alternate-session-output>" -v minimal
```

Result: **PASS — 0 warnings, 0 errors.**

## Diff integrity and scope

- Scoped task `git diff --check`: **PASS**
- Repository-wide `git diff --check`: **PASS with one unrelated line-ending
  warning** for the pre-existing
  `Tempest Headless Test Player Design Plan.md` worktree state.
- No unrelated source, test, reference, recording, screenshot, video, or
  protected local file was changed.
- No file was staged.
- No commit or push was authorized or performed.

## Unresolved issues and manual acceptance

There are no unresolved implementation or automated-validation issues.

**Manual acceptance: PENDING.**

Neal should evaluate only the final-frame hold. The animation itself was
already accepted and requires no broad reevaluation.

Launch with:

```powershell
dotnet run --project src\Tempest.Game
```

Automated tests establish the 180-frame presentation and transition invariant;
they do not replace Neal's final timing acceptance.

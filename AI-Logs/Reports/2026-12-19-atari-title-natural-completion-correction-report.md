# Atari Title Natural Completion Correction Report

## Executive summary

**Disposition: CANDIDATE CORRECTION COMPLETE; MANUAL ACCEPTANCE PENDING.**

The rendered title now follows the complete ROM-informed rectangle and logo
scale-range progression, converges to one large white TEMPEST outline, switches
the copyright to white, and reports natural completion. The attract coordinator
advances only when that terminal state reports complete; it no longer uses a
500-tick title duration.

No interactive game launch, stage, commit, or push was performed.

## Starting state and authority

- Branch: `master`
- Starting HEAD: `e1f04997964006fc0b27361e049d8bd27dd701a9`
- Subject: `Record attract closeout verification`
- Upstream: `origin/master`
- Accepted production range: Levels 1-99; Level 99 terminal; Level 100+
  unsupported.
- The worktree started with substantial unrelated tracked and untracked work.
  That work was preserved.
- The supplied task's unique standalone completion token was verified before
  repository action:
  `TEMPEST-END-ATARI-TITLE-NATURAL-COMPLETION-CORRECTION`
- Primary local behavior authority was
  `Reference/arcade/Tempest Rom Source code.md`, limited to `$B102`, `$B131`,
  and `$B15A`.
- Eleven targeted authorized frames were inspected from
  `UserData/Video/TitleSequence/`, including early rectangles, small and
  expanding logo states, late convergence, and final frame 2302.
- No MAME MCP, interactive game, unrelated visual assets, gameplay campaign, or
  unrelated full test suite was used.

## Root cause

The 2026-12-18 candidate renderer incorrectly translated an intermediate
multicolored logo state into a terminal 500-tick hold.

- It selected exactly 12 logo layers for the entire expansion interval.
- It stopped increasing the layer range around C# tick 275.
- It never modeled the ROM's subsequent `$014D` and `$014E` convergence.
- It therefore never reached the ROM-backed single-extent final state.
- The attract coordinator advanced on `TitleTicks = 500` rather than on a
  title animation completion indication.

The ROM behavior is **ROM-BACKED**:

1. `$B102` expands the rectangle upper extent and advances the lower extent.
2. The rectangle routine switches to logo mode at the `$A0` handoff.
3. `$B131` decreases the logo lower extent to `$2F`.
4. Once the lower extent is below `$80`, `$B131` decreases the upper extent and
   clamps it to the lower extent.
5. `$B15A` draws each selected extent in increments of two, including the
   single copy when lower and upper are equal.

The C# failure was therefore a missing terminal-state mechanism, not merely a
color or final-scale problem.

## Correction

### ROM state progression

`AttractTitleAnimationState` now exposes the active stage and lower/upper
extents. The renderer reproduces the ROM control flow for:

- rectangle contraction;
- small one-copy logo appearance;
- expanding multicolored scale copies;
- range convergence after the lower extent reaches `$2F`;
- one final `$2F/$2F` outline.

The mapping of three fixed C# updates to one ROM display update is a
**PROJECT TRANSLATION** used to project the ROM state sequence onto the accepted
fixed-step portrait cadence. The state itself, and not that tick count, drives
completion.

Scale conversion is also a **PROJECT TRANSLATION**. It preserves the ROM extent
direction while avoiding raw VEC exponent/linear-field wrap discontinuities in
the host coordinate system.

### Final title and copyright

- The final extent renders exactly one ROM-derived TEMPEST geometry copy.
- The final copy is white with no persistent colored title layers.
- Final logo scale was increased from the candidate's `.4` maximum to `.46`.
- Logo placement was moved upward for closer agreement with final frame 2302.
- Copyright position is stable and moved from logical Y 690 to approximately
  Y 522.
- Copyright becomes white in the terminal title state.
- Intermediate copyright remains a simple green project translation.

### Natural completion and coordinator integration

- Removed `AttractFlowCoordinator.TitleTicks`.
- Added an injectable completion predicate with
  `AttractTitleVectorRenderer.IsComplete` as the production default.
- The terminal frame is drawn at its completed extent.
- The next coordinator update transitions to the black screen once completion
  is observed.
- Title ticks reset through the existing phase transition path, so repeated
  cycles begin from tick zero.
- Start interruption remains checked before phase advancement.

## Files changed by this correction

### Production

- `src/Tempest.Game/AttractMode/AttractTitleVectorRenderer.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`

### Focused tests

- `tests/Tempest.Game.Tests/AttractTitleVectorRendererTests.cs`
- `tests/Tempest.Game.Tests/AttractModeTests.cs`

### Required AI-Logs

- `AI-Logs/Prompts/2026-12-19-atari-title-natural-completion-correction-prompt.md`
- `AI-Logs/Reports/2026-12-19-atari-title-natural-completion-correction-report.md`

No durable gameplay behavior document was changed.

## Validation

### Focused title and attract tests

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -p:BaseOutputPath="<alternate-session-output>" --filter "FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~AttractModeTests" --blame-hang-timeout 3m -v minimal
```

Result: **PASS — 54 passed, 0 failed.**

Coverage includes ROM extent transitions, stage ordering, contraction and
expansion, convergence, terminal white output, finite bounded vectors,
copyright correction, natural completion, coordinator restart, and title
duration independence.

### Attract and neighboring rendering regressions

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -p:BaseOutputPath="<alternate-session-output>" --filter "FullyQualifiedName~AttractModeTests|FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~LeaderboardModelTests" --blame-hang-timeout 3m -v minimal
```

Result: **PASS — 70 passed, 0 failed.**

This preserves attract order, 15-tick black transitions, 700-tick leaderboard,
audio behavior, Start interruption, command-line attract policy, and leaderboard
rendering contracts.

### Fresh Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental -p:BaseOutputPath="<alternate-session-output>" -v minimal
```

Result: **PASS — 0 warnings, 0 errors.**

### Diff integrity

Results:

- `git diff --check`: **PASS**
- Scoped correction `git diff --check`: **PASS**

One unrelated warning was emitted for pre-existing line-ending behavior in
`Tempest Headless Test Player Design Plan.md`.

### Environment limitation

The first normal Debug test attempt and the `UseAppHost=false` retry were
**BLOCKED** because an existing `Tempest.Game` process (PID 78012) held both the
normal apphost and Debug assembly. That process was not terminated or
otherwise disturbed. A materially different, safe MSBuild route redirected
all outputs to the session workspace; the required focused tests and Release
build then completed successfully.

## Git and scope disposition

- The original dirty tracked and untracked state was preserved.
- No unrelated source, test, reference, recording, screenshot, or video file
  was changed.
- No file was staged.
- No commit or push was authorized or performed.
- The candidate does not modify gameplay, enemies, levels, firing cadence,
  leaderboard persistence, HUD, Game Over, recordings, or MAME MCP.

## Manual acceptance

**Manual acceptance: PENDING.**

Launch with:

```powershell
dotnet run --project src\Tempest.Game
```

Neal should evaluate:

1. Rectangular tunnel contraction.
2. Tiny TEMPEST appearance.
3. Multicolored logo expansion.
4. Layer convergence.
5. Final large white title outline.
6. White copyright placement.
7. Natural animation duration.
8. Transition to the next demonstration.
9. Start-key responsiveness.
10. Preservation of accepted attract behavior.

Automated validation establishes implementation invariants only; it is not
visual or gameplay acceptance.

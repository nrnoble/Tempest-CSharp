# Level 6 Game Over Tube Placement Correction Report

## Executive summary

Candidate correction complete. Level 6 now retains its accepted active-gameplay tube
transform throughout `GameOverPresentation`, `GameOverAnimation`, and terminal
`GameOver`. Manual acceptance is **PENDING**.

## Starting state and scope

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `f782218a14170f94109bd0953c74c1834263960c`
- The worktree and index already contained unrelated HUD, leaderboard, firing,
  diagnostics, documentation, and untracked AI-Log work. It was preserved.
- Authorized scope was limited to the Level 6 Game Over tube presentation, focused
  regression coverage, this prompt/report pair, and bounded validation.
- No staging, commit, or push was performed.

## Root cause

The authorized screenshots showed matching tube topology but a different active
screen transform during Game Over. The incorrect image used the legacy Level 6
placement while the authoritative image used the accepted Atari presentation.

Relevant production path:

- `VectorRenderer.ProjectWorldPointWithoutExitCompensation`
- `VectorRenderer.UsesAtariPresentationForCurrentLevel`
- `TempestGame.BeginGameOverPresentation`
- `VectorRenderer.DrawTube`

During active gameplay, Level 6 points were dispatched through
`AtariPresentationAdapter.ProjectLevel6`, including the accepted Level 6 scale and
vertical placement. During all three Game Over states, `IsLevel6GameOverState`
instead forced the shared projector onto a legacy-path compatibility helper and
made entity-scale selection report legacy presentation. That state-specific
projector substitution explains the demonstrated displacement.

`TempestGame.BeginGameOverPresentation` calls `RestoreProjection`, but that only
returns `Projection.K` and `Projection.ZOffset` to the normal gameplay baseline. It
does not create the observed alternate Level 6 screen placement.

Local history attributes the Level 6 Game Over bypass to
`7fb0819cdccddbf0f3e4fbc40409023050546d9d` (`Close out Level 10 Atari
presentation`, 2026-11-17). The legacy diagnostics helper was adjusted by
`bb9538f21bd0035e8ccafc0b45979201e2360556` (`Complete accepted Atari presentation
calibration`, 2026-11-20). The defect therefore predates the current accepted
leaderboard/HUD work; no evidence supports attributing it to those recent changes.

## Correction

Changed:

- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `tests/Tempest.Game.Tests/VectorRendererAtariPresentationTests.cs`

The correction removes the Level 6 Game Over exception from both world-point
projection and Atari-presentation capability selection. Game Over now follows the
same canonical-shape production transform used during active gameplay. No Level
6-specific offset or geometry value was added or changed.

The fix uses the shared tube-shape projection infrastructure. Accepted Game Over
text, celebration timing, HUD, leaderboard, gameplay geometry, actor behavior, and
firing cadence were not changed.

## Regression coverage

The Level 6 test now captures actual near/far tube endpoints during active play and
compares them against each Game Over state:

- `GameOverPresentation`
- `GameOverAnimation`
- `GameOver`

Control coverage compares the same endpoint geometry for:

- Level 7: enclosed tube
- Level 8: open tube

Color is intentionally excluded from this geometry assertion because the active
player-lane highlight is correctly removed in Game Over. Game Over text and vector
celebration remain covered by existing neighboring tests.

## Validation

- Focused Release renderer/calibration/death/Game Over run: **PASS**, 81/81.
- Broader Release Level 6/presentation/Game Over run: **PASS**, 458/458.
- Fresh non-incremental Release solution build: **PASS**, 0 warnings, 0 errors.
- Focused `git diff --check`: **PASS**.
- No extended campaign or headless gameplay run was performed.
- The initial focused assertion incorrectly included player-lane highlight color;
  it was corrected to assert tube geometry after confirming the color transition
  was intentional. Final reruns passed.

## Manual acceptance

Manual acceptance: **PENDING**.

Launch Level 6 with:

```powershell
dotnet run --project src\Tempest.Game -- --level 6 --lives 1
```

Let the final life enter Game Over. The tube apex, rim, scale, perspective,
orientation, and screen position must remain identical to active Level 6 play.
Only the accepted Game Over text/celebration and the intentional player-lane
highlight removal should differ.

## Disposition

- Candidate ready for Neal's manual acceptance.
- Next unsupported-level boundary is unchanged: Level 100+.
- Do not modify durable accepted-behavior documents until Neal accepts this
  correction.
- No stage, commit, or push was requested or performed.

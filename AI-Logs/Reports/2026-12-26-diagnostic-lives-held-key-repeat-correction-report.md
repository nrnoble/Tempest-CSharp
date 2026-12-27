# Diagnostic, Lives, and Held-Key Repetition Correction

## Executive summary

Candidate implementation is complete and automated validation is complete for the
authorized focused scope. Manual acceptance remains pending. No interactive game
was launched, and no files were staged, committed, or pushed.

## Starting state and authority

- Current branch: `master`, tracking `origin/master`.
- The task began with an active uncommitted speed-control and paused-single-step
  milestone. Existing tracked and untracked contents were preserved.
- Accepted Levels 1-99 and the Level 99 terminal boundary were not changed.
- Task class: candidate correction/implementation, with manual acceptance pending.
- Completion token verified once:
  `TEMPEST-END-DIAGNOSTIC-LIVES-SPEED-AND-KEY-REPEAT-CORRECTION`.

## Verified cause

`Speed` was passed to the shared vector font as mixed-case text, while the font
recognized only uppercase letters. Colon and percent were absent as glyphs.
Unsupported characters still advanced the cursor, producing a visible `S`, the
digits, and a large gap rather than the intended label.

## Design and correction

- Added colon and percent vector glyphs.
- Added ASCII lowercase-to-uppercase glyph resolution in the shared vector font.
  This preserves the diagnostic source text while making its visible glyph path
  complete.
- Added `Lives: N` to the far-left development diagnostics immediately above
  `Speed: N%`.
- Lives is read from `renderer.game.Player.Lives` on every render; no diagnostic
  counter or gameplay state was introduced.
- Added a shared `HeldKeyRepeater` with a 0.4-second initial delay and 0.08-second
  repeat interval.
- Repeat state uses real elapsed time, acts immediately on the first press, skips
  catch-up intervals, stops on release, and requires release after disabled or
  focus-loss transitions.
- Up/Down speed repetition keeps the existing decimal 1% controller and 25%-400%
  limits.
- Paused Right repetition is enabled only for eligible live/attract player-game
  stepping and paused playback forward stepping.
- Right movement input remains suppressed for live paused steps. Visible adaptive
  steps continue through the normal adaptive controller.
- Native Left/Shift+Left playback reverse behavior remains unchanged.

## Correction-session files changed

- `README.md`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Rendering/VectorFont.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/Systems/InputSystem.cs`
- `tests/Tempest.Game.Tests/AtariHudVectorTests.cs`
- `tests/Tempest.Game.Tests/InputSystemTests.cs`
- `tests/Tempest.Game.Tests/VectorFontTests.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `tests/Tempest.Game.Tests/VisiblePlaybackControllerTests.cs`
- This prompt/report pair.

The pre-existing active milestone edits in `AttractFlowCoordinator.cs`,
`InteractiveSpeedOptions.cs`, `AttractModeTests.cs`, and
`InteractiveSpeedOptionsTests.cs` were preserved and not used as unrelated
cleanup scope.

## Focused validation

PASS:

- Vector rendering, lives diagnostics, input, and speed contracts:
  144 passed, 0 failed.
- Normal attract/player paused-step and adaptive paused-step contracts:
  3 passed, 0 failed.
- Complete visible playback controller suite: 23 passed, 0 failed.
- `dotnet build TempestCSharp.slnx -c Release --no-incremental -v minimal`:
  succeeded with 0 warnings and 0 errors.
- `git diff --check`: passed with no whitespace errors.

The tests cover mixed-case/punctuation glyph geometry, 50%/100%/adjusted speed
text, live lives after death and bonus awards, explicit starting lives, active
game replacement, pause/step updates, layout ordering, repeat delay/interval,
release, disabled/focus loss reset, no catch-up loop, speed-key conflict,
one-tick normal/adaptive stepping, and playback forward/reverse/grouped navigation.

## Validation limitation

A broader `AttractModeTests` run exposed three deterministic failures in existing
post-game transition behavior:

- `StartFromPermittedPostGameDisplayCreatesFreshLevelOneSession`
- `ReturningToAttractClearsPlayerAudioAndSuppressesTheNewCycle`
- `CompletedNonqualifyingPlayerGameReturnsToFreshDemoAfterSevenHundredDisplayTicks`

Each remains in `PlayerPostGame` where the existing test expects transition.
They reproduce in isolation and are outside the correction files changed in this
session; no unrelated fix was applied. The initial broad run made no progress
after reporting them and was canceled. The two relevant attract pause contracts
pass. Classification: pre-existing/unrelated uncommitted-worktree failure, not a
PASS for the broader AttractMode class.

## Manual acceptance

Manual acceptance: pending Neal.

Use the existing task-appropriate launch mode, without agent execution:

```powershell
dotnet run --project src\Tempest.Game -- --level 7 --lives 10 --speed 1
```

Checklist:

1. Confirm `Lives: N` appears above `Speed: N%`.
2. Confirm both labels and punctuation render completely.
3. Hold Up and verify repeated 1% increases; hold Down for repeated decreases.
4. Pause normal gameplay and hold Right for repeated single ticks without
   releasing pause or moving the Blaster.
5. Repeat paused stepping in visible adaptive Test Player mode.
6. Confirm lives updates after a death and a bonus life.
7. Confirm recorded playback forward/grouped/reverse navigation still works.

Next supported campaign boundary remains Level 99 terminal; Level 100+ remains
unsupported. Durable behavior/development-note updates are deferred until manual
acceptance.

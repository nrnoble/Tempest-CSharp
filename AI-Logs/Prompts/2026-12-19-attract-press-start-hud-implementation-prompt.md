# Tempest C#: Add PRESS START to Attract-Mode Gameplay HUD

Task class: candidate implementation.

Objective: display red `PRESS START` vector text in the upper portrait HUD only while
attract mode is presenting recorded gameplay demonstrations.

## Authorized evidence and boundaries

- The accepted attract baseline includes demonstrations in Levels 7, 1, 2, 5,
  15-tick black transitions, the 700-tick leaderboard, animated title, 180-frame final
  white-title hold, silent attract audio, Start interruption, and normal gameplay audio
  restoration. Preserve all accepted behavior.
- The only explicitly authorized visual asset is
  `UserData/Screenshots/AttractScreen-WithPressStart.png`.
- Do not inspect unrelated images or videos, launch MAME, perform ROM investigation,
  or launch the interactive game.
- Do not stage, commit, or push; preserve all existing index/worktree changes.

## Required behavior

- Render `PRESS START` in red with the existing arcade vector font and ordinary line
  thickness, with no background, blinking, animation, or additional effects.
- Horizontally center it in the existing portrait HUD coordinate system below score/name
  and level information and above the tube.
- Show it continuously for all four recorded attract demonstrations only.
- Do not show it for normal gameplay, ordinary playback outside attract mode, leaderboard,
  animated/final title, transitions, or player post-game/Game Over presentation.
- Gate visibility using the attract phase/presentation context, never a generic playback
  state.
- Do not change gameplay inputs, timing, firing cadence, simulation, score/lives,
  progression, controls, audio, recordings, or Start handling.

## Validation and reporting

Add focused automated coverage for all visibility phases, exact text/color/font geometry,
stable centered placement, HUD separation, clipping, demonstration order, Start
interruption, transitions, final hold, normal HUD, and ordinary playback separation.
Run focused HUD/attract tests, relevant neighboring presentation regressions, a fresh
Release build, and `git diff --check` with explicit timeouts.

Create this prompt record and a concise paired implementation report. Mark manual
acceptance PENDING. Provide:

`dotnet run --project src\Tempest.Game`

Stop after candidate implementation, validation, and reporting. Do not make additional
corrections automatically.

TEMPEST-END-ATTRACT-PRESS-START-HUD-IMPLEMENTATION

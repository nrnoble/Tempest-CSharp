# Tempest C#: Implement Arcade Starting-Level Selection and Completion Bonuses

Task class: focused candidate implementation and automated validation.

Objective: implement the ROM-backed starting-level selection front end and
one-time selected-level completion bonus while preserving accepted attract mode,
gameplay, direct-level startup, recording, playback, diagnostic, and headless
behavior.

Authority: use
`AI-Logs/Reports/2026-12-19-atari-starting-level-selection-rom-investigation-report.md`
as the completed primary implementation reference. Do not repeat the ROM
investigation and do not use MAME/MAME MCP.

## Required behavior

- Normal ordinary Start follows `Attract -> Starting-Level Selection -> Gameplay`.
- Explicit `--level N` / `--start-level N` bypasses selection.
- Preserve specialized, playback, recording, diagnostic, and headless startup.
- Expose all 28 ROM-defined choices in this approved C# Free Play policy:
  - 1/0, 3/6000, 5/16000, 7/32000, 9/54000, 11/74000, 13/94000,
    15/114000, 17/134000, 20/152000, 22/170000, 24/188000, 26/208000,
    28/226000, 31/248000, 33/266000, 36/300000, 40/340000, 44/382000,
    47/415000, 49/439000, 52/472000, 56/531000, 60/581000, 63/624000,
    65/656000, 73/766000, 81/898000.
- Use one immutable typed catalog and do not calculate bonuses from a formula.
- Create a fresh deterministic selection session for each ordinary start.
- Initialize at Level 1, show exactly five choices, and retain a 10-second
  fixed-step countdown at 60 Hz.
- Spinner right/left moves through predefined choices with clamping and no wrap.
  Scroll the five-choice window one entry when the selected index crosses an
  edge.
- Use a fresh Fire press edge to confirm. Timeout commits the current choice.
- Prevent selection Fire/spinner input from leaking into the first gameplay
  frame.
- Keep selection logic/timing outside the renderer and keep the presentation
  outside gameplay simulation.
- Render the authorized arcade labels, five production tube illustrations,
  values, white selection rectangle, countdown, and Atari copyright treatment
  in the existing portrait vector infrastructure.
- Preserve accepted attract demonstrations, title, leaderboard, transitions,
  PRESS START overlay, audio, and post-game flow.

## Completion bonus

- Carry the selected level and bonus as session-local pending state.
- Do not attach a bonus to direct-level, recording, playback, headless, or
  diagnostic sessions.
- Do not add the bonus at selection, startup, wave clear, death, or Game Over.
- At the existing `CompleteSuccessfulExit` seam, add the bonus through
  `ScoreSystem.Add` to the accumulated score.
- Mark it awarded immediately and never award it again.
- Preserve it through ordinary deaths and discard/expire it with the game
  session.
- Level 1 follows the same zero-bonus lifecycle.
- Continue normal progression, lives, and subsequent level behavior.
- Do not implement score-based extra lives in this milestone. That remains a
  deliberate future arcade-fidelity feature.

## Automated validation

Add focused coverage for:

- exact 28-entry catalog, production validity, uniqueness, and order;
- initial selection, clamping, non-wrap, visible window, scrolling, and
  highlight;
- 600-update countdown, movement independence, Fire edge, timeout, and
  duplicate confirmation;
- normal Start selection, Fire/timeout startup, direct-level bypass, preserved
  gameplay options, and input isolation;
- bonus absence at startup, additive one-time successful-exit award, ordinary
  death persistence, no final-Game-Over award, subsequent-level suppression,
  and Level 1 zero bonus;
- attract, recording/playback, direct startup, score, progression, death, Game
  Over, and leaderboard regressions as applicable.

Use explicit execution bounds. Run a fresh Release build and `git diff --check`.
Do not run unrelated full solution suites or extended gameplay campaigns.

## Scope and safety

- Do not modify accepted attract demonstrations or recordings.
- Do not change existing level configurations, enemy behavior, firing cadence,
  Test Player, gameplay controls, or leaderboard behavior.
- Do not implement unlocks, coinage, two-player selection, Zap confirmation, new
  audio, difficulty modes, or extra lives.
- Preserve pre-existing worktree and index changes.
- Do not stage, commit, or push.
- Do not launch the interactive game for acceptance.

Required report:
`AI-Logs/Reports/2026-12-19-atari-starting-level-selection-implementation-report.md`

Manual acceptance remains `PENDING`. The exact handoff command is:

`dotnet run --project src\Tempest.Game`

TEMPEST-END-ATARI-STARTING-LEVEL-SELECTION-IMPLEMENTATION

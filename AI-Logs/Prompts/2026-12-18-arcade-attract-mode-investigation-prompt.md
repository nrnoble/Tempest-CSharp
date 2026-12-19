# Tempest C#: Full Arcade-Style Attract Mode Investigation and Implementation Design

**Task type:** Focused, read-only investigation

**Milestone:** Full arcade-style attract mode

**Objective:** Establish the original Atari Tempest attract-mode sequence and develop a maintainable implementation plan integrating the accepted leaderboard, title presentation, and automated gameplay demonstration.

## Integrity and scope

The complete task was supplied before repository work. Exactly one valid standalone completion token appeared at the end of the substantive prompt.

The baseline is accepted Levels 1-99 production gameplay, with Level 99 terminal and Level 100+ unsupported. The leaderboard, post-game initials entry, active HUD, and Game Over celebration are complete, manually accepted, and must not be reopened or modified by this investigation.

The current Test Player is accepted only as timing-data infrastructure. It is not accepted as a polished arcade demonstration player.

This is an implementation-design investigation only. Do not implement attract mode.

## Objective and required questions

Determine a coherent attract-mode cycle covering:

1. Tempest title presentation.
2. The accepted leaderboard.
3. Automated gameplay demonstration.
4. Screen transitions and repetition.
5. Interruption by a player.

Use the local Atari ROM/disassembly as primary behavior evidence, then current C# source and accepted project documentation. Establish the original sequence, relevant timers, title animation, leaderboard placement and count, demo start/end behavior, demo player movement/fire behavior, level selection, scoring/lives display, and interruption conditions.

Compare these demonstration approaches:

- Deterministic gameplay playback using existing C# recording/replay infrastructure.
- Reuse of the current test-owned adaptive Test Player.
- A minimal dedicated attract controller only if ROM evidence or a practical limitation justifies it.

Recommend one approach for the first implementation. Prefer the simplest convincing demonstration and preserve a future path to adaptive self-play.

## Current architecture investigation

Inspect only the relevant current C# surfaces:

- Application startup and composition root.
- Main fixed-step loop.
- Input routing.
- Game creation/reset and random ownership.
- Game Over and post-game leaderboard.
- Vector rendering and existing vector font.
- Deterministic recording/playback.
- Test Player ownership and limitations.

Determine the smallest coordinator and rendering integration needed without redesigning the game loop, gameplay simulation, HUD, leaderboard, Game Over behavior, or renderer.

## Attract isolation

The design must explicitly protect:

- Persistent leaderboard data and score qualification.
- Initials entry.
- Real player lives, score, campaign progression, and state.
- Gameplay recording output.
- Persistent settings.
- Random state used by the next real game.
- Live input and clean startup after interruption.

Prefer explicit ownership of demo state rather than special-case branches throughout combat systems.

## Player interaction

Investigate Start, credits, spinner, keyboard, and controller behavior. The C# game does not require a full coin-operated model. Recommend a practical mapping consistent with the current project without changing input behavior in this investigation.

## Rendering

Reuse the existing vector font, portrait viewport/camera, palette, leaderboard renderer, and gameplay renderer. Do not change accepted leaderboard or HUD geometry, derive projection formulas, redesign gameplay rendering, or inspect/generate screenshots and video.

## Restrictions

This task is read-only except for the required paired AI-Logs prompt and report.

Do not:

- Modify production code or tests.
- Implement attract mode.
- Launch the interactive game.
- Launch or use MAME/MAME MCP.
- Run recorded gameplay.
- Modify leaderboard or persistent user data.
- Stage, commit, or push.
- Inspect screenshots, videos, recordings, or unknown visual assets.
- Use private scratchpads or unrelated protected material.

Preserve every pre-existing tracked and untracked change.

## Deliverable

Create this paired investigation report:

`AI-Logs/Reports/2026-12-18-arcade-attract-mode-investigation-report.md`

The report must contain:

A. Arcade attract sequence with evidence classifications.
B. Existing C# capabilities.
C. Demo-option comparison and recommendation.
D. Smallest maintainable implementation design.
E. Demo isolation boundaries.
F. Material uncertainties only.
G. One bounded next implementation milestone with validation, manual acceptance, and explicit exclusions.

The investigation is complete when there is enough evidence to implement a coherent arcade-style attract loop. Minor visual and exact wall-clock timing uncertainty should not block a practical design. Do not automatically recommend another investigation and do not begin implementation.

TEMPEST-END-ARCADE-ATTRACT-MODE-INVESTIGATION

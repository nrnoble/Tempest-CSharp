# Tempest C#: Four Focused Presentation Corrections

Task: Focused presentation-only implementation and automated validation.

Objective: Correct four existing visual inconsistencies without changing gameplay, scoring,
simulation timing, or accepted presentation behavior. Do not perform Git closeout.

## Mandatory integrity

Read the complete task before action. Verify exactly one standalone completion token beginning
with `TEMPEST-END-` near the end. The token may contain only uppercase ASCII letters, digits,
and hyphens. This is a complete candidate implementation prompt; Levels 1-99 are accepted and
Level 99 is terminal. Level 100+ remains unsupported.

## Authorized evidence

Inspect only these four supplied screenshots:

- `UserData/Screenshots/LeadboardWithSmallZeroScore.png`
- `UserData/Screenshots/SuperZapperRecharged.png`
- `UserData/Screenshots/DiagnoticInfo.png`
- `UserData/Screenshots/GameWindowWithboarder.png`

Do not inspect unrelated visual assets. Do not launch MAME, perform ROM investigation, or
launch the interactive game for acceptance.

## Correction A: Leaderboard-screen score of zero

Render only the top green entered/current score with the accepted gameplay digit geometry,
effective score size, right-edge anchor, horizontal placement, and green color. Production
score multiplier is 0.75. Reuse existing gameplay score presentation logic rather than
duplicating a score-width calculation.

Apply consistently to attract-mode, post-game, and initials-entry leaderboard presentations.
Do not change the eight leaderboard rows, score-column alignment, initials, ranking,
persistence, score calculations, or gameplay HUD geometry.

## Correction B: SUPERZAPPER RECHARGE

Replace the default-font `SUPERZAPPER RECHARGE` transition message with the existing
Tempest-style vector lettering infrastructure. Preserve exact text, white color, approximate
size, horizontal centering, vertical placement, visibility period, transition timing,
starfield, and tube presentation. Do not modify the transition state machine or add effects.

## Correction C: Left-side diagnostic lettering

Render the host-space diagnostic text outside the portrait viewport, including `ORIGINAL`,
`CARGO`, and `ACTIVE`, with the existing Tempest-style vector lettering. Preserve all labels,
values, colors, relative placement, update behavior, and visibility rules. Do not move the text
into the viewport, change the camera/scissor, or clip it to gameplay.

## Correction D: Viewport border

The production default must not draw the decorative blue viewport border. If an existing flag
controls it, default it off and preserve explicit enablement. Otherwise add the smallest
internal control and default it off. Preserve viewport dimensions, portrait camera, scale,
scissor/clipping, window dimensions, gameplay/HUD geometry, and screenshots. Do not add a new
CLI option unless required by existing architecture.

## Preservation scope

Do not modify gameplay simulation, scoring, limits, leaderboard persistence, enemy movement or
firing, production firing cadence, Pulsar timing, level configuration, starting-level
selection/bonuses, bonus lives, attract order, recordings, title animation/hold, PRESS START,
F9/F10, test-player strategy, MAME MCP, or the future score-based extra-life milestone.

Preserve all pre-existing worktree and index changes. Do not stage, commit, or push.

## Focused validation

Add or adjust tests proving:

1. The leaderboard entered score uses gameplay digit geometry, effective 0.75 scale, accepted
   right edge, and correct zero placement without changing the eight rows across display and
   initials-entry presentations.
2. `SUPERZAPPER RECHARGE` uses vector lettering with exact text, white color, centering,
   vertical placement, and unchanged transition timing.
3. Diagnostic labels/values and colors remain unchanged, use vector lettering, remain outside
   the gameplay viewport, and are not clipped.
4. The border is disabled by default, explicit internal enablement still works, and viewport
   dimensions/clipping remain unchanged.

Run relevant HUD, leaderboard, transition, diagnostic, viewport, attract, F9, and F10 tests.
Use explicit timeouts. Do not rerun the full suite solely to repeat the green baseline. Run a
fresh non-incremental Release build and `git diff --check`.

## Reporting and handoff

Save this prompt in `AI-Logs/Prompts` and a concise implementation report in
`AI-Logs/Reports`, both with descriptive date-prefixed filenames. Do not modify historical
reports. Record changed files, four corrections, focused tests, Release build, limitations, and
manual acceptance as PENDING. Provide:

`dotnet run --project src\Tempest.Game`

Neal will manually verify leaderboard-score matching, vector transition lettering, vector
diagnostics, absent blue border, and preserved gameplay/attract behavior. Do not claim manual
acceptance.

Stop after implementation, focused validation, and reporting. If blocked, preserve the
worktree and report the limitation.

TEMPEST-END-FOUR-PRESENTATION-CORRECTIONS

# Tempest C# Development Reference

## Purpose

This document is the durable development reference for the C# Tempest recreation. It exists so future AI sessions and coding agents do not need to reconstruct important gameplay decisions from chat history.

The goal is to recreate the behavior and feel of the original Atari Tempest arcade game. Mark Incitti's BlitzMax `tempest.bmx` is an important implementation reference, but observed arcade behavior takes priority when the two differ or when an interpretation of the source produces behavior that does not match the arcade game.

## CURRENT PROJECT CHECKPOINT

- Accepted production gameplay range: Levels 1-99.
- Current candidate: none.
- The deterministic C# Game Time and Level Time diagnostics were manually
  accepted on 2026-12-30; the combined timer closeout is finalized separately
  from arcade gameplay evidence.
- The C# open-tube Flipper interior-rotation correction for Levels 9 and 10
  was manually accepted on 2026-12-30. No further correction changes are
  requested; Test Player coverage found no additional problems in Levels 1-16.
- The C# Spiker projectile-speed and lane-reentry correction was manually
  accepted on 2026-12-30. The one-host-unit projectile lead and fresh eligible
  reentry lane draw are accepted project translations; a rare unexplained
  projectile-origin observation remains deferred and non-blocking.
- Terminal supported level: Level 99.
- Level 29: manually accepted for production.
- Level 30: manually accepted for production.
- Level 31: manually accepted for production.
- Level 32: manually accepted for production.
- Level 33: manually accepted for production.
- Level 34: manually accepted for production.
- Level 35: manually accepted for production.
- Level 36: manually accepted for production.
- Level 37: manually accepted for production.
- Level 38: manually accepted for production.
- Level 39: manually accepted for production.
- Level 40: manually accepted for production.
- Level 41: manually accepted for production.
- Level 42: manually accepted for production.
- Level 43: manually accepted for production.
- Level 44: manually accepted for production.
- Level 45: manually accepted for production.
- Level 46: manually accepted for production.
- Level 47: manually accepted for production.
- Level 48: manually accepted for production.
- Levels 49-64: manually accepted for production as one combined milestone.
- Levels 65-80: qualified manually accepted for overall production progression as one combined milestone.
- Levels 81-99: qualified manually accepted for overall gameplay/progression.
- Levels 65-99 Pulsar timing: corrected and manually accepted on 2026-12-20.
  The nominal elapsed conversion is ROM-derived but not directly MAME-measured.
- Levels 65-99 Flipper flip cadence remains a separate deferred fidelity concern.
- Level 100+: unsupported; Level 99 repeats and is terminal.
- Authority/freshness hardening and composition policy remain retained.
- The Level 1-16 campaign recording and historical profile are retired from
  active automated regression testing. They remain preserved unchanged as
  historical artifacts and their checkpoint mismatch is not a future closeout
  blocker. Current gameplay uses appropriate current tests and recordings;
  replacement accepted recordings require separate authorization.
- Canonical completion-token prefix: `TEMPEST-END-`.
- Shared ExitZoom presentation progression manually accepted on 2026-12-26.
  Rendered Blaster depth and camera K/ZOffset now consume one normalized
  accelerating presentation value while gameplay depth and timing remain
  unchanged. No further perspective tuning is requested.

Future closeouts and corrective reports must maintain this section; it records
current state, not historical narrative.

## Permanent canonical-shape invariant

All 16 canonical Tempest tube shapes are defined once for production
presentation and reused by every displayed level that references that shape.
For each canonical shape, the shared presentation includes logical/model
geometry, X placement, Y placement, scale, projection/perspective,
presentation calibration, and relevant local presentation offsets.
Displayed level number does not independently alter these properties merely
because the shape appears in another 16-level cycle.

Allowed level/cycle differences are palette, HUD/game state, wave/enemy
configuration, and other explicitly level-specific gameplay attributes. If a
canonical shape's geometry, X, Y, scale, projection/perspective, calibration,
or relevant local offset is deliberately changed later, that change applies to
all displayed levels using the shape. Independent per-displayed-level copies
of canonical presentation properties are not maintained.

## Authority Order

When deciding behavior, use this order:

1. Explicit current task authorization.
2. Directly observed/Neal-accepted arcade behavior.
3. Atari ROM/disassembly evidence, subject to explicit conflict handling.
4. Accepted project decisions and translations in durable documents.
5. The latest accepted/manual closeout for the affected milestone.
6. Later corrective reports that explicitly supersede earlier findings.
7. Historical AI-Logs as provenance only.
8. Mark Incitti's `tempest.bmx` implementation as a permitted secondary
   engineering reference.
9. Existing C# behavior where stronger evidence does not establish otherwise.

Do not silently change established arcade behavior because another implementation seems cleaner.

The objective is behavioral/presentational arcade fidelity, not 6502 structural
imitation. Preserve ROM semantics while using maintainable modern C#.

### Historical and compatibility rules

- A ROM table is evidence, not automatically a C# schema. Establish behavior,
  eligibility, active/dormant entries, and ROM consumers before translation.
- Species share fundamental behavior; levels supply eligible quantities,
  speeds, movement parameters, firing, boundaries, timing, and routes.
- Shared ROM reuse does not prove identical effective behavior.
- Manually accepted Levels 1 through N-1 are frozen for Level N work unless
  the task explicitly reopens a named earlier behavior.
- New ROM evidence may reveal an earlier defect, but it does not authorize
  changing manually accepted earlier behavior during a later-level task.
- AI-Logs are provenance, not automatic authority. A rejected candidate remains
  rejected; later evidence must supersede it explicitly.
- Accepted-contract tests are frozen by default. ROM-mechanics tests may evolve,
  and candidate tests may evolve only within the unaccepted milestone.
- When shared code creates an earlier-level test or recording regression,
  preserve the oracle and STOP; do not rewrite it without authorization.
- Contradictions trigger investigation and classification, not silent cleanup.
- Every future new-level investigation must independently verify enemy
  composition from active ROM consumers before implementation. This is not
  satisfied by matching raw table values: the Level 20 ordinary-Flipper finding
  showed that `min=0` and positive availability have consumer-specific meaning.
- Composition uncertainty may be `BLOCKING` or
  `NON-BLOCKING / PARTIALLY VERIFIED`; it must not become a reason to invent
  behavior or claim exact ROM equivalence. Future investigations require
  field-level HIGH/MEDIUM/LOW confidence and final
  `VERIFIED` / `PARTIALLY VERIFIED` / `DEFECT FOUND` status.

Before implementation, establish HEAD/worktree state, current instructions,
the checkpoint, relevant behavior spec, latest closeout, later corrections,
historical findings, current production source, frozen levels, and shared-code
blast radius. STOP if authority cannot be established.

Personal scratchpads, including `TEMP/myNotes.md`, are not project authority.
Do not inspect, quote, or use them unless the explicit current task requests
it. Ignore scratchpad/editor-selection conflicts and execute the authorized
task.

## Current Development Workflow

- Develop and reason about gameplay behavior in small, testable milestones.
- Use the VS Code coding agent for coordinated multi-file work.
- Require `dotnet build` and `dotnet test` after significant changes.
- Manually validate graphical and control behavior after automated tests pass.
- VS Code Copilot must not launch the interactive Tempest game for manual acceptance.
  Neal often walks away while an agent prompt runs because completion time is
  unpredictable. After automated validation, stop and provide the exact command:
  `dotnet run --project src\Tempest.Game -- --lives 10`. Neal launches and tests it.
- Use the four-layer development and testing strategy below; automated validation
  supplements rather than replaces Neal's manual gameplay acceptance.
- Commit only known-good milestones to Git.
- Do not rely on AI conversation history as the permanent project record.
- Preserve `AI-Logs/Prompts/`, `AI-Logs/Reports/`, and `AI-Logs/Copilot.txt`
  in GitHub for development continuity. Include legitimate existing records
  during an explicitly authorized closeout; this policy does not itself
  authorize a commit or push. Historical reports remain historical records.
  Archival, ZIP consolidation, and log removal require separate authorization.

## Active Development Repository

The active development repository is
`C:\Users\nrnob\source\repos\Tempest`. The former
`C:\Users\nrnob\OneDrive\Repro\Tempest` copy is a frozen temporary safety copy
and is not the active repository. Recurring Windows Application Control
blocking was observed while generated development assemblies were under the
synchronized OneDrive project path. After moving to the local repository,
removing generated `bin`/`obj` output and rebuilding, the build, test assembly,
tests and game launch worked normally. This supports the practical move; it
does not prove the underlying Windows security root cause.

## Four-Layer Development and Testing Strategy

1. **Unit/integration tests** verify precise mechanical correctness.
2. **Headless gameplay and campaign regression** rapidly exercises real game-state sequences.
3. **Visible deterministic gameplay playback** lets Neal watch selected levels and scenarios
   without manually reaching them, and may eventually support a recorded-player arcade-style
   attract mode.
4. **Normal manual gameplay** remains the final authority for arcade fidelity, visual and audio
   behavior, responsiveness, feel, and playability.

Automated validation supplements Neal's manual gameplay acceptance. It does not replace it.

## Current Architecture

The repository is organized under `src/Tempest.Game` and `tests/Tempest.Game.Tests`.

### Post-Level-32 architecture closeout status

The 2026-12-03 architecture experiment concluded that a narrow construction
validator and source-derived capability inventory are useful, while broader
wave-policy facades, policy bundles, universal actor/lifecycle abstractions,
numeric compatibility replacement, catalog separation, and broad subsystem
redesign are not justified. Retain `LevelConfiguration`, explicit per-level
`LevelNWaveSelection` classes, `LevelProgression`, existing actors and
subsystems, and the accepted fixed-step/deterministic architecture.

`LevelPolicyValidator` and `LevelPolicyValidatorTests` are retained validation
and review seams, not runtime policy dispatchers or independent gameplay
databases. `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md` records the future
level workflow. The retained candidate was adopted into production `master`
on 2026-12-03 after fresh production validation. The
`experiment/architecture-redesign` branch remains preserved for history.
Universal wave-policy adapters, policy bundles, catalog separation, universal
actor/lifecycle redesign, numeric compatibility replacement, and broad
subsystem redesign remain rejected or deferred. Level 33 remains unsupported
and unimplemented.

Important areas include:

- `Program.cs` - startup/composition and main frame loop only.
- `TempestGame.cs` - high-level simulation/game orchestration.
- `Gameplay/Player.cs` - player state and movement.
- `Gameplay/Shot.cs` - player projectile state.
- `Gameplay/Flipper.cs` - Flipper behavior/state.
- `Gameplay/Egg.cs` - incoming enemy precursor state and hatching behavior.
- `Levels/Level.cs` - Level 1 state, enemy reserve/accounting, and level progression data.
- `Rendering/Projection.cs` - established perspective projection.
- `Rendering/VectorRenderer.cs` - tube, player, projectile, enemy, Egg, and HUD drawing.
- `Systems/InputSystem.cs` - input sampling.
- `Systems/ScoreSystem.cs` - score state.
- `tests/Tempest.Game.Tests/SimulationTests.cs` - headless simulation tests protecting established gameplay behavior.

Existing scaffold files for later enemy and system types should be reused rather than creating duplicate concepts.

## Known-Good Git Milestones

Important confirmed commits in the history include:

- `b024828` - Working Level 1 prototype with spinner, Flipper, scoring and lives.
- `2c610ac` - Level 1 multi-Flipper wave and arcade-accurate rim collision.
- `1e5ccbb` - Refactor prototype into game systems and add tests.
- `597ca6b` - Remove an accidentally created file after the refactor.

The Egg/hatching work should receive its own commit only after full manual validation.

## Established Display and Projection

Preserve unless intentionally revisited:

- Logical rendering/projection canvas: 800 x 600; portrait HUD canvas:
  600 x 800.
- Windowed client area: 1600 x 1280 (PROJECT DECISION; Neal manually accepted
  2026-11-18). The normal portrait viewport is 960 x 1280 at (320,0), exactly
  3:4, with equal 320-pixel side margins and no top/bottom margins.
- The viewport is a uniform 4/3 physical enlargement of the prior 720 x 960
  viewport. Portrait HUD output scale is 1.6; the shared playfield camera zoom
  is 1.68 including its unchanged 1.05 playfield factor. Logical coordinates,
  projection, camera target, geometry, and accepted per-level placements
  remain unchanged.
- The accepted Atari presentation is the interactive default. Neal manually
  accepted the default-selection promotion after playing the complete current
  production campaign, Levels 1–16, under that default. The accepted
  projection and calibration values are unchanged. The valueless
  `--atari-presentation` option remains a redundant compatibility alias.
  `--baseline-portrait-presentation` selects the old world projection for
  development-only A/B comparison while retaining the same portrait
  viewport/camera; `--portrait-perspective` applies only in that explicit
  diagnostic. The separate `--legacy-presentation` option retains the
  800 x 600 4:3 canvas, uniformly scaled by 2 to 1600 x 1200 and centered
  vertically with 40-pixel margins in the same host window.
- `Projection.K = 70`.
- `Projection.ZOffset = 5`.
- Level 1 uses the established 16-segment circular tube geometry.
- Ordinary Level 1 tube rendering is blue; the occupied Blaster lane's two
  full-depth longitudinal boundaries are yellow.
- Player Blaster is yellow.
- Player shots are white.
- Level 1 Flippers and incoming Egg/precursor points are red.

Neal's arcade observation establishes that the two boundaries of the occupied
lane are recolored along the tube depth and follow the Blaster; early levels
use yellow. Incitti's source marks the indexed edge's two depth-running rails,
uses palette-specific `COL_CLAW` color, lets Pulsar pulse coloring supersede
the player color, and otherwise draws the player color over the Super Zapper
flash. C# uses `Player.EdgeIndex` and the adjacent topology vertex; its palette
0 lane color is yellow. The palette resolver is deliberately narrow; later
palette colors/cycling remain deferred. The lane cue is shown in Playing,
Approach, PlayerDying and active AvoidSpikes, and hidden during ExitDelay,
ExitZoom and terminal presentations. This visibility policy is a project
decision where Atari presentation behavior is not established. Neal manually
accepted the C# rendering across Levels 1-3, both approaches, spinner/lane
movement, Super Zapper and Pulsar interactions, with no flicker or rendering
artifacts. Later palette colors/cycling have not been validated.

Do not tune projection or Level 1 geometry casually. These were established early and have remained stable through subsequent gameplay work.

The checked-in Incitti implementation also declares an 800 x 600 logical
canvas and opens that size directly in windowed mode, with no separate
presentation upscaling. It defaults to windowed mode and toggles between
windowed and fullscreen with F12; fullscreen requests an available
800 x 600 display mode. Incitti remains an engineering reference, not
authority for this accepted C# host/viewport decision.

The original cabinet's vertical vector monitor is not a reason to switch
this recreation to portrait or alter its established projection/model
geometry. Gameplay starts and resets with K = 70 and ZOffset = 5; the
pre-existing Projection type initializer of K = 65 is not a presentation
setting and remains unchanged. Existing exit/reverse zoom animation remains
unchanged.

The accepted 1600 x 1280 client area exceeds a 1920 x 1080 desktop's vertical
resolution at 100% scaling. Window decorations, DPI scaling, and display
placement are environment-specific; do not silently shrink the accepted
target. Neal manually accepted the enlarged application and portrait
composition on 2026-11-18. That acceptance does not establish fit on every
desktop or accept arcade/MAME screenshot-proportion matching, which remains a
separate milestone. The camera changes drawing only, not raw relative mouse
deltas, cursor capture, keyboard/controller mappings, or standalone
diagnostic event logging.

## F3 fullscreen and F4 mouse capture — manually accepted (2026-12-27)

**NEAL MANUAL ACCEPTANCE — PASS:** F3 enters a borderless fullscreen
presentation with proportional scaling and no observable gameplay regression;
pressing F3 again restores the accepted windowed presentation. F4 releases the
cursor for other applications, and focus return restores hidden, confined
mouse control without unintended Blaster movement.

**PROJECT DECISION — F3:** The visible application uses Raylib borderless
windowed mode rather than exclusive fullscreen. A responsive host layout
uniformly fits the complete portrait surface within the active framebuffer,
center-letterboxes as necessary, and preserves the accepted geometry and
aspect ratio. The implementation saves and restores the original window width,
height, and position.

**PROJECT DECISION — F4:** F4 explicitly releases capture and makes the cursor
visible. The first focus-return transition restores capture and confinement.
Capture transitions consume stale mouse delta, suppress the next delta and
held controls, and protect gameplay and menus from unintended movement or
selection.

**IMPLEMENTATION DETAIL:** Production capture calls Raylib's
`DisableCursor()` without a following `HideCursor()`: in Raylib 8.1's native
backend, `DisableCursor()` selects the hidden and confined cursor mode, while
`HideCursor()` would replace it with hidden-only mode. Release uses
`EnableCursor()` and `ShowCursor()`.

**AUTOMATED REGRESSION EVIDENCE:** Focused tests cover the exact accepted
1600 x 1280 layout, responsive aspect-preserving fits, F3 geometry restoration,
F4 visibility/idempotence, focus transitions, deferred recapture, capture-only
native mode selection, click recapture, and held-input/delta suppression.
These tests prove mechanical contracts, not desktop perceptual fidelity.

This is project-selected window and input usability behavior. It is not Atari
arcade-verified behavior, and it does not change simulation, recording,
playback, level progression, or MP4 presentation dimensions.

## Keyboard remapping and title-first startup — manually accepted (2026-12-27)

**NEAL MANUAL ACCEPTANCE — PASS:** The consolidated keyboard and startup
refinements are accepted. `1` uses the existing starting-level selection
sequence; F3 preserves borderless fullscreen toggling; F4 releases mouse
capture; F5 pauses/resumes; and F6 captures screenshots. The former F9 pause
and F10 screenshot assignments are retired. Main Enter/Return and keypad Enter
no longer request application exit, while leaderboard initials confirmation
continues to use Enter. Neal confirmed all requested behavior.

**PROJECT DECISION — NORMAL STARTUP:** Normal interactive launches reuse the
existing Tempest title renderer and animation before ordinary attract gameplay.
The completed title retains its existing hold, then follows the existing
attract transition. Pressing `1` during the title enters the existing
game-start and starting-level-selection sequence. Explicit direct-level,
playback, headless, diagnostic, and offline MP4 startup remain unchanged.

These are accepted, project-selected controls and presentation choices, not
Atari arcade-verified behavior. They do not change gameplay simulation, RNG
behavior, adaptive Test Player strategy, leaderboard submission, or operating
system/Raylib window-close behavior.

## Player Controls

### Arcade Spinner

A real arcade spinner is connected to the development PC. Windows presents spinner rotation as horizontal mouse movement.

The game uses relative mouse movement and captures/hides the cursor during gameplay so the spinner can rotate indefinitely without the OS cursor leaving the game window.

Preserve:

- Spinner horizontal direction.
- Current spinner sensitivity unless deliberately recalibrating against the arcade experience.
- Cursor capture during gameplay.
- Left/right keyboard movement as a development fallback.

Tempest is fundamentally designed around a spinner. Keyboard/mouse fallback may technically operate the game, but arcade-spinner behavior is a critical requirement.

### Fire

Firing currently accepts keyboard Ctrl and left mouse/arcade-button input. The existing maximum active player-shot limit and shot timing should remain unless intentionally changed from a verified source.

### ROM-derived player-shot vector picture (2026-11-08)

- **ROM-LISTING-BACKED** — Graphic-table entry `$ced0` selects the static vector
  picture at `$1594` (`$3594-$3620`). It enables sparkle and contains nine
  zero-displacement point instructions in color index 8 followed by eight in
  color index 1. Blank movement vectors reposition the beam; they do not draw
  connecting segments. The picture does not vary by age or lane orientation;
  `graphic_at_mid` supplies its external lane/depth projection and scale.
- **ROM-LISTING-BACKED / COORDINATE QUALIFICATION** — Raw words at `$3600` and
  `$3608` decode as `(0,-11)`; `$3610` and `$3618` decode as `(+11,0)`.
  This preserves the local listing's decoded repeated moves despite conflicting
  inline guesses. The final accumulated points are `(-11,0)`, `(-11,-11)`,
  `(0,-11)`, `(11,-11)`; do not infer a symmetric outer ring from comments.
- **ARCADE/MAME-OBSERVED** — Supplied captures show small warm-colored lane
  marks and a separate, brighter white target-destruction burst. They support
  the qualitative distinction but do not establish this picture's exact RGB
  values or individual point locations.
- **PROJECT TRANSLATION** — C# accumulates ROM
  relative moves into immutable point groups and renders compact pixel marks.
  ROM Y-up is converted to screen Y-down. The existing 4.5 project size is
  retained as the scale of the maximum ROM point radius `sqrt(11^2+11^2)`,
  then reduced by the existing reciprocal depth projection. Project RGB
  translations are index 8 `#FFB000` and index 1 `#FF4000`; the ROM listing
  establishes the indices, not these RGB values.
- **PROJECT DECISION (2026-12-04)** — Player-shot geometry remains shared and
  the two colors resolve through 16-level presentation-cycle ownership.
  Cycles 0 (Levels 1-16), 1 (17-32), and 2 (33-48) initially use the same
  existing project-translated colors. Their equality is temporary, not
  arcade-verified; per-cycle arcade color research is deferred. Future
  corrections belong in the shared cycle seam, not displayed-level overrides.
- **UNKNOWN / UNRESOLVED** — The listing does not specify literal RGB values,
  C# pixel size, or exact hardware sparkle/flicker appearance.
- **PREVIOUSLY ACCEPTED PROJECT BEHAVIOR PRESERVED** — Firing input/cadence,
  ten-shot capacity, three-tick cooldown, six-unit movement, collision,
  scoring, Spike interactions, recording/playback, and all other shot lifecycle
  behavior remain unchanged. `Shot.Rotation` still advances as legacy state
  but no longer transforms rendering.
- **MANUAL ARCADE-FIDELITY ACCEPTANCE** — Neal has manually play-tested this
  candidate and considers its shot shape, appearance, size, colors, scaling,
  and overall visual presentation perfectly recreated. This accepts the
  resulting project presentation without reclassifying the RGB translations
  or 4.5 normalization as literal Atari hardware constants. No further
  Blaster-shot visual tuning is currently required.

Firing input, cooldown, capacity, shot simulation, collision, Spike behavior,
score, sound, recording/playback, and all other gameplay behavior remained
unchanged during this rendering milestone.

### Controller keyboard compatibility (2026-10-31)

Neal's physical USB controller run in `--input-diagnostic` confirmed ordinary
Raylib keyboard press and release events for P, Enter, Space, left Ctrl,
left Alt, left Shift, Z, X, C and V. Text-producing buttons also exposed
character events, but production input uses only the existing key-state APIs.
This establishes usable Raylib events, not a particular USB/HID or Windows
injection mechanism. Subsequent physical-controller gameplay testing passed
for Space when available, resolving the earlier uncertainty for practical
validation without attributing a cause to the earlier isolated failure.

P remains an additive R alias for the existing Game Over/Level Complete
restart/replay request, using `IsKeyPressed` and the same state gates.

**Historical production mapping (2026-11-06, superseded 2026-12-27):** the physical controller button
that emits ordinary V must not quit or acquire another gameplay action, so V
was intentionally unmapped in production. Enter was then the controller-friendly
immediate quit alias. The main loop checks Enter before the next simulation
step and uses the existing cursor/audio/window cleanup. Raylib's default
Escape and window-close behavior remain unchanged. The standalone input
diagnostic still reports both V and Enter key events without performing game
actions. Neal manually accepted these controls on 2026-11-06: V no longer exits,
Enter exited immediately without confirmation, Escape/window close remained
available, and other controller mappings are unchanged. These are control
convenience decisions, not ARCADE VERIFIED rules.

The 2026-12-27 accepted correction retired this Enter exit alias. Current
production preserves only Escape/window-close shutdown; Enter remains
available for leaderboard initials confirmation.

Space/right mouse zap, Ctrl/left mouse Fire, spinner and keyboard arrows are
unchanged. Z/X/C/Alt/Shift/1/5 have no new actions. The 2026-10-31 manual
controller validation recorded P/V behavior before this remapping; the
2026-11-06 acceptance covers the new Enter/V behavior.

The small red Atari-style Player 1/Player 2 volcano buttons under Turbo Mode
produced no observable Raylib diagnostic event. Their investigation, including
a possible future Player 1 Start binding, is explicitly deferred; no lower-
level Windows hook, Raw Input or remapping software was introduced.

The standalone DEVELOPMENT ONLY diagnostic remains available and does not
run during gameplay. Its readability and Neal's reported Tee-Object capture
issue are non-blocking diagnostic usability concerns, not part of this change.
Manual controller/input validation completed PASS on 2026-10-31 on both the
ordinary keyboard and physical USB controller, using the then-current P/V
aliases. That historical validation predates the 2026-11-06 V removal and
Enter quit mapping. Neal's 2026-11-06 manual acceptance covers the newly
reported direct-start and exit-control behaviors; it is not additional
acceptance of other controller controls.

### Deferred fidelity comparisons

- **Spinner:** current C# movement is good, very playable and not a blocker.
  Using the same physical USB spinner, Neal found Incitti's response
  effectively perfect without changing Windows mouse settings. A dedicated
  future task should compare actual spinner/input/movement processing before
  changing sensitivity; no spinner refinement is part of this checkpoint.
- **Timing:** Neal's qualitative assessment, informed by extensive Atari
  arcade experience, is that Incitti's timing feels extremely close to the
  arcade. C#/Incitti timing differences are useful future investigation
  targets, not grounds for casual dismissal. Direct arcade observations
  remain highest authority; Incitti remains an engineering/reference source,
  not automatically ARCADE VERIFIED.
- **Visuals:** Neal rates C# Blaster/enemy rendering impressive and reasonably
  faithful at roughly 3.5/5, versus approximately 5/5 for Incitti's arcade
  resemblance. These subjective ratings are neither measurements nor
  automated acceptance criteria. Defer a visual-fidelity milestone comparing
  actual vector/object definitions, transforms, projection, scale, animation
  and rendering behavior before changing graphics.

## Confirmed Player Projectile Behavior

Established prototype behavior includes:

- Maximum of 10 simultaneous player shots.
- Player shots travel inward/down the tube.
- Shot movement uses the established 6-unit update rate.
- Shots use a static ROM-derived two-color point-picture translation, manually
  accepted by Neal as arcade-fidelity correct; its RGB and project-space size
  remain C# translations rather than literal Atari hardware constants.
- Shot collision must be processed before completed Flipper-to-player collision in the frame update order.

## Flipper Behavior

### Open-Tube Interior Rotation — accepted closeout (2026-12-30)

Levels 9 and 10 previously used an open-tube reference-angle heuristic that could
select an exterior Flipper rotation sweep. The shared directed transition now
uses the winding of the open tube's implicit closing outline to select the
interior sweep without adding the closing chord as a playable lane or changing
tube geometry. The correction preserves movement programs, lane selection,
below-rim and rim movement, timing, rendering and presentation.

This is established by the production C# geometry and automated tests, not by
an independent arcade claim. Focused correction tests passed 39/39, affected
and shared regressions passed 191/191, and a fresh Release build passed with
zero warnings and errors. Neal manually accepted the corrected C# behavior and
reported that the Levels 9 and 10 issues were corrected; the Test Player
exercised Levels 1-16 without revealing further problems. This does not claim
that Neal manually played every level.

### Level 1 Climb

For Level 1:

- Flippers enter at the far end of a lane.
- They climb toward the player at the established Level 1 rate of 2 units per update.
- Level 1 Flippers do not perform mid-tube lane flipping.
- On reaching the player rim, they pause and then pivot between adjacent rim segments while pursuing the player.
- Rim pause is currently 24 update ticks.
- The accepted normal rim-turn rate is 2.5 times each level's configured Flipper turn rate: Level 1 is 20 degrees per update, while Levels 6-7 are 22.5. The former configured rates still govern below-rim turning.
- Destroying a Flipper awards 150 points.

### Critical Arcade Rim-Collision Rule

This behavior has been manually verified as matching the original arcade game and must not be "simplified" into ordinary overlap collision:

- A Flipper that arrives directly at the rim in the Blaster's lane kills on
  that arrival. A Flipper arriving in another lane pauses and pivots toward the
  Blaster; visual overlap during that pivot is safe until the pivot completes
  into the occupied lane.
- A Flipper paused on the rim remains shootable.
- A Flipper remains shootable during the entire visible pivot toward the Blaster.
- The player can rapidly move the Blaster underneath a Flipper while that Flipper is visibly pivoting. Visual overlap during that pivot does not kill the Blaster.
- The Blaster is destroyed when the Flipper directly arrives in its lane or
  fully completes a pivot into the lane/location currently occupied by it.
- If the player destroys the Flipper before pivot completion, the Blaster survives.

Automated tests should continue protecting this behavior.

## Lives and Player Death

Established behavior includes:

- Three lives at the beginning of the current game prototype.
- A 60-tick player destruction state.
- Gameplay resets after a lost life without resetting score.
- Previously destroyed enemies must remain destroyed after losing a life.
- Game Over occurs after the last life is lost.
- Restart behavior must remain functional.

Enemy reset/accounting after death must never duplicate or lose enemies.

Neal directly observed active enemies retracting backward/down the tube while
inactive after the Blaster is destroyed. He observed that Spikes remain fixed
on the web and that complete retraction takes no more than approximately two
seconds; the duration is a qualitative upper bound, not an exact measurement.
The C# implementation keeps the existing 60-update death boundary and applies
a deterministic linear render-only depth offset over those updates (one
second at 60 Hz). This timing and curve are **PROJECT DECISIONS**, not
arcade-exact values. Logical enemy state and accounting stay frozen; Spikes,
Eggs, bullets and hazards retain their distinct existing policies. Incitti's
shared depth/projection shift is **REFERENCE VERIFIED**, but it is not a
dedicated enemy retreat routine. Neal manually accepted the visible C#
retraction on Levels 1-3, including mixed-wave/Tanker behavior, fixed Spike
persistence and the pre-existing terminal Game Over/R-to-restart placeholder.
The final-life presentation described below was accepted separately. The
supplied Atari frames establish the Blaster-location effect's qualitative
layered, multicolor expansion/contraction/remnant progression; exact geometry,
timing, and scale remain unmeasured. The C# renderer uses the accepted 150% visual-radius
implementation, independently from gameplay. Neal judged the enlarged result
nearly perfect, reported no gameplay issue, and requested no further visual
tweaking. The project targets acceptably faithful arcade experience with
reasonable compromises, not a frame-perfect or identical clone; the exact
implementation constants remain project decisions.

### Game Over presentation (manual acceptance: good enough for now)

The local Atari disassembly shows the shared vector-text renderer selecting
centered `GAME OVER` at scale 1 and palette index 5, with display selection
involving play state and `timectr & $20`; it establishes no standalone
Game-Over-only hold duration. The distinct state `$24` is labeled a
high-score explosion and is reached on a score-qualifying route, not after
every arcade Game Over. Its 16 indexed records use randomized movement data,
start from `$80` coordinates, stop spawning as `$010E` counts down from `$20`
on alternating `timectr` values (32 decrements over 64 ticks), and drain until
the active-record flag clears. The pending-vector drawing layer selects
palette index `$0C`; graphic ID `$1F` selects a 16-entry template with two
nonzero subrecord values, `$47` and `$4A`. This establishes multiple vector
elements per parent record, not their literal geometry.

### Sequential arcade-frame observations

The 99 ordered images `Videos/fireworks/Fireworks_frame_0001.png` through
`Fireworks_frame_0099.png` show one bright central point developing into an
asymmetric, changing cloud of many point-like marks. Uneven rays/fans and
small groupings spread and redistribute; different groups coexist as new
marks appear and older ones disperse. The overall extent grows through the
middle of the sequence, then thins to sparse colored remnants near the end.
White/blue, cyan, green, yellow, red/orange and magenta/violet categories
coexist; these photos do not establish exact Atari RGB values. All people,
phone, hands, clothing, room, bezel, glass reflections, glare and photographic
artifacts were excluded. The image sequence does not establish a frame rate,
and visible streaks cannot be reliably classified as vector geometry versus
CRT/camera persistence.

The clean MAME-derived set at `Videos/Fireworks-MAME` contains 103 images. A
small chronological sample (0003, 0012, 0020, 0025, 0050, 0075, 0090 and 0103)
shows the tiny colored marks against the otherwise empty black display while
the effect is active. It materially supports, and does not contradict, the
previous 99-frame structure analysis. Neal directly observes that the tube and
GAME OVER presentation disappear immediately before the effect and remain
absent during it. Earlier review judged the then-current marks too dim and/or
small; later density calibration and overlapping bursts led to the accepted
presentation below.

The arcade celebration is associated with qualifying for the leaderboard and
high-score path. The accepted C# project preserves its existing unconditional
celebration, then presents the implemented leaderboard; qualification controls
initials entry and persistence rather than whether the celebration runs.

Neal's manual acceptance is **GOOD ENOUGH FOR NOW**. The GAME OVER text is
excellent and visually fits Tempest's vector style; no glyph/font tuning is
wanted. Tube suppression before the celebration is correct. During the
celebration, ordinary presentation is suppressed and only the effect appears
against black. The accepted sequence is final one-player death, GAME OVER over
the tube, ordinary tube/text/gameplay presentation disappearing, isolated
celebration on black, all burst records draining, terminal Game Over, then R
starting a fresh Level 1 game. The earlier single-burst
presentation was too sparse. The current presentation is sufficiently close
for this project stage, and no further Game Over visual tuning is requested.

The C# recreation deliberately runs the Game Over text and a state-`$24`-inspired
vector interlude after every final one-player death, then returns to its
existing terminal Game Over/R-to-restart behavior. This unconditional route is
a **PROJECT DECISION**, not literal arcade control flow. ROM movement,
16-record capacity, spawn/drain behavior and alternating `$010E` countdown
remain in place. Each active record is translated into a deterministic compact
two-dimensional cluster of tiny vector specks; child positions do not follow
the parent's velocity. The renderer-side `--game-over-density` multiplier
controls child-speck count only: 1 is the nominal two-speck baseline and 0.5
emits one speck per parent. The accepted default 2 emits four specks per
parent. Fractional density values deterministically distribute integer
counts across parent spawn ordinals. A stable parent rotation and golden-angle
sequence position the children within a 3-logical-pixel radius. The existing
2.0-logical-pixel line length and deterministic cycle through established
white, yellow, green, red, cyan, magenta and blue vector colors are unchanged.
Density 2 is **MANUALLY CALIBRATED / PROJECT DECISION**, not ROM-derived. The
positive finite `--game-over-density` multiplier remains development-only, is
not exposed in gameplay UI, and is not persisted; explicit 2 matches the
default, while values such as 0.5, 1, and 4 remain available for investigation.
The multiplier does not change mark geometry, parent motion, palette
translation, or gameplay.

The shape, cluster and color cycle are **ARCADE-OBSERVED / PROJECT
TRANSLATIONS**, not decoded `$47/$4A` geometry or ROM palette assignments; the
children represent unresolved visible structure and are not extra ROM
simulation records. Exact Atari RGB values remain unknown. During
`GameOverAnimation`, rendering clears to black and draws only the vector
effect; the tube/web, GAME OVER text, gameplay objects, projectiles,
explosions, HUD and gameplay messages are suppressed. The
`GameOverPresentation` tube and accepted GAME OVER text remain unchanged. The
120-tick text hold, C# projection and rare zero-velocity drain guard remain
**PROJECT APPROXIMATIONS**. The sequence's last image still contains sparse
marks; the complete arcade end condition, exact RGB values, per-element paths
and real-time duration remain **UNKNOWN**. No bloom/shader or image playback
is used.

`--game-over-density <multiplier>` is a development diagnostic for calibrating
the unresolved visual translation between ROM state-`$24` records and the
arcade-observed number of visible marks; density is not ROM-derived. The
previous velocity-aligned replication strategy was rejected after Neal found
that higher values increasingly looked like lines. Neal found the diagnostic
useful and preferred the tiny-speck appearance at 0.5 before the overlapping
bursts were introduced.

### Four-burst presentation (arcade observation / project translation)

- **ARCADE OBSERVED / MANUAL COMPARISON** — Neal observes approximately four
  distinct burst patterns in rapid overlapping succession. Each later pattern
  appears to begin around halfway through the preceding one; they are not the
  same pattern repeated, and their overlap accounts for much of the perceived
  richness. Density 0.5 had the best individual-speck character before the
  four-burst presentation; density 2 gives the best overall brightness/richness
  with the current presentation.
- **ARCADE OBSERVED (targeted clean MAME frames)** — Chronological sample:
  0001, 0003-0008, 0012, 0020, 0025, 0032, 0050, 0075, 0090 and 0103.
  The effect develops from one central area into an asymmetric spread. The
  sampled frames do not confidently establish four distinct origins or map
  individual marks to four groups; no exhaustive 103-frame review was done.
- **ROM-BACKED** — State `$24` iterates 16 indexed parents, initializes
  coordinates to `$80`, seeds signed POKEY-derived movement, and drains/reuses
  slots after the `$010E` spawn counter reaches zero. The counter yields a
  64-tick spawn window. Graphic `$1F` selects two nonzero vector subrecords,
  `$47` and `$4A`, but neither these subrecords nor the state loop identifies
  four groups, staggered four-event timing, records per event or multiple
  origins. Reuse can produce later records but is not evidence for a four-burst
  schedule.
- **PROJECT TRANSLATION** — Four separate instances each retain 16 parent
  slots and the existing movement, bounds, spawn/drain and seeded-random
  behavior. They start at ticks 0, 32, 64 and 96: 32 ticks is half the
  ROM-inspired 64-tick spawn phase. Earlier instances keep advancing while
  later ones start. All instances use the existing `$80` center; no spatial
  offsets unsupported by the sample were added. Their seeded parent
  arrangements and deterministic burst-index speck rotations yield different
  procedural patterns. The density multiplier remains per burst; 0.5 affects
  mark count, not the existing 2.0-logical-pixel mark size. Colors remain the
  existing per-parent multicolor cycle, not fixed burst colors.
- **MANUAL ACCEPTANCE** — The current four-burst presentation and density 2
  are accepted as good enough for now. Exact fidelity may be revisited later;
  no further visual tuning is requested now. The project grouping/schedule
  remains distinct from the arcade observation and is not ROM-derived.

## Accepted leaderboard, HUD, and Game Over closeout (2026-12-18)

- **LEADERBOARD / ROM-BACKED:** Eight entries are ranked by descending score.
  Existing equal scores remain ahead of a newly inserted equal score, and
  initials entry uses three spinner-selected characters confirmed by Fire.
- **LEADERBOARD / PROJECT DECISION:** All eight entries persist across launches.
  Initials timeout preserves confirmed characters and fills unfinished
  positions with spaces. New factory stores use the corrected display order
  `EJD`, `DES`, `RRR`, `MPH`, `DFT`, `SDL`, `MJP`, and `BEH`; existing valid
  saved records are not automatically migrated.
- **LEADERBOARD / MANUAL ACCEPTANCE — PASS:** Neal confirmed qualification,
  post-game display, initials entry, persistence after relaunch, the accepted
  second-pass presentation, and intentional white highlighting of the current
  qualifying score. No functional leaderboard problems remain. Dates beside
  scores are deferred.
- **PRESENTATION / MANUAL ACCEPTANCE — PASS (2026-12-20):** The current green
  leaderboard score uses the accepted gameplay-score geometry, size, and
  placement. `SUPERZAPPER RECHARGE` and left-side development diagnostics use
  Tempest vector lettering, and the blue gameplay viewport border is disabled
  by default. These are accepted presentation decisions; the left-side
  diagnostics remain development-only.
- **HUD / MANUAL ACCEPTANCE — PASS:** The dynamic high score and initials now
  come from the active leaderboard. The rightmost high-score digit aligns with
  the current level number, visible spacing precedes initials, the active score
  uses its corrected left position, and single-digit Levels 1-9 have no
  leading zero. Neal stated that it looks perfect and no further HUD changes
  are needed.
- **GAME OVER TUBE / CORRECTION:** The Level 6 legacy Game Over projection
  exception was removed. Game Over now preserves the accepted active-gameplay
  canonical-shape transform without changing geometry, gameplay, or the
  accepted celebration.
- **GAME OVER TUBE / MANUAL ACCEPTANCE — PASS:** Neal accepted Levels 1-16 and
  the repeated-shape levels 22, 38, 54, 70, and 86. This does not claim that
  every production level was individually tested.

## Accepted leaderboard enhancements closeout (2026-12-26)

- **KEYBOARD INITIALS / MANUAL ACCEPTANCE — PASS:** A-Z selects the current
  initial case-insensitively without advancing. Enter confirms the current
  selection, including a spinner-selected letter, while spinner and Fire keep
  working through the same state. Keyboard/spinner input may be mixed. Enter
  does not exit during active initials entry and retains its established exit
  behavior afterward.
- **BLANK INITIALS / MANUAL ACCEPTANCE — PASS:** Every new entry session starts
  with three blank initials; prior sessions and existing records are never
  inherited as editable initials.
- **CAPACITY AND RANKING / PROJECT DECISION — ACCEPTED:** Leaderboard capacity
  is 15. Qualifying insertion preserves associated record data, shifts existing
  records downward, displaces only the lowest-ranked record at capacity, and
  preserves existing equal-score ordering. The eight ROM-backed default records
  remain factory history, while the renderer supplies additional blank ranks.
- **DATES / PROJECT DECISION — ACCEPTED:** Completed submissions receive the
  local calendar date in uppercase invariant `MMM-DD-YYYY` format. Dates persist
  across launches and remain attached to their records when rankings change.
  Legacy records with no date continue to load without migration and render a
  blank date column.
- **VALIDATION / ACCEPTANCE:** Candidate reports established 149/149 focused
  tests for keyboard entry and 95/95 focused tests for the expanded dated
  leaderboard, each with a successful Release build and `git diff --check`.
  Neal manually accepted the completed behavior on 2026-12-26, including blank
  initials, mixed input, ranked insertion, 15-entry presentation, dates, and
  persistence.

## Accepted attract-mode closeout (2026-12-19)

- **ROM-BACKED CONTEXT:** The original attract flow runs normal attract
  gameplay, then leaderboard and animated-title presentations, and Start
  interrupts it into normal play. The C# implementation is a
  recording-based **PROJECT TRANSLATION**, not a claim that it reproduces the
  ROM attract controller.
- **ROM-BACKED TITLE / PROJECT TRANSLATION:** The title uses ROM-derived
  rectangle and seven-letter TEMPEST vector geometry, the ROM-informed
  contraction/expansion/convergence state sequence, and Atari copyright text.
  C# maps each ROM display update to three fixed simulation ticks and maps ROM
  extents into accepted host presentation coordinates; those host mappings are
  project translations rather than ROM hardware emulation.
- **MANUAL ACCEPTANCE — PASS:** Attract mode starts immediately. The fixed
  recording order is Level 7, Level 1, Level 2, and Level 5, repeating after
  each complete cycle. Every presentation is silent, existing R/P Start keys
  interrupt it, qualification and initials entry still work after a real
  game, normal gameplay audio returns on Start, and completed player gameplay
  returns to the attract cycle. No new bugs or gameplay regressions were
  observed. The final white title, its three-second hold, and red PRESS START
  overlay were manually accepted. Representative recording, playback, speed,
  and invincibility command-line use was accepted; exhaustive option/combo
  testing is not claimed.
- **PROJECT-SELECTED RECORDINGS:** The demonstration order is selected by the
  project and is not an arcade sequence. The accepted Level 7 replacement
  starts with five lives and the accepted seed/duration; the Level 1, 2, and 5
  recordings retain their previous accepted content. Each recording remains
  subject to format, startup, starting-level, initialization, natural-endpoint,
  duration, and full-playback compatibility validation.
- **PROJECT-SELECTED TIMING / EXACT SEQUENCE:** 15 fixed black ticks, recording
  to its natural endpoint, 15 black ticks, 700 leaderboard ticks, 15 black
  ticks, natural title-animation completion, and a 180-tick/three-second
  hold on the final all-white title frame. The demonstration and attract
  leaderboard do not qualify scores, write the persistent leaderboard, or
  share input/random/game state with player play. Start preserves ordinary
  gameplay configuration while specialized recording/playback, headless, and
  diagnostic workflows retain immediate execution behavior.
- **PROJECT-SELECTED PRESS START:** A red vector `PRESS START` prompt is drawn
  during all four attract demonstrations only. It uses the existing vector
  font and is excluded from ordinary playback and every non-demonstration
  presentation.
- **AUDIO:** Entering or returning to attract clears pending output and mutes
  the demonstration and every attract presentation. Starting a player game
  clears pending attract output before unmuting, and the existing gameplay
  audio processing remains unchanged.
- **RECORDING CONTENT POLICY:** The accepted manifest stores each required
  filename, starting level/lives compatibility, and a normalized-content
  SHA-256 baseline. A fingerprint mismatch is a visible warning that includes
  the old/new fingerprint and available metadata, then functional validation
  continues. Missing, malformed, unsupported, incompatible, non-initializing,
  wrong-order, wrong-level, wrong-duration, or failing-playback recordings
  remain hard failures. Fingerprints are not updated automatically.
- **QUIT:** Window-close and Escape through Raylib's close request retain the
  existing application quit behavior during the attract flow. Enter has no
  application-exit action and remains available for leaderboard confirmation.
- **ACCEPTANCE STATUS:** Neal completed manual acceptance for the rendered
  title animation, natural completion, final-frame hold, PRESS START overlay,
  and complete attract flow. No additional gameplay acceptance is pending.

Random attract-recording selection, adaptive Test Player demonstrations,
machine-learning self-play, a shared C#/MAME autonomous controller, optional
leaderboard dates, and further enemy-firing timing investigation remain
separate deferred work. The accepted 20 Hz production firing cadence is
unchanged.

## Accepted adaptive Test Player attract-mode closeout (2026-12-26)

- **PROJECT IMPLEMENTATION DECISION:** Attract gameplay demonstrations now
  create a fresh accepted adaptive Test Player session instead of loading an
  attract-specific recording. Each cycle independently and randomly selects a
  Level 1-16 start; repeated selections are permitted. This is a C# project
  decision, not an original arcade ROM claim.
- **NORMAL GAMEPLAY:** Demonstrations use ordinary gameplay rules, damage,
  deaths, scoring, enemy behavior, and natural progression. Invincibility is
  disabled. Game Over remains terminal; there is no runtime timeout, hidden
  recovery, or change to the adaptive controller strategy.
- **HANDOFF:** A completed selected level includes the full tube exit and
  next-level approach. The Blaster's destination-level arrival is rendered,
  but active destination gameplay is not advanced before the established
  black transition and leaderboard continue.
- **PRESERVATION:** Existing coin/start interruption and attract audio-session
  behavior remain unchanged. Ordinary recording/playback infrastructure and
  command-line workflows remain supported; only obsolete attract-specific
  recording catalog wiring and output assets were removed.
- **VALIDATION / MANUAL ACCEPTANCE:** The implementation report records 134/134
  focused tests passed, all 16 starting levels received bounded validation,
  repeated selection and normal damage were covered, and the Release build
  completed with zero warnings or errors. `MANUAL ACCEPTANCE: PASSED` — Neal
  reported: "The implementation is perfect. It works as expected."

## Egg Terminology and Behavior

### What "Egg" Means

`Egg` is Mark Incitti's internal name for the tiny incoming enemy precursor seen traveling in distant space toward the far/lower rim of the web.

Do **not** interpret `Egg` as a literal egg-shaped enemy.

The expected visual/gameplay idea is:

1. A very small incoming object is visible in distant space beyond the far end of the tube.
2. Incoming objects move around in the distance while waiting to enter play.
3. An incoming object approaches the far rim/web.
4. At the web, the Egg/precursor hatches into its real enemy type.
5. On Level 1, that enemy type is a Flipper.
6. The resulting Flipper begins the normal established Flipper behavior.

This presentation matches the developer's recollection of original Tempest gameplay; current Egg rendering is producing the expected visual behavior.

### Incitti Egg Mechanics Used as Reference

Important Level 1 Egg concepts from `tempest.bmx`:

- Level 1 begins with a total enemy supply represented by 10 Eggs/enemies.
- Four Eggs are initially active; the remainder are held for later release.
- General enemy release timing uses 50 ticks on the first level setup.
- A newly created Egg begins at height `-10`.
- Incitti draws an Egg as a single Flipper-colored point.
- While roaming, Egg movement operates on an eight-update cadence and moves between edges while changing negative height.
- Roaming height is kept behind the web, roughly between `-20` and `-1` in the reference implementation.
- No more than two Eggs are intended to be in the hatching process simultaneously.
- An approaching Egg increases height toward zero.
- At height zero, the Egg hatches into an enemy.
- Level 1 enables Flippers while the later enemy categories are disabled, so Level 1 Eggs produce Flippers.

Our C# implementation may use deterministic policies where needed to keep automated tests repeatable, but the visible pacing should still resemble the arcade game.

### Egg Rendering

The current intended projection relationship is:

`projectedDepth = Level.Position + Level.Depth - (egg.Height * 20)`

Because roaming Egg heights are negative, the incoming point is projected behind/beyond the far rim.

Eggs are currently rendered as small red points. Do not invent literal egg artwork unless strong arcade evidence calls for it.

## Enemy Accounting Invariant

For the current Level 1 Egg/Flipper implementation, enemy accounting must remain coherent across release, hatching, kills, and lost lives.

Before enemies are destroyed, the conceptual total is always 10 across:

- Unreleased/reserve Eggs.
- Active roaming/approaching Eggs.
- Active Flippers produced by hatching.
- Destroyed enemies.

Hatching is a conversion, not a kill and not creation of an additional enemy.

Previously destroyed enemies must never reappear following player death.

Level completion must not occur merely because no Flipper is currently visible if reserve or active Eggs still exist.

## Level 1 Completion Goal

Historical prototype rule (superseded): completion required destroying all ten
enemies. Current Level 1 completion also permits the established all-rim clear:
after Eggs are exhausted, enemies reaching the rim resolve without kill score.
The current behavior and evidence boundaries are recorded in
`TEMPEST-BEHAVIOR-SPEC.md`.

The Level Complete, Game Over, score, and lives displays already exist and should be preserved while new gameplay systems are added.

## Automated Testing Policy

Automated tests are valuable but are not sufficient proof that graphical gameplay works.

Actual-production presentation tests that read mutable process-global
`Projection.K` or `Projection.ZOffset` must use the existing non-parallel xUnit
collection `Level 2 tests`. Preserve their output oracles; serialization
prevents cross-test projection-state interference without changing production
behavior.

The 2026-12-20 automated test-suite maintenance corrected 23 previously
failing tests without changing production gameplay. Artifact-generating tests
use isolated temporary directories, cadence-sensitive historical fixtures
declare their required cadence, A/B variants remain distinct, and the Level
200 HUD assertion matches accepted formatting. The 0.001-Hz values are
test-only fixture isolation, not arcade or production timing. The prior
current-worktree Release baseline passed 3,050 tests with zero failures or
skips. This closeout preserves the protected artifact safeguards and does not
claim the maintenance baseline is fully committed when corrections remain
inside unrelated untracked work.

The Egg feature demonstrated this clearly: an early implementation passed its test suite but initially produced no visible Eggs in the running game because runtime integration still required correction.

Therefore every significant gameplay feature needs both:

1. Headless logic tests.
2. Manual runtime validation in the actual Raylib game window.

Important test areas include:

- Spinner-independent pure simulation logic where practical.
- Shot-before-collision update ordering.
- Flipper pivot shootability.
- Safe player movement beneath a pivoting Flipper.
- Collision only at completed pivot.
- Death timing and lives.
- Enemy accounting.
- Egg roaming/hatching behavior.
- Level completion.

Do not write automated tests that require opening or controlling a Raylib window unless there is a deliberate future decision to add an appropriate integration-test harness.

## Manual Validation Checklist

After significant code changes, manually check:

1. Tube geometry and projection look unchanged unless the feature intentionally changes them.
2. Physical arcade spinner direction and sensitivity remain correct.
3. Cursor stays captured during gameplay.
4. Arcade fire button works.
5. Player shots move and render correctly.
6. Flippers climb correctly.
7. Flippers remain shootable on the rim and throughout pivots.
8. Blaster can pass beneath a pivoting Flipper safely.
9. Completed pivot into the occupied lane destroys the player.
10. Incoming Egg/precursor points appear in distant space and hatch into Flippers.
11. Lives, reset, Game Over, restart, and Level Complete remain correct.
12. Rendering remains smooth during rapid spinner movement and multiple enemies.

## External Gameplay Reference

A useful visual gameplay reference supplied during development is the YouTube video titled:

`TEMPEST (ARCADE - FULL GAME)`

URL:

`https://www.youtube.com/watch?v=AiTgA3ZOoSo&t=198s`

The user identified approximately 23 seconds as the beginning of Level 0 gameplay in that video. Use it as a presentation/gameplay reference, not as a substitute for source analysis or hands-on arcade knowledge.

## Git and AI-Agent Safety

Before large AI-agent changes:

1. Ensure the working tree is clean.
2. Make a known-good commit.
3. Instruct the coding agent not to commit or push.
4. Require `dotnet build`, `dotnet test`, `git diff --check`, and `git status --short` at completion.
5. Inspect every changed path before committing.
6. Manually run the game and validate behavior.
7. Commit only after manual validation succeeds.

A previous VS Code agent task accidentally created an unrelated root-level file with a malformed filename. It was removed in commit `597ca6b`. Future coding-agent prompts should explicitly prohibit scratch, memory, prompt, report, or task-wording files outside legitimate project paths.

## Important Development Principle

Do not blindly translate Incitti's implementation.

Use Incitti's code to understand mechanics and constants, then compare the result with observed arcade behavior. If a literal source interpretation produces behavior that conflicts with confirmed arcade behavior, investigate and preserve the arcade behavior.

The Flipper rim-collision timing is the current canonical example of this principle.

## Incitti rimit / Hurry-Up Development Milestone

Starting checkpoint: `37535eb`. Only the direct `--fuseball-test` and
`--pulsar-test` scenarios enable this source-derived mechanic. It does not add
normal level composition or progression, and is not arcade-verified hurry-up.

`TempestGame.HurryUp` is a read-only game-owned latch. Active play advances the
shared pulse clock, player/firing, shots and enemy bullets, then checks for
completion. If still playing, it releases and updates Eggs, removes ready Eggs
through hatching, updates enemies (including those hatchlings), checks player
collisions, latches hurry-up, then checks completion again. The trigger requires
zero reserve Eggs, zero active Eggs, and at least one active enemy below
`Level.Depth`. The below-rim predicate also guarantees an active enemy exists.
Post-update height matters: an enemy reaching the rim on this tick does not
qualify just because it was below the rim before its update.

The trigger tick's enemy updates use the previous latch value. The next active
tick is the first to use newly activated hurry-up. Pulsars hatch at zero and
reach height one on their hatch tick; Fuseballs hatch at zero and increment
their lateral counter on that tick. Tests pin the last approaching Egg's
39th/40th updates, ordinary trigger-tick behavior and next-tick effects.
If a collision begins PlayerDying on the trigger tick, the end-of-tick latch
does not activate: PlayerDying skips the remaining Hurry-Up/all-rim/completion
checks. A latch that was already active still freezes with the established
death policy.

The latch starts false, never unlatches during the same-level attempt, and
survives all 60 PlayerDying updates and ordinary fresh-Egg reconstruction.
Replenished reserve/active Eggs after life loss do not clear or recalculate it.
Re-entered enemies receive the existing latch from their first active update:
Fuseballs first double the climb term when they enter climbing; Pulsars first
redirect when they next evaluate a top-end decision. Full Game Over restart
and Level Complete replay clear the latch through level initialization.
Existing restart/replay score and lives policies are unchanged.

Fuseballs still consume the ordinary boundary random roll, then hurry-up
overrides descent with climbing. A climbing update adds the existing source
term twice before clamping (3.3 + 3.3 = 6.6 in this development wave).
Already-descending Fuseballs retain their original speed and duration rules.
Lateral cadence, retargeting, collision windows, score bands and four-frame
five-color animation are unchanged.

Pulsars still consume their top-end random roll, but hurry-up forces the
18-update lane pause / flip branch rather than the descending rim-pause
branch. It does not interrupt an existing pause/descent or alter mid-tube and
bottom decisions. Climb, descent and climbing flips remain one unit per
movement update. The 14-update rim pause, lane transfer, shared 181-update
oscillator, pulsing-lane collisions and existing rendering are unchanged.

Hurry-up itself neither removes nor resolves a unit, awards points, increments
destroyed count nor changes Egg totals. The separate all-rim completion
milestone below now takes precedence after Eggs are exhausted and every active
enemy reaches the rim; below-rim Fuseballs/Pulsars continue to trigger
Hurry-Up.

Automated validation: focused hurry-up/Fuseball/Pulsar selection 121 passed,
0 failed, 0 skipped; full suite 289 passed, 0 failed, 0 skipped. Solution build:
0 warnings, 0 errors. These are headless C# checks, not manual/arcade validation.
Run these separately for Neal's pending manual comparison:

```powershell
dotnet run --project src\Tempest.Game -- --fuseball-test --lives 10
dotnet run --project src\Tempest.Game -- --pulsar-test --lives 10
```

Observe exhaustion of both Egg sources, later boundary/top decisions, death
freeze and fresh-Egg re-entry, final-kill exit, and restart/replay. Exact arcade
trigger/timing, speed and random tuning remain unverified. The behavior
specification is intentionally unchanged pending implementation review,
automated validation and Neal's manual validation. No Super Zapper,
onrim-based exit, new levels, canflip, Tanker-carried Fuseballs/Pulsars, promoted
enemy bullets, new rendering or new scoring are included.

## Next Development Direction

After the Level 1 Egg/hatching milestone is fully validated and committed:

1. Preserve this document and update it with the resulting Git checkpoint and final automated test count.
2. Review Level 1 pacing against arcade gameplay.
3. Decide whether the next feature should be a missing Level 1 mechanic or the transition/zoom behavior after clearing the level before implementing later enemy categories.
4. Continue using small, manually verified gameplay milestones.

Do not begin later enemy types merely because scaffold files already exist. Introduce them according to verified Tempest level progression.

## Level 1 Clear and Exit Zoom

The final enemy kill now enters `LevelState.ExitDelay` on the same update,
provided all 10 enemies are destroyed and reserve Eggs, active Eggs and active
Flippers are exhausted. Shots are cleared. Firing, restart and enemy simulation
are ignored throughout the ordinary exit, with cursor capture unchanged.
Movement is frozen during ordinary ExitDelay, but remains available during
actual ExitZoom travel through the normal player movement path.

ExitDelay lasts exactly 21 subsequent updates. The transition update enters
`ExitZoom`; active zoom movement starts on the following update. The Blaster can
change lanes during travel, and the cleared tube and Blaster stay visible.

Player depth starts at 400, with projected depth computed as
`Level.Position + Level.Depth - Player.Depth`. Phase 1 reduces `Projection.ZOffset`
by 2 and player depth by 3 each update while the offset is at least -40. Starting
at 5, this takes 23 updates and leaves the offset at -41. Phase 2 increases
`Projection.K` by 2, adds another 2 when the updated K exceeds 100, and reduces
player depth by 3.2 each update. The existing claw proportions scale with depth;
normal gameplay retains its established shape and near-rim placement.

When player depth falls below 10, the game enters the existing `Complete` state,
restores K to 70 and ZOffset to 5, and displays the existing Level Complete text.
R replays Level 1 with normal depth, projection, Egg supply and exit counters;
the established replay score/lives behavior is preserved. No Level 2 or bonus
is implemented.

Automated validation: 54 headless tests pass, with no failures or skipped tests.
This includes exit eligibility, timing, phase changes, projection finiteness,
final-shot precedence, replay and the established gameplay regressions.
Manual visual validation is still required for recognizable cleared-level travel,
Blaster scale and lane alignment, zoom smoothness/framing, the final projection
restoration, message timing and physical spinner/cursor behavior after replay.

### Ordinary exit lane-control correction (2026-11-03)

Cause D: the ordinary exit had two gates absent from the working Spike exit:
Program discarded input during travel, and the simulation only advanced zoom.
Actual exit travel now polls input and reuses `UpdatePlayerMovement` /
`Player.MoveAlongTube`, without invoking ordinary firing. The final travel
update does not apply outgoing-tube movement after the approach handoff.

Focused coverage checks both directions of spinner, keyboard and controller
movement on Levels 1-3, exact delay/travel/projection progression, firing/restart
gates, and the normal approach. Level 4-5 movement, waiting and Spike
collision/reversal/retry remain covered and unchanged. All 686 solution tests
pass; the full build has no warnings or errors.

Neal manually accepted the correction on 2026-11-03: the Blaster can change
lanes during actual tube-exit travel on every implemented Level 1-5. Levels
1-3 now retain ordinary-exit lane control; Levels 4-5 retain their previously
working Spike/Avoid Spikes exit lane control. No new gameplay issue was
observed. This records acceptance of the C# correction, not new arcade fidelity.

## Spiker and Spike Development Milestone

Normal Level 1 remains Flipper-only with its validated input, collision order
and exit sequence. The explicit `--spiker-test` application argument selects a
development wave on the same geometry; it does not implement arcade progression.
Use `dotnet run --project src/Tempest.Game -- --spiker-test` to launch it.

The scenario starts height-60 spikes on all 16 lanes and uses the existing
ten-enemy Egg supply. Only Spikers and Flippers are eligible. Spiker selection
uses the source's negative-result bias, four-Spiker limit and active-enemies-plus-
Eggs restriction (reserve is excluded). Assigned Spiker speed is fixed at 3 for
this development wave: the fractional-argument coercion of BlitzMax's
`Rand(2.5,4.5)` is still unverified, so no claim of matching that distribution is
made. Tests inject Random to control selection and retreat decisions.

Spikers initialize without moving, build outward, and reuse their lane's spike.
The source-specific assignment `spike.Height = spiker.Height - 4` is preserved,
including possible brief shortening. Missing spikes are recreated at the
builder's current height. Retreat uses speed times 0.90 and returns one pending
Egg on removal, without a defeat or points. Spiker shots score 50; spike shots
score 1 and subtract 10 height, deleting at zero or below. Spikes persist through
builder death, retreat and life loss. Replay/full restart restores initial spikes.

Development-wave shot targets retain insertion order, including replacement
spikes created after their builders; they are not sorted by proximity. Normal
Level 1 retains its existing reverse Flipper collision scan. Spikers update in
creation order. The spiral follows the reference geometry and rotates 45 degrees
per simulation update (one update per displayed game frame); spikes are green
lines with white tips using the established projection.

Residual spikes do not count as enemies or block clear. This scenario uses the
first spike-enabled reference avoidance interval: 151 updates, followed by the
21-update delay and the established zoom. Movement and firing are allowed while
alive in those states; shots originate at current player depth. Locally, travel
processes depth, existing shots, spike hazards, then player input. A same-lane
spike with height greater than player depth triggers reverse zoom. The source's
K-minus-4/offset-plus-1 restoration and depth snap are preserved; the game always
waits for the full 60-tick life loss before retrying, rather than allowing a short
reverse zoom to cancel the loss. Spike-free Level 1 controls/timing are unchanged.

Automated validation: 81 tests passed, zero failed/skipped. Includes production
mixed-wave completion, insertion-order collisions, retreat accounting, spike
persistence, reverse-zoom retry/Game Over/replay, and finite render submissions.
The optional retreat bullet, other enemies, bonuses, audio and multi-level
progression are intentionally omitted. Manual comparison is still required for
spiral appearance/rotation, spike growth/damage feel, initial spikes, scoring,
avoidance timing and reverse-zoom presentation against original Atari Tempest.
Physical spinner, cursor capture, Flipper regressions and normal exit visuals
also require manual rechecking. Automated tests did not open a game window.

## Flipper Enemy Bullet Development Milestone

Historical implementation note: at this milestone, normal Level 1 was silent
and `--enemy-bullets-test` enabled a finite-ammunition Flipper model. That
movement-bound model was retired by the arcade firing correction below. The
flag remains a development seam in supported isolated scenarios. Examples:

```powershell
dotnet run --project src/Tempest.Game -- --enemy-bullets-test
dotnet run --project src/Tempest.Game -- --enemy-bullets-test --lives 10
dotnet run --project src/Tempest.Game -- --spiker-test --enemy-bullets-test --lives 10
```

The retired model assigned 1-3 bullet attempts and a 16-call timer. The retained
bullet starts on the firing lane at the Flipper's post-movement height, moves
outward by 3 per update, and expires only after exceeding depth 400. Same-lane
player collision requires
`Depth - bullet.Height < 8`; same-lane player shots hit when shot depth is
strictly below bullet height. Bullet hits award 25 points and do not alter enemy
accounting. Bullets remain frozen through the death animation and are cleared on
life reset; they are also cleared when exit starts.

Development shot collision dispatch uses explicit insertion order: hatching
adds a Flipper to the test target list; bullets append when created. Thus a
Flipper precedes its bullets in a collision tie. Normal Level 1 retains its
existing reverse Flipper-only collision path. Player/Flipper movement, firing,
projection and exit behavior are unchanged. Bullets render as distinct white
radial lines using projected size based on 6 units and rotate 15 degrees per
simulation update.

Automated validation: 111 headless tests passed, zero failed/skipped. Manual
comparison remains required for Flipper bullet cadence/ammunition, visible scale
and speed, rim hit reach, score display and arcade hit feel. The original source
is an engineering reference, not confirmation of arcade accuracy.

## Tanker Cargo Development Milestone

Normal Level 1 and `--spiker-test` remain unchanged. The mutually exclusive
`--tanker-test` scenario creates exactly one deterministic Tanker from original
Egg slot 0; the other nine original slots hatch as ordinary Flippers. Run it with:

```powershell
dotnet run --project src/Tempest.Game -- --tanker-test --lives 10
```

The Tanker is fixed to its hatch lane, starts at height 10, carries two latent
Flipper units, and now uses the C2-corrected reference-tier climb speed of 1.75
(the original milestone used the unsupported 1.85 approximation). It releases
only after updated height exceeds 385. Natural release awards no Tanker score;
shooting the Tanker requires same lane and shot depth strictly below its height,
consumes that shot, awards 200, and releases live cargo. Neither path changes
ordinary Flipper behavior. Cargo appears on opposite adjacent lanes at release
height, starts in the existing Flipping state with calculated geometry and
opposing directions, and advances beginning on the next simulation update.

Tanker mode keeps a separate original-slot ledger and materialized cargo-unit
ledger; it does not change `Level.EnemyTotal`, normal `EnemiesDestroyed`, or the
normal/Spiker ten-unit invariant. Original slot 0 is stable across resets. Before
release it returns as one Tanker Egg after a life loss, still carrying two latent
units. After release the Tanker slot stays resolved and surviving cargo snapshots
return as pending cargo Flippers, not Eggs. Level clear waits for every original
slot and materialized cargo unit to resolve, and for all active/pending entities
to be gone. The Tanker HUD separately displays unresolved original slots, cargo
units (including latent cargo) and active objects.

The shared development shot list retains insertion order: a Tanker is tested
before cargo appended after its destruction; the consuming shot cannot hit those
new children. Normal Level 1 keeps its existing collision path. Existing
Flipper-fired bullets can be explicitly enabled with
`--tanker-test --enemy-bullets-test`; this does not enable Tanker-fired bullets.
Tanker bullets, Super Zapper, zap timing, stillborn cargo, other carrier types and
full progression are deferred.

Automated validation: at the completion of the Tanker cargo milestone, 142 headless
tests passed, zero failed/skipped (per the Tanker implementation report; later
milestones changed the suite total). Manual
arcade comparison remains required for Tanker geometry/color/scale, climb speed,
release point, child placement and pivot appearance, score/pacing, player danger,
and reset/exit presentation. This scenario uses an intentionally deterministic
slot and cargo-side choice; it is a development test, not normal arcade progression.

## Flipper Enemy Bullet Development Milestone

Historical implementation note: normal Level 1 was then silent and the opt-in
`--enemy-bullets-test` flag enabled a finite-ammunition Flipper model. That
movement-bound model was retired by the arcade firing correction below. The
flag remains a development seam in supported isolated scenarios. Examples:

```powershell
dotnet run --project src/Tempest.Game -- --enemy-bullets-test
dotnet run --project src/Tempest.Game -- --enemy-bullets-test --lives 10
dotnet run --project src/Tempest.Game -- --spiker-test --enemy-bullets-test --lives 10
```

The retired model assigned 1-3 bullet attempts and a 16-call timer. The retained
bullet starts on the firing lane at the Flipper's post-movement height, moves
outward by 3 per update, and expires only after exceeding depth 400. Same-lane
player collision
requires `Depth - bullet.Height < 8`; same-lane player shots hit when shot depth
is strictly below bullet height. Bullet hits award 25 points and do not alter
enemy accounting. Bullets remain frozen through the death animation and are
cleared on life reset; they are also cleared when exit starts.

Development shot collision dispatch uses explicit insertion order: hatching
adds a Flipper to the test target list; bullets append when created. Thus a
Flipper precedes its own bullets in a collision tie. Normal Level 1 retains its
existing reverse Flipper-only collision path. Player/Flipper movement, firing,
projection, and exit behavior are unchanged. Bullets render as distinct white
radial lines using projected size based on 6 units and rotate 15 degrees per
simulation update.

Automated validation: 111 headless tests passed, zero failed/skipped. Manual
comparison remains required for Flipper bullet cadence/ammunition, visible scale
and speed, rim hit reach, score display, and arcade hit feel. The original source
is an engineering reference, not confirmation of arcade accuracy.

## Tanker Cargo Development Milestone

Normal Level 1 and `--spiker-test` remain unchanged. The mutually exclusive
`--tanker-test` scenario deterministically assigns original Egg slot 0 to one
Tanker; all other original slots hatch into ordinary Flippers. Run it with:

```powershell
dotnet run --project src/Tempest.Game -- --tanker-test --lives 10
```

The Tanker is fixed to its lane, starts at height 10, carries two latent Flippers,
and now uses the C2-corrected reference-tier climb speed of 1.75
(the original milestone used the unsupported 1.85 approximation). It releases only after
updated height is strictly greater than 385. Natural release awards no Tanker
score. A same-lane shot strictly below its height destroys it for 200 points and
releases the same two live Flippers. Children start at release height on opposite
adjacent lanes, in Flipping state with calculated geometry and opposing
directions. Their first update is deferred to the next tick.

Tanker mode adds a separate original-slot/cargo ledger and does not change
`Level.EnemyTotal`, `EnemiesDestroyed`, or the existing normal/Spiker accounting
invariants. Before release, a Tanker survivor returns as one Egg with two latent
cargo units. After release, the Tanker slot stays resolved and each surviving
cargo Flipper is restored as pending cargo, not an Egg or another Tanker. Clear
requires all original slots and materialized cargo units resolved and no active
or reserve entities. Tanker HUD rows distinguish unresolved ORIGINAL slots,
latent/materialized CARGO units, and ACTIVE entities.

Shot targets in tanker mode use the existing development insertion order. Tanker
is inserted when its Egg hatches; released cargo appends after carrier removal.
The consuming shot cannot hit newly created children. Normal Level 1 retains its
existing collision path. The isolated Tanker diagnostic's
`--enemy-bullets-test` option arms Tanker firing but does not enable Flipper cargo
firing. In natural production Levels 1-5, Tanker-created bullets share the global
active-shot pressure and capacity used by the Flipper firing phase. Exact arcade
Tanker firing integration remains deferred.

Automated validation: at the completion of the Tanker cargo milestone, 142 headless
tests passed, zero failed/skipped (per the Tanker implementation report; later
milestones changed the suite total). Manual
comparison remains necessary for Tanker line-art appearance, color and scale,
climb speed, release timing, cargo placement/pivots, player danger, score and
death/reset/exit presentation. This is a deterministic development scenario, not
normal Level 3 arcade progression.


## SUSPECTED / NOT YET REPRODUCED: converging rim Flippers

Reported by the project owner: two Flippers on the rim approaching each other from
opposite directions may converge on the same lane and stay synchronized, so they
look like a single Flipper. The original Atari game is reported not to do this.
This has NOT been reproduced in the C# game and NOT source-analyzed against Incitti
or the arcade. No gameplay change has been made. Investigate (reproduce first,
then compare with Incitti's pivot lane selection) before changing behavior.

## Super Zapper implementation milestone

Implemented after checkpoint `587b9e3`. Super Zapper is enabled in normal
Level 1 and all existing development waves. Space and right mouse use
edge-triggered input separate from held fire. `SuperZapperSystem` owns two
charges and the 60-display-step flash. Initial setup, Game Over restart and
Level Complete replay restore two charges; ordinary life loss preserves the
remaining charge. No charge counter or icons are drawn.

The shared `Enemy.TryZap` contract rejects by default. Flipper, Tanker,
Spiker, Fuseball and Pulsar accept/reassign the base-owned countdown;
EnemyBullet remains unaffected and Spike is not an Enemy. The game enumerates
development entities in their existing insertion order (including rejected
bullets) and uses Flipper creation order in ordinary Level 1, without changing
the reverse Level 1 shot scan. Strength 2 gives accepted targets 4, 6, 8, ...
updates and starts the flash even if all targets reject. Strength 1 follows the
literal Incitti loop: shortest circular distance on the 16-lane tube (direct
distance if non-continuous), strict `distance < bestDistance + 2` gate, then
strictly greater height, strictly smaller distance, or strictly greater source
type number. This preserves the source's executable type comparison even
though its nearby comment says “same d.” The selected target gets delay 4;
with no eligible target the charge is consumed without starting a new flash.

Activation precedes shots and enemy updates. Shots therefore resolve pending
targets first; otherwise every active enemy continues its ordinary behavior
on earlier countdown updates, while expiry resolves and skips behavior on that
visit. Flipper/Pulsar award 150/200, Spiker awards 50 without changing its
persistent spike, and Fuseball uses expiry-height `KillScore` plus its existing
score popup. Enemy bullets continue their existing movement/collision rules.
The former blue/Tanker-magenta whole-web flash was a project presentation, not
an Atari-ROM-derived color rule.

**MANUAL ACCEPTANCE: PASS.** Neal manually tested the corrected Super Zapper
visual presentation and reports that it is very good. No further visual or
gameplay changes are needed; treat this presentation as accepted project
behavior.

**ROM-BACKED:** While `zap_running` is positive, unoccupied longitudinal rails
use `phase = timectr & 7`, `index = phase == 7 ? 1 : phase`, yielding the
repeating slot sequence `0,1,2,3,4,5,6,1`. The phase is the free-running global
time counter, not activation-relative; activation does not restart it, so the
first visible slot depends on the current counter phase. Pulsar lane handling
has precedence, occupied Blaster boundaries remain slot 1 (yellow), and the
active Super Zapper slot is used otherwise. Near/far circumferential rim
connections retain normal slot 6; player and enemies retain their ordinary
colors. Normal rail selection returns when the presentation is inactive. Both
successful Super Zapper presentations use the same color-selection rule.

**PROJECT TRANSLATIONS:** C# maps slots 0-6 to existing white, palette-0
Blaster yellow, green, red, cyan, magenta and blue. The available ROM listing
omits the packed palette bytes at `$c1fd` as `.chunk 8`; exact Atari RGB values
remain UNKNOWN, and these mappings are not literal ROM-derived RGB values.
The existing 60-display-step presentation envelope and all Super Zapper
gameplay semantics remain unchanged. The global display phase continues during
death even though enemy timers and movement remain frozen.

Tanker zap expiry resolves the original slot as destroyed for 200, then
converts its two latent units into distinct unresolved cargo IDs. Each child
uses the source-adjacent lane/direction and normal Flipping geometry at carrier
height, receives an eight-update timer, and starts that timer on the next
simulation tick. This identity transfer does not change standard
`EnemiesDestroyed`; completion remains blocked until both cargo IDs resolve.
Ordinary shot and natural release still preempt a pending carrier zap using
their established outcomes. Death before carrier expiry restores the
unresolved slot as a Tanker Egg with latent cargo. Death after expiry restores
only unresolved materialized IDs as fresh cargo Eggs; resolved children and
earned score remain resolved. Repeated death/re-entry tests preserve IDs.

One source/project difference is retained deliberately: Incitti randomizes
the initial Tanker cargo side, while the C# development release path chooses a
deterministic first side. This deterministic orientation remains a C#
development decision. Incitti's literal release geometry pivots cargo inward
toward the Tanker lane, but Neal's arcade observation is stronger for the
visible result: both children survive the Tanker shot and appear on distinct
lanes other than the Tanker's. C# therefore uses an outward initial pivot to
keep the former Tanker lane out of both children's immediate collision paths;
the exact intermediate arcade route remains unknown. Below-rim pivots retain
their release direction, and cargo resumes player-directed pursuit at the rim.
Deferred child activation is likewise a project decision because static source
inspection cannot establish whether appended children update in the same pass.
No other contradiction required a design change. Super Zapper details are
**REFERENCE VERIFIED** against Incitti only and are not **ARCADE VERIFIED**.
`TEMPEST-BEHAVIOR-SPEC.md` remains unchanged pending implementation review and
Neal's manual validation.

Automated validation: focused Super Zapper tests 29 passed, 0 failed,
0 skipped; the full suite 318 passed, 0 failed, 0 skipped; solution build
0 warnings, 0 errors. These checks are headless. For manual comparison, run:

```powershell
dotnet run --project src\Tempest.Game -- --lives 10
dotnet run --project src\Tempest.Game -- --spiker-test --lives 10
dotnet run --project src\Tempest.Game -- --tanker-test --lives 10
dotnet run --project src\Tempest.Game -- --fuseball-test --lives 10
dotnet run --project src\Tempest.Game -- --pulsar-test --lives 10
```

Check Space/right-mouse press edges, both charge behaviors, delayed scoring
and ordinary movement, bullet/spike immunity, Tanker stillborn cargo and
re-entry, death charge persistence, restart/replay recharge, and the 60-step
tube flash while preserving Pulsar overlays, spinner feel, cursor capture,
Hurry-Up and existing exit behavior. Manual and Atari comparison remain
pending; audio, charge HUD, new enemy types, Level 3 and broader campaign
progression remain out of scope.

## Tanker-cargo direction correction

The post-Super-Zapper manual validation passed all five existing scenarios.
Separate Tanker-mode testing exposed that released cargo Flippers retargeted the
Blaster during below-rim pivots. The C# correction changes only Tanker-cargo
movement: children continue in a fixed direction through below-rim
pivot/pause cycles and resume player pursuit at the rim. Below-rim cargo pause
updates retain the source's one-unit climb; the deterministic side choice and
deferred activation remain project decisions. Normal Flipper movement, cargo
identity/accounting, eight-update stillborn timers, Super Zapper behavior,
Hurry-Up and completion rules are unchanged.

Neal verified that Atari Tanker cargo does not dynamically track the Blaster
below the rim. Follow-up manual testing found that children could disappear
after a Tanker shot. A deterministic test reproduced a lingering second shot
hitting a child because the first correction's inward destination made the
former Tanker lane part of both cargo collision paths. Neal established that
both children should survive and emerge on different lanes other than the
Tanker's. C# now chooses outward initial pivots; this is a project decision,
not an Incitti-derived route or a claim about the full arcade sequence. Exact
intermediate lanes and timing remain uncertain, and the behavior specification
remains unchanged pending validation of this final geometry.

Automated validation of the follow-up geometry is recorded in
`AI-Logs/Reports/2026-10-30-tanker-cargo-direction-correction-report.md`.
Manual validation of the final cargo geometry remains pending.

## All-rim completion implementation milestone

Implemented after checkpoint `7f6c776`. Neal's observation that exhausted
reserve/incoming Eggs plus all remaining enemies at the rim permit exit is
**ARCADE VERIFIED**. The C# cutoff (`Height >= Level.Depth`, currently 400),
the state-agnostic enemy set, exact update/tick ordering, pending-zap
disposition, and permanent rim-clear handling across Spike reverse/retry are
**REFERENCE VERIFIED / PROJECT DECISION**, not arcade-verified details.
The behavior specification was unchanged at this implementation checkpoint;
its later history records Neal's broad manual validation.

The single qualification check runs only in `Playing`, after Egg release,
Egg update/hatching, enemy/zap updates, pending cargo activation, and all
player/enemy/bullet/spike collisions. It requires no reserve Eggs, active Eggs,
pending cargo Eggs, unresolved latent cargo, or unrepresented Tanker identity;
at least one active Flipper, Tanker, Spiker, Fuseball or Pulsar; and every such
enemy at or above the rim. Enemy bullets and Spike hazards are excluded. The
existing early kill-all check remains after shots/bullets, preserving
same-tick shot-kill behavior.

Normal `EnemiesDestroyed` remains kill-only. `EnemiesRimCleared` separately
tracks non-kill outcomes, `RemainingEnemies` subtracts both dispositions, and
death/retry reconstruction does not recreate rim-cleared units. Tanker
original slots and cargo IDs have distinct rim-cleared sets; latent and queued
cargo fail closed, and aggregate resolved counts remain distinct from
score-bearing killed counts. Rim clear awards no points, creates no Fuseball
kill popup, preserves already-earned score, removes pending zap targets before
future score can resolve, and enters the existing ExitDelay or Spiker
AvoidSpikes path. Spikes remain persistent hazards; the Super Zapper flash
continues through exit. Below-rim Fuseball/Pulsar Hurry-Up remains unchanged,
and an existing latch does not block all-rim exit.

Historical checkpoint validation: all-rim/Hurry-Up 41 passed,
Tanker/accounting 57 passed, Super Zapper 31 passed, Spiker/exit 50 passed;
the full suite had 330 passes and the build had no warnings or errors. Neal
later manually confirmed broad all-rim behavior in all five listed scenarios.
Exact thresholds and internal policies remain scoped as
REFERENCE VERIFIED / PROJECT DECISION in the behavior specification.

Manual validation commands:

```powershell
dotnet run --project src\Tempest.Game -- --lives 10
dotnet run --project src\Tempest.Game -- --fuseball-test --lives 10
dotnet run --project src\Tempest.Game -- --pulsar-test --lives 10
dotnet run --project src\Tempest.Game -- --tanker-test --lives 10
dotnet run --project src\Tempest.Game -- --spiker-test --lives 10
```

Neal later manually confirmed the broad all-rim behavior in each listed
scenario. Exact thresholds, update ordering, pending-zap handling, accounting
and Spike-retry rules remain reference/project details as scoped in the
behavior specification. The commands remain useful as a regression checklist.

## Level 1 configuration groundwork

`LevelConfiguration.Level1` describes internal/displayed identity 0/1,
board/palette 0/0, closed Level 1 geometry, player start, ten-unit supply,
Egg pacing, standard exit policy and Flipper-only composition.
`LevelConfiguration.Level2Square` is the single immutable production Level 2
configuration; `--level2-test` selects that same object for direct development
access. Production Level 2 now enforces a maximum of four concurrently active
Flippers, with the original 12-unit supply. Four is **ROM-LISTING-BACKED /
REV-2-BINARY-CONFIRMED** across Easy, Medium, and Hard. Keeping blocked ready
Eggs in C#'s existing `ReadyToHatch` state is a **PROJECT TRANSLATION**, not
the literal ROM pending-entry implementation or timing. The former
`--level2-four-flipper-cap-test` controlled comparison is removed; its
accepted policy applies to normal campaign, generic `--level 2`, death/re-entry
and production recording/playback startup. The separate ROM `max_enm` gate
remains unimplemented; its value six compares inclusively and is not a strict
six-object cap.

The canonical Level 2 object retains board 1/palette 0, the closed 16-lane
square, 12-unit supply, Flipper-only composition, and the validated B1/B2
hinge/canflip path. Four starting Eggs, eight reserve originals, release and
approach timing, canflip/movement, firing and the two-shot bullet lifecycle,
the 50-active-tick reserve release and Egg approach cadence, 2.5 rim-speed
calibration, collisions, scoring, lives, Super Zapper, death/re-entry, and
rendering/audio remain unchanged. Production recordings use the existing
schema and inherit the current production simulation without cap metadata.
Accepted production Level 1 remains frozen; Levels 3-8 are unaffected.

## Level 2 production four-Flipper maximum (2026-11-09)

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Level 2's maximum is four
active Flippers, unchanged across Easy, Medium, and Hard. Below-rim and rim
Flippers both count until ordinary active-object removal; a delayed Super
Zapper target continues to occupy its slot.

**PROJECT TRANSLATION:** The production hatch path checks the authoritative
active Flipper collection before invoking the ordinary hatch factory. At four
active Flippers, an eligible Egg stays in `ReadyToHatch`, unresolved, and
unrerolled until an existing lifecycle removes an active Flipper. It is not
destroyed, returned to reserve, rim-cleared, scored, or replaced, and waiting
consumes no repeated hatch randomness. Release and approach continue at the
accepted cadence. No update may transiently create a fifth Flipper. This is
not a claim about the ROM's literal pending-entry data structure or timing.

The 12-unit supply, four starting Eggs, eight reserve originals, 50-active-tick
reserve release, four-Egg queue, two approaching/ready Egg maximum, 50-active-
tick approach-selection interval, Egg update cadence and lane sequence remain
unchanged. Individual Flipper canflip direction/destination latching, pivot
geometry, movement, collision, shot ownership and randomness remain unchanged.
Firing, two-shot capacity, 77-tick C# holdoff, bullet visibility/collision,
2.5 rim-speed calibration, rim pursuit, death/re-entry, Zapper scoring and
resolution, accounting, completion, Level 2-to-3 progression, and recording
schema remain unchanged. There is no global active-enemy gate; do not infer a
strict six-object ceiling from the ROM `max_enm` value.
The manually accepted Level 2 canflip behavior and ordinary visible enemy
bullets remain intact. Existing recording files play back without error.
Broader concurrency work for later levels requires separate investigation and
manual acceptance; no global ROM active-enemy gate is implemented.

Neal manually compared normal production Level 2 with the diagnostic and
**passed the four-Flipper result strongly**: fewer simultaneous Flippers,
pivots, converging threats and grouped rim arrivals; more useful breathing
room; continued dangerous rim pursuit and normal visible enemy bullets; and
all 12 obligations still entering without an artificially sparse wave. The
promoted normal-production Level 2 also passed manual gameplay acceptance and
feels much closer to the original arcade. Canflip remains accepted, and
existing recording files play back without error. Production Level 2 is
**MANUALLY ARCADE-FIDELITY ACCEPTED**.

The small deep-end mark sometimes visible while an Egg is cap-blocked is the
actual unresolved Egg in `ReadyToHatch` at height zero:
**EXPECTED/HARMLESS PROJECT PRESENTATION**. Do not hide, move, remove, or
prematurely hatch it for appearance. Neal's possible memory of seeing
something similar is **VAGUE ARCADE RECOLLECTION / UNVERIFIED**. A pending
object could be consistent with the arcade, but if so might be rare in
ordinary play because destroying active enemies opens capacity before an Egg
remains visibly blocked for long. This is not arcade verification or evidence
that the C# mark or waiting-object model matches the original. If this
presentation becomes common or conspicuous on future production levels,
revisit it separately (**DEFERRED**).

Normal play advances from Level 1 and Level 2 only after successful standard
ExitZoom travel updates the player to depth below 10. Wave clear, ExitDelay,
death, Game Over and Spiker reverse/retry do not advance. The existing
fresh-wave initializer installs Level 2 or the existing
`LevelConfiguration.Level3Mixed` at the successful progression commit,
resetting projection and Super Zapper to two charges/zero flash while carrying
score and current lives. It enters a distinct approach state rather than
ordinary `Playing`; gameplay is frozen while the incoming tube approaches.
At arrival the established gameplay projection is restored exactly, and
ordinary simulation starts on the next step. No level bonus, bonus life,
source `startbonus`, Begin/Ready presentation, entry-position shift or audio
is implemented. These are presentation/economy omissions, not
arcade-equivalent behavior.

The shared approach permits rim movement by spinner, keyboard and left
gamepad stick, but suppresses player fire and Super Zapper. The accepted
ROM-backed replacement uses eight depth-driven star slots and a 54-logical-
update incoming approach distributed over 157 deterministic presentation
ticks. The 960-unit host depth mapping and star projection scale are project
translations, not arcade measurements. Automated checks cover all natural
edges and exact ordinary projection restoration. Neal manually accepted the
current presentation during normal campaign play: no ExitZoom handoff
discontinuity, projection flash, wrong board, Blaster jump or new problem was
observed. This is qualitative acceptance of the current C# implementation, not
exact verification of host timing, scale or projection trajectory.

Natural Level 3 now progresses to Level 4 after the accepted ledger reports
all original and cargo obligations resolved and successful exit travel
completes. Natural play and `--level4-test` use the same Level 4 production
configuration and gameplay; the diagnostic remains isolated. Level 4 is
temporarily terminal because Level 5 is not implemented. R from natural Level
4 completion or Game Over starts a fresh Level 1 campaign with reset score and
configured starting lives; diagnostic replay/Game Over restart return to
Level 4. Score and remaining lives carry into natural Level 4. Fresh setup
resets Super Zapper state and installs the configured starting Spikes, which
remain separate from the 17 enemy identities. Direct `--level2-test`,
`--level3-test`, and `--level4-test` do not enable campaign progression.
Spiker, Tanker, Fuseball and Pulsar development scenarios remain terminal and
replay their own launch scenario. Ordinary death reconstructs the existing
`Level`, preserving its configuration and resolved outcomes.

Neal manually accepted the visible natural Level 1 -> Level 2 -> Level 3
progression and the earlier Level 3 terminal/restart policy at C4. D2 changes
that policy to Level 3 -> Level 4; Neal subsequently manually accepted the
full natural Level 1 -> Level 2 -> Level 3 -> Level 4 campaign. This accepts
visible behavior, not hidden implementation details or new arcade evidence.
The accepted approach presentation and project timing are unchanged.

Definitions distinguish 16 ordered vertices from playable lanes: the current
closed Level 1 has 16 of each, while a geometry-only open-definition fixture
has 16 vertices and 15 lanes. This does not claim full open-tube gameplay.
The current four-Egg cap, release cadence and deterministic sequences are
project decisions, not literal Incitti behavior.

Fresh initialization detaches the old `SpikeCreated` callback and binds one
callback to the replacement runtime. The random source and shared pulse phase
continue across fresh replay as before; Fuseball animation resets on fresh
initialization and carries through life reconstruction. No behavior-spec
change or progression assertion was made for this groundwork.

## Isolated Level 2 square/canflip test

`--level2-test` is **DEVELOPMENT ONLY** and selects a closed 16-lane square
definition, board index 1, palette 0 and configured supply 12. It uses the
existing `Level` runtime and fresh-wave installation path. B1 established the
square endpoint-hinge geometry with canflip disabled. B2 enables ordinary
Flipper canflip only through this installed configuration; Level 1 retains
straight climbing and its legacy rim geometry and direction policy.

**REFERENCE VERIFIED**: the first climb adds 2, enters a zero-duration lane
pause, attempts firing, then samples the Blaster lane. The next update adds
1 and starts an adjacent pivot. Turning adds 8 degrees and 2 height; completed
turns pause for 21 updates below the rim or 24 at the rim. Below-rim pauses add
1 height and retain the initial direction across successive turns. Literal
Incitti Flippers resample at every rim-pause expiry, but Neal's later arcade
observation establishes that Flippers on the currently implemented closed-rim
Levels 1-4 do not reverse after commitment when the Blaster crosses behind.
This does not establish a universal later-level pursuit rule. The C# correction
therefore latches the first selected rim direction for current closed-rim play;
its exact first-selection tick remains a project decision. Future open-tube
endpoints may legitimately require reversal; that behavior remains deferred.
Same-lane ties use the existing injected
random source; signed antipodal choices follow Incitti. Bullet attempts occur
on climbing and pause expiry, not during turns. Bullets remain separately
opt-in, with the existing 1-3 ammunition and 16 timer.

**PROJECT DECISION**: preserve B1's clamped height, source-anchored hinge
representation, two-lane pivot shot acceptance and completed-pivot safety.
Incitti can briefly overshoot depth, assigns its lane at pivot start, accepts
shots only on that destination, and can kill before angular completion.
A lane pause newly reaching the occupied rim signals arrival; merely moving
under an already-paused rim Flipper does not introduce a new collision policy.
The shared literal direction helper was extracted from Pulsar without changing
its behavior. At this B2 checkpoint, Level 1 still used its legacy turn
geometry; C1.5 later replaced it with the shared directed endpoint geometry.
That geometry and its inward-pivot correction were manually accepted by Neal
on 2026-10-31 as recorded in the C1/C1.5 section below. Tanker cargo keeps
its separate direction and 24-update below-rim pause.

Neal completed B2 manual validation on 2026-10-31. **ARCADE VERIFIED**:
below-rim lane changes broadly resembled Atari Level 2; straight-side and
corner flips looked mechanically sensible with no snapping or wrong-lane
landing. Active transitions did not visibly retarget halfway through after
Blaster movement; later transitions may respond to its then-current position.
Below-rim transition geometry was not lethal, and rim pursuit and completed-
pivot behavior remained normal. No crash occurred and the B1 completed-pivot
renderer crash did not recur.

These observations do not measure the exact 8-degree increment, 21/24 pauses,
random/tie rules or call ordering, tick boundaries, height increments, endpoint/
radial math, numeric shot band or internal state representation. Those remain
**REFERENCE VERIFIED** or **PROJECT DECISION** as applicable. Passing tests
still proves C# contracts, not arcade fidelity. The prior qualitative
observations covered isolated Level 2 gameplay, not the end-to-end natural
transition or its setup.

### Natural Level 1-to-Level 2 manual validation

On 2026-10-31, Neal manually ran:

```powershell
dotnet run --project src\Tempest.Game -- --lives 10
```

He confirmed the normal Level 1 tube exit leads directly into the square Level
2 without an intervening Level Complete/R pause. The displayed identity
changed, square geometry appeared immediately, score and current remaining
lives carried unchanged, four initial Eggs were visible, the wave had 12
units, Super Zapper had two usable charges, and validated square/canflip
behavior remained normal with no observed regression. In the observed run,
10 starting lives became 8 after two Level 1 deaths and Level 2 started with
8; this example is not a fixed life-count rule. These broad observable results
are **ARCADE VERIFIED** within Neal's manual comparison. Exact transition
ticks were not measured.

Do not promote implementation details to arcade observations: the exact
`Player.Depth < 10` commit boundary, update ordering, fresh-runtime and
accounting reset, exact Super Zapper recharge/flash timing, Egg setup
sequencing, player start offset, callback/list cleanup and projection reset
remain **REFERENCE VERIFIED / PROJECT DECISION** as applicable.

### Atari between-level approach

Neal reports that after the Blaster exits a tube, Atari shows a brief
first-person approach through space toward the next tube. The next tube starts
small and distant and grows as the player approaches; the Blaster is visible
on the distant rim and spinner movement moves it around that rim during the
approach. Combat/enemy engagement begins after arrival. This is
gameplay-relevant because rim movement remains interactive. The C#
implementation uses a separate approach state for natural production edges,
freezes the fresh incoming wave, preserves rim movement, and suppresses fire
and Super Zapper. Neal has manually accepted the combined perspective and
starfield presentation and requested that it be retained without further
visual tuning. The recreation seeks convincing, personally accepted arcade
fidelity with reasonable compromises, not frame-perfect equivalence.

**ARCADE VERIFIED / direct visual evidence:** supplied Atari frames show many
tiny point stars (not streaks), blue early-level stars, a distant growing tube,
its tiny rim Blaster, diminishing stars and exact `SUPERZAPPER RECHARGE`
wording. **Neal's direct arcade observations:** stars start around halfway
through current-tube exit; exits 1-4 are blue and exit 5 onward mixes white,
red, green and blue; stars vanish shortly before arrival; spinner moves the
tiny Blaster. His approximately four-second journey target and 30-45-degree
elevated impression are qualitative, not measured numeric timing or pitch.

**ROM-BACKED (implementation):** transition stars use the four cumulative ROM
cloud programs with 23, 20, 21 and 20 point commands in the eight-slot
`1,2,3,4,1,2,3,4` sequence. Slots use the ROM's initial depths, seven-unit
decrement, propagation, recycling, recycle-disable, and whole-cloud expiration
rules. The approaching tube consumes the ROM's 54 logical `$18` depth updates
and keeps the incoming geometry, rim Blaster, and spinner movement active.
Canonical tube geometry is shared by the 16-shape cycle; destination palette
selection remains independent on the 16-level palette cycle.

**PROJECT TRANSLATIONS (manually accepted):** 54 ROM approach updates are
distributed over 157 deterministic C# presentation ticks. Together with the
ROM-threshold exit activation, this retains the approximately four-second
accepted transition. The ROM `$500` depth span maps to the existing accepted
960-unit host offset, and the ROM star camera/scale are represented by a
positive 24-unit distance and transition-only scale 70. The incoming tube uses
ordinary geometry with transition-specific projection; ordinary gameplay
projection remains unchanged. Host RGB values continue to use the project's
existing palette-role translations. These timebase, projection and RGB choices
are not claimed to be exact arcade equivalence.

**VALIDATION AND ACCEPTANCE:** focused automated validation passed 373 tests
with zero failures, including exact cloud data/counts, slot lifecycle,
projection, 54 logical updates, all 16 destination shapes, cycle palettes,
Blaster/input, progression, playback/recording and accepted terminal behavior.
A fresh non-incremental Release build passed with zero warnings/errors, and
`git diff --check` passed. **MANUAL VISUAL ACCEPTANCE: PASSED.** Neal visually
reviewed the new transition rendering and reported, "It looks good. No
further changes are needed." The exact host mathbox-to-screen conversion and
host RGB equivalence remain known project approximations.

## Deferred rendering and presentation fidelity

- **Blaster-lane highlighting implementation.** Neal observed the two web
  lines bounding the Blaster's current lane change color along the tube depth;
  early levels use yellow, and the highlight follows the Blaster around the
  rim so the occupied lane remains visible while looking deeper into the tube.
  The C# renderer colors the selected topology boundaries for Levels 1-3.
  Neal manually accepted the visible behavior and assessed this feature as
  identical to Atari. The broader Atari palette changes every 16 levels;
  future palette colors/cycling remain deferred and unvalidated.
- **Enemy death retraction.** Neal observed active enemies retracting
  backward/down the tube while inactive, with fixed Spikes remaining on the
  web. The C# implementation uses a render-only displacement within its
  existing 60-update death window; its linear one-second tuning is a project
  choice within Neal's qualitative approximate two-second upper bound. Neal
  manually accepted its visible direction, inactivity and pacing on Levels
  1-3, plus Spike persistence and Game Over/restart behavior. The exact C#
  duration and interpolation curve are not arcade-verified.
- **Blaster-location death animation.** The supplied Atari frame sequence
  establishes a qualitative compact-to-large-to-contracting, diminishing
  remnant layered multicolor vector effect. Neal manually accepted the C#
  deterministic countdown-envelope presentation at 150% of its initial visual
  radius as nearly perfect; no further tweaking is needed. This is acceptable
  fidelity with reasonable compromises, not a frame-perfect or identical-clone
  goal. Exact C# geometry, timing, and scale constants remain project
  implementation choices, not measured arcade values. Do not copy Incitti's
  distinct Blaster presentation as Atari behavior.
- **Player-shot size.** Neal observes that C# shots should be slightly larger
  to better match Atari. Neal manually accepted the rendering-only increase
  from a depth-scaled base radius of 4 to 4.5 units as a noticeable visual
  improvement and requested that the size be retained without further tuning.
  The 4.5 value is a project decision based on that visual acceptance, not a
  measured Atari constant. Shot gameplay and collision behavior are unchanged.
- **Broader entity/rendering fidelity.** Continue as a separate presentation
  workstream.
- **Spinner characterization/refinement.** A future task should compare actual
  spinner/input/movement processing before changing sensitivity.
- **Later levels.** Level 4 and subsequent levels remain future work.
- **Palette/color-scheme cycling.** The broader Atari palette changes every
  16 levels; future colors/cycling remain deferred and were not validated by
  lane-highlight acceptance.
- **Audio/sound.** Fidelity remains a long-term roadmap item. Timing is
  undecided; avoid coupling gameplay events directly to a specific audio
  implementation.
- **End-of-game presentation.** Animation and presentation remain deferred.
- **High-score tracking/persistence.** Remains a separate future item.

Before C4, Neal verified the then-current Level 2 terminal policy: no Level 3
appeared, the explicit "LEVEL 2 COMPLETE / NEXT LEVEL NOT IMPLEMENTED /
PRESS R TO START A NEW CAMPAIGN" presentation was shown, and R started a
fresh Level 1 campaign with score reset. That historical C# behavior was a
**PROJECT DECISION**, not a claim that Atari Level 2 is terminal; C4 replaces
it with natural Level 2-to-Level 3 progression.

```powershell
dotnet run --project src\Tempest.Game -- --level2-test --lives 10
```

Level 1 remains the normal no-flag startup. Neal manually accepted natural
Level 1-to-Level 2 and Level 2-to-Level 3 progression after successful exit
travel, score/lives carry, and the visible Level 3 entry/gameplay. This is
acceptance of the current C# behavior, not new arcade evidence. The direct
development flag remains terminal and replayable; it is mutually exclusive
with the Spiker, Tanker, Fuseball and Pulsar development scenarios. `--lives`
and the separately opt-in `--enemy-bullets-test` remain orthogonal and do not
disable normal progression.

## Isolated Level 3 plus-board geometry diagnostic

`LevelConfiguration.Level3Plus` is one source-derived configuration object for
the closed 16-vertex/16-lane `Level 3 - plus` board (board 2, palette 0,
center Y 400, Y offset -80). It records internal/displayed identity 2/3,
depth/position 400/50, player lane 7 at offset 0.5, configured supply 15,
four initial Eggs and eleven reserve units. Its deterministic spawn sequence
is a C# diagnostic policy, not the Incitti Level 3 Egg schedule or an
arcade-verified schedule.

`--level3-geometry-test` is **DEVELOPMENT ONLY**. It selects this same
configuration for a controlled Flipper-only geometry run; this is not a
production Level 3 mixed wave and does not claim production composition.
Flippers use the existing early-level values (climb 2, turn 8, below-rim pause
21, rim pause 24) with canflip enabled. The endpoint-hinge geometry mode is
shared with Level 1, Level 2 and the plus-board diagnostic. A directed
transition retains its source and destination lanes, selected direction,
shared hinge, and full sweep magnitude for duration. Its C1.5
`SignedSweepDegrees` remains separate from `SpatialSweepDegrees`, which selects
the inward side from polygon winding and the local convex/reflex turn. The
rendered free endpoint is also limited to the first polygon boundary along
that inward ray, preventing narrow concave geometry from crossing the far rim.
This preserves full 90/180/270 sweeps while moving the glyph into the tube/web.
The plus board's straight runs remain 180 degrees, outer corners 90 degrees,
and reflex corners 270 degrees, including the 15/0 wrap. The Flipper renderer
and update timer consume the same transition progress; its configured
8-degree step takes 12, 23, or 34 updates for 90, 180, or 270 degrees.

Pulsars retain the selected source/destination transition and use the same
inward spatial geometry; their 12-degree step therefore takes 8, 15, or 23
updates at those angles. Their logical `EdgeIndex` changes when the lane pause
expires, before the rendered pivot completes; the active transition preserves
both endpoints. The Blaster keeps its existing input signs and exact-boundary
lane convention, but normalized movement is interpreted as angular distance
(`movement * 180 degrees`) and traversal is weighted by the lane's hinge angle.
It follows the rim and does not use the enemy inward-pivot transform. Tanker
cargo keeps its project-selected outward lane route, fixed below-rim direction,
identity, release accounting, and next-tick activation; its initial and later
pivots use the inward spatial arc, retain the full sweep, and can reach the rim
before a long pivot finishes. The visible geometry and timing behaviors
described in the C1/C1.5 acceptance section below are **ARCADE VERIFIED** only
to the extent Neal observed them; exact source constants and internal state
remain reference/project details. Cargo remains unavailable in this diagnostic.

The flag is mutually exclusive with `--level2-test`, `--spiker-test`,
`--tanker-test`, `--fuseball-test` and `--pulsar-test`. `--lives` and the
optional `--enemy-bullets-test` remain composable. The diagnostic is terminal:
R replays the plus-board setup, Game Over restart returns to it, and life
reconstruction retains its Level configuration. It uses the existing
configured-supply accounting only; no production cargo ledger is added.

Natural campaign progression remains Level 1 -> Level 2 and terminal after
Level 2. Level 3 mixed-wave accounting, production Tanker composition and
Tanker firing remain deferred to later C2/C3/C4 work. The exact board is
**REFERENCE VERIFIED** from Incitti; manual validation establishes only the
specific visible behaviors Neal observed. The earlier C1 manual rejection led
to the C1.5 directed-rotation correction and inward spatial correction. Neal
completed manual C1/C1.5 validation on 2026-10-31 and passed Level 1, Level 2,
Level 3 plus-board, Pulsar and Tanker observations. The behavior specification
now records those observations as **ARCADE VERIFIED**; exact timing constants,
complete Atari cargo routes, internal C# geometry and development diagnostic
composition are not thereby arcade-verified.

### C1/C1.5 manual acceptance — PASS (2026-10-31)

Neal manually passed the combined Level 3 geometry, directed-rotation and
inward-pivot checkpoint:

- Normal Level 1 and Level 2 square Flippers swing inward through the web.
- On the Level 3 plus-board diagnostic, convex 90-degree and reflex
  270-degree pivots swing inward; the reflex route takes the full long route,
  not the opposite 90-degree shortcut. 180-degree transitions look sensible,
  and Flippers land on the correct lane.
- Blaster direction and movement feel correct during Level 3 validation. The
  longer 270-degree enemy transition preserves an opportunity to shoot or
  move underneath. No outward arc, snapping, strange tube crossing or crash
  was observed.
- Pulsars change lanes inward through the web with sensible direction and
  geometry-dependent duration. Pulse visuals and hazard remain normal; no
  unrelated regression or crash was observed.
- Tanker destruction releases two cargo Flippers on distinct non-Tanker lanes.
  Their established outward **lane route** remains correct while their visible
  pivot swings inward. Below-rim direction remains stable; rim arrival and
  subsequent behavior look correct, with no new collision problem or crash.

Keep the properties separate: destination/lane direction selects the route;
the full directed sweep determines its duration; spatial pivot side determines
whether the enemy arc swings inward through the web. The observed 270-degree
route must retain its long sweep and duration rather than normalize to 90
degrees. Blaster movement follows the rim and is not part of the enemy inward
transform.

This is **ARCADE VERIFIED** for the listed visible observations only.
Implementation data structures, polygon winding/interior math, source-derived
rates, exact tick counts, the complete Atari Tanker-cargo route, and the
diagnostic's artificial Level 3 composition remain **PROJECT DECISION**,
**REFERENCE VERIFIED**, or **DEVELOPMENT ONLY** as applicable. C1/C1.5 is
manually accepted; no C2 work is authorized by this acceptance.

## C2 Tanker firing reference correction (2026-10-31)

**REFERENCE VERIFIED:** the isolated Tanker default climb increment is now
1.75, correcting the earlier 1.85 approximation. Incitti's `1.75 + lv / 20`
uses integer division; displayed Level 3 has `lv = 2`, so the result is 1.75.
This is literal reference fidelity, not arcade-measured timing.

The firing algorithm is unchanged: ammo 1..2; initial timer 17..80; climb first;
post-climb height strictly below 380; decrement once per eligible update;
below-zero decisions reset to 16; inclusive 0..100 rolls fire only above 75;
ammo is consumed only on success. Natural release remains strictly above 385,
and bullet lifetime, cargo, Zapper, death and completion behavior are unchanged.
Uninterrupted default climb provides 211 eligible updates and releases on
update 215 at height 386.25. Deterministic two-shot paths prove capability,
not a guaranteed count under production randomness.

**DEVELOPMENT ONLY:** `--tanker-test` alone remains silent. Combined
`--tanker-test --enemy-bullets-test` enables the existing armed Tanker path and
does not enable Flipper cargo firing; it is not production Tanker promotion.
Neal's qualitative observation of individual interval shots and at least two
possible before release remains separate from the exact reference constants.
Exact Atari ammo, initial delay, interval, chance, cutoff and per-Tanker count
remain unknown.

**C2 manual validation PASS (2026-10-31):** Neal tested both existing commands.
The silent `--tanker-test --lives 10` control remained silent, with normal
Tanker/cargo behavior and no input regression. In combined
`--tanker-test --enemy-bullets-test --lives 10`, one uninterrupted Tanker
naturally fired two individual, separated shots before release, matching
Neal's Atari expectation. It continued climbing while firing, with no burst
at release. An already-fired bullet survived carrier release/destruction;
cargo, Super Zapper and input remained normal, with no unrelated regression.
This validates observable two-before-release capability, not a guaranteed
per-Tanker count or exact Atari internals. The randomized policy is accepted;
the 1.75 increment remains **REFERENCE VERIFIED**, not arcade-measured.
Firing remains development-only; the separate C4 progression change uses the
accepted mixed-wave model without changing its firing policy.

## C3a Level 3 mixed-wave model and C3b direct graphical access

The production-shaped `LevelConfiguration.Level3Mixed` shares the Level 3 plus
board definition with the Flipper-only geometry diagnostic. A configuration-
based `TempestGame` entry exercises the actual Level 3 scheduler, randomized
Flipper/Tanker selection, Tanker firing, owned cargo identities, Super Zapper,
death reconstruction and terminal completion paths.

C3b adds the direct graphical command
`dotnet run --project src/Tempest.Game -- --level3-test --lives 10`. Program
routes it to the same `Level3Mixed` configuration and existing game/renderer;
this is not another composition or simulation. Natural progression now uses
this same configuration after Level 2, while direct access remains isolated
and does not enable campaign progression. The Level 3 HUD reads unresolved
original/cargo counts from the authoritative ledger and counts active Tankers with other
enemies. Production Tanker bullets use the existing renderer path without the
optional `--enemy-bullets-test` flag; this direct diagnostic does not enable
the natural-campaign Flipper firing phase. Direct access is terminal and replay/restart use the
established lifecycle. This is **DEVELOPMENT ONLY**.

Neal manually accepted the visible C# graphical behavior across multiple
production-mode runs using the command above, without relying on
`--enemy-bullets-test`: entry/HUD, visible production Tanker bullets, silent
ordinary/cargo Flippers by default, player-shot and natural Tanker cargo
release, Super Zapper behavior, death/re-entry, and completion/replay all
passed. No crashes or other observed problems were reported. Overall rating:
**5/5 — "Impressive."** This is acceptance of the visible recreation only,
not verification of hidden identity/timer/RNG internals or unknown Atari
behavior. Composition probabilities and source-derived mechanics remain
**REFERENCE VERIFIED**; C# identity and lifecycle policy remains **PROJECT
DECISIONS**.

The 15 original IDs and each committed Tanker's two `(owner, ordinal)` cargo
IDs are tracked by the Level-3-only ledger. Materialized cargo, reserve/Egg
re-entry, pending shot activation and terminal outcomes remain distinct;
reconstruction preserves selected types and exact unresolved/terminal sets.
Six is a simultaneous active-Tanker cap, not a per-wave limit. Identity
retention, location validation and reconstruction ordering are **PROJECT
DECISIONS**. Board, composition, source-shaped selection/scheduling and firing
inputs are **REFERENCE VERIFIED**; production Level 3 has not received manual
arcade acceptance. Existing `--tanker-test` accounting and silent/combined
firing behavior remain separate.

The diagrams summarize C3a ownership and identity lifecycle:

### C3a architecture and ownership

```mermaid
flowchart LR
  subgraph orchestration["Configuration and orchestration"]
    cfg["LevelConfiguration.Level3Mixed<br/>DEVELOPMENT ONLY access"]
    game["TempestGame<br/>simulation and lifecycle orchestration"]
    selection["Level3WaveSelection<br/>original enemy type choice"]
    cfg --> game
  end

  subgraph authority["Authoritative identity and accounting"]
    level["Level<br/>geometry, reserve and Egg scheduling"]
    ledger["Level3WaveLedger<br/>original and cargo IDs, types,<br/>ownership, states and outcomes"]
    cargoIds["Tanker cargo identities<br/>owner original ID + ordinal"]
    level -->|"owns Egg collection and ledger"| ledger
    ledger -->|"allocates exactly once<br/>at first Tanker commitment"| cargoIds
  end

  subgraph runtime["Runtime representations and timers"]
    eggs["Eggs<br/>carry one original OR cargo ID"]
    enemies["Flippers and Tankers<br/>runtime enemy objects"]
    pending["Shot-released cargo<br/>pending-activation list"]
    shots["Player shots and shot cooldown<br/>TempestGame"]
    bullets["Enemy bullets<br/>TempestGame collection"]
    firing["Enemy firing state<br/>ammunition and bullet timer<br/>on Flipper / Tanker"]
    zapper["SuperZapperSystem<br/>charges and flash"]
    zapTimer["Pending zap countdown<br/>on each Enemy"]
  end

  subgraph outcomes["Lifecycle outcomes"]
    death["Ordinary death<br/>discard runtime objects"]
    rebuild["Reconstruct unresolved IDs<br/>as reserve / fresh Eggs"]
    ordinary["Ordinary completion<br/>all obligations resolved"]
    allrim["All-rim completion<br/>exact represented-set match;<br/>record RimCleared"]
  end

  game -->|"steps"| level
  level -->|"releases"| eggs
  eggs -->|"hatch"| game
  game -->|"selects type at hatch"| selection
  selection --> game
  game -->|"commits original type/state"| ledger
  ledger -->|"validates identity representation"| eggs
  ledger -->|"validates identity representation"| enemies

  game --> enemies
  enemies -.->|"Tanker carries two latent units;<br/>IDs remain ledger-owned"| cargoIds
  game --> pending
  game --> shots
  game --> bullets
  enemies --> firing
  zapper -->|"TryZap"| zapTimer

  enemies -->|"natural Tanker release"| game
  game -->|"materialize live cargo;<br/>original becomes Escaped"| ledger
  game -->|"create cargo Flippers"| enemies

  shots -->|"hit Tanker"| game
  game -->|"queue cargo identities"| ledger
  game -->|"defer children"| pending
  pending -->|"activate after enemy updates"| ledger
  pending --> enemies

  zapTimer -->|"Tanker expiry"| game
  game -->|"materialize timed/stillborn cargo;<br/>original becomes Destroyed"| ledger

  shots -->|"destroy Flipper"| ledger
  zapTimer -->|"expire on Flipper"| ledger
  enemies -->|"reach all-rim"| allrim
  allrim -->|"mark each exact identity"| ledger

  game -->|"death: clear enemies, shots, bullets"| death
  death -->|"same Level and ledger"| rebuild
  rebuild -->|"preserve selected type, ownership,<br/>terminal outcomes; reuse unresolved IDs"| ledger
  rebuild --> eggs
  ledger -->|"unresolved sets empty and runtime empty"| ordinary
  ledger -->|"unresolved sets equal active identities"| allrim

  classDef project fill:#eef,stroke:#557;
  classDef reference fill:#efe,stroke:#585;
  classDef dev fill:#fff4d6,stroke:#a70;
  class ledger,death,rebuild,ordinary,allrim project;
  class selection reference;
  class cfg dev;
```

### Level 3 identity and lifecycle

```mermaid
flowchart LR
  subgraph originals["A. Original identity namespace"]
    OReserve["Reserve"]
    OEgg["Egg"]
    Choose["Hatch commitment<br/>Level3WaveSelection"]
    OFlipper["Active original Flipper"]
    OTanker["Active original Tanker"]
    ODestroyed["Destroyed"]
    OEscaped["Escaped<br/>natural Tanker release"]
    ORim["Rim-cleared"]

    OReserve --> OEgg --> Choose
    Choose -->|"Flipper"| OFlipper
    Choose -->|"Tanker"| OTanker
    OFlipper -->|"shot / zap"| ODestroyed
    OFlipper -->|"all-rim"| ORim
    OTanker -->|"shot / zap"| ODestroyed
    OTanker -->|"natural release"| OEscaped
    OTanker -->|"all-rim, after cargo materializes"| ORim

    ODeath["Ordinary death:<br/>unresolved original IDs re-enter;<br/>committed type is retained"]
    OEgg -.-> ODeath
    OFlipper -.-> ODeath
    OTanker -.-> ODeath
    ODeath -.-> OReserve
  end

  subgraph cargo["B. Tanker-owned cargo identity namespace"]
    Allocate["First Tanker commitment:<br/>allocate exactly once<br/>two IDs (owner, ordinal)"]
    Latent["Latent"]
    Pending["Pending shot activation"]
    Reentry["Re-entry reserve"]
    CEgg["Cargo Egg"]
    CFlipper["Active cargo Flipper"]
    Timed["Active timed / stillborn cargo<br/>PendingZapTicks"]
    CDestroyed["Destroyed"]
    CRim["Rim-cleared"]

    OTanker -->|"ledger allocates once"| Allocate --> Latent
    Latent -->|"natural release:<br/>live cargo"| CFlipper
    Latent -->|"player-shot destruction"| Pending
    Pending -->|"activation after enemy updates"| CFlipper
    Latent -->|"Super Zapper expiry:<br/>timed/stillborn cargo"| Timed
    Timed -->|"zap timer expires"| CDestroyed
    CFlipper -->|"shot / zap"| CDestroyed
    CFlipper -->|"all-rim"| CRim

    Reentry --> CEgg --> CFlipper
    CDeath["Ordinary death:<br/>unresolved materialized cargo<br/>reuses the same IDs"]
    Pending -.-> CDeath
    CEgg -.-> CDeath
    CFlipper -.-> CDeath
    Timed -.-> CDeath
    CDeath -.-> Reentry
  end

  ReentryNote["Unreleased latent cargo stays latent.<br/>Destroyed, escaped and rim-cleared identities are terminal;<br/>they never return."]
  ODeath -.-> ReentryNote
  CDeath -.-> ReentryNote

  Ordinary["Ordinary completion<br/>every original and cargo obligation resolved;<br/>no reserve, Egg, active or pending representation"]
  AllRim["All-rim completion<br/>active represented originals == unresolved originals<br/>AND active represented cargo == unresolved cargo;<br/>record RimCleared outcomes"]

  ODestroyed --> Ordinary
  OEscaped --> Ordinary
  ORim --> Ordinary
  CDestroyed --> Ordinary
  CRim --> Ordinary
  OFlipper -->|"all active identities at rim"| AllRim
  OTanker -->|"all active identities at rim"| AllRim
  CFlipper -->|"all active identities at rim"| AllRim
  AllRim --> ORim
  AllRim --> CRim

  DeathTimers["Reconstruction creates fresh runtime entities:<br/>per-enemy firing state/timers and per-enemy PendingZapTicks<br/>do not carry over.<br/>Game-level SuperZapperSystem charge/flash state is separate<br/>and follows its established lifecycle policy."]
  ODeath -.-> DeathTimers
```

Tanker/cargo and source-derived selection behavior remain **REFERENCE
VERIFIED** where classified as such; C# identity, representation,
reconstruction and completion policies remain **PROJECT DECISIONS**.
Direct Level 3 access remains **DEVELOPMENT ONLY**. Neal manually accepted
the C3b graphical behavior on 2026-11-01. Natural Level 2-to-Level 3 campaign
entry is a separate C4 change and its visible behavior was manually accepted
in normal campaign play; neither acceptance establishes hidden implementation
details or new arcade behavior.
Previously established directly observed/accepted arcade behavior retains its
existing classification.

The all-rim guards for an active Tanker with latent cargo at the rim and for
pending shot-activation cargo at all-rim evaluation are defensive checks.
Neither state is production-reachable: Tanker cargo releases after height
exceeds 385, before the depth-400 all-rim evaluation, and pending shot
activation occurs earlier in `RunOneStep`. Do not artificially manufacture
these states in tests.

## Deferred manual observations outside Stage A

- **Historical Tanker firing observation (superseded by C2 PASS above):**
  `--tanker-test` alone remains silent;
  `--tanker-test --enemy-bullets-test` enables Tanker firing. Neal observed one
  Tanker shot in a run but could not assess whether a second would occur
  before release/rim arrival. His arcade experience is that Tankers fire
  individual shots at intervals and at least two can occur before reaching
  that area. This predates Stage A and is not a Stage A regression. Do not
  infer exact ammunition, interval, random probability, initial delay or
  height cutoff; current exact values remain Incitti-derived unless measured.
- **Blaster rim movement:** movement works, but Neal perceives a very small
  delay between lane movements compared with the arcade spinner. Cause is
  unknown and unestablished. This is not a Stage A blocker; revisit before
  higher-level gameplay where tighter timing may affect playability. No
  movement or input tuning was part of Stage A.

## D1 isolated Level 4 production candidate (2026-11-02)

Starting checkpoint: `2318ea2 Finalize player-death enemy retraction`.
At the D1 checkpoint, natural campaign behavior remained Level 1 -> Level 2
-> terminal Level 3; D2 adds the Level 3 -> Level 4 edge, but not Level 5.

**REFERENCE VERIFIED:** Incitti's displayed Level 4 uses internal index 3,
board 3 ("binoculars"), palette group 0, closed 16-lane geometry, center Y
380/offset -65, 17 original obligations, four initial Eggs, and 16 height-60
starting Spikes. Flippers, Tankers, and Spikers are eligible; each Tanker has
two Flipper cargo units. Fuseballs and Pulsars are excluded. The source uses
the Level 4-7 spike-avoid exit and does not apply rimit behavior to Spikers.
These source findings do not make the C# candidate arcade-validated.

**REFERENCE VERIFIED — late Spiker selection:** Incitti's `Egg.PickEnemy`
forces a non-Spiker selection when `enemiesleft + egg_list.Count() < 4` or
`spinner.numspinners > 3`; exactly four still permits Spikers. Active baddies
include materialized Tanker cargo and enemies with pending Super Zapper
resolution. Bullets and Spike hazards do not change `enemiesleft`.
`egg_list.Count()` includes roaming, approaching, and the Egg currently
hatching; unreleased `eggsleft` is not counted. Retreat removes one active
Spinner and increments `eggsleft`, so the returned unit is selected again
through the ordinary hatch path.

**ARCADE VERIFIED — visible behavior only:** Neal observed that endless
final-Spiker recycling does not match his Atari recollection. This does not
verify the hidden Egg/identity mechanism Atari uses to prevent it.

The first D1 manual acceptance attempt failed on Spike shooting during exit
and endless final-Spiker recycling. The correction preserves the same
unresolved original ID while clearing its runtime type after retreat, so its
later Egg uses the source-backed picker. Exit shots now use a Spike-only
collision path; each hit subtracts 10 and scores 1, with no ledger resolution,
and zero-length Spikes are removed. Existing shots also continue through
reverse/retry, while new shots remain suppressed during life loss. Tests cover
exit firing, travel/hit/depletion, reverse-shot persistence, collision
prevention, retreat/re-hatch identity conservation, and the strict late-wave
boundary. Neal subsequently reported manual acceptance of the corrected
visible behavior, late-wave behavior, and overall Level 4 feel. This does not
verify Atari's hidden identity mechanism or broad arcade fidelity.

The **DEVELOPMENT ONLY** `--level4-test` diagnostic loads the source-derived
candidate directly, stays terminal after successful completion, replays a
fresh Level 4 on R, and restarts at Level 4 after Game Over. The existing
production-wave ledger was narrowly extended to represent original Spikers,
their unresolved return-to-reserve transition, and their destruction/rim-clear
outcomes; Level 3 behavior remains covered by its existing regression suites.
Tankers and their owned/ordinal cargo identities continue through the shared
production lifecycle. Starting Spikes are configured independently of the
17-unit identity supply and persist through death and spike-exit retry.

**PROJECT DECISION — identity representation:** A retreat returns the same
unresolved original identity to reserve, resets only its selected runtime
type, and does not score or change original/total identity counts. Its next
Egg hatch reruns general Level 4 selection; Tanker cargo remains governed by
the normal Tanker path. Spike-only exit shooting cannot change these counts.

**PROJECT DECISION — bullets (Flipper silence superseded 2026-11-03):**
production Tanker bullets remain enabled and the Level 4 candidate enables
the source-backed Spiker growth-retreat bullet path. The earlier Flipper
silence decision is superseded by the arcade-source-derived production phase
documented below; direct development diagnostics remain separate.
Production rimit/Fuseball/Pulsar behavior remains deferred; no Spiker-specific
rimit behavior was added.

## Production Flipper firing correction (2026-11-03)

**ARCADE/MANUAL ACCEPTED:** In Level 1, Neal observed Flippers firing while
climbing, with reasonably sparse shots, no machine-gun behavior or obvious
bullet flood, and one bullet sound per actual shot. In Level 2, Flippers
continue normal below-rim lane changing and visibly fire before reaching the
rim; the level is no longer silent. Lane transitions may temporarily block
emission but do not cause prolonged firing droughts, and individual Flippers
generally produce only a small number of shots. In Levels 3-5, ordinary and
Tanker-released cargo Flippers fire sensibly, Tanker firing remains normal,
and shared enemy-shot pressure prevents excessive bullet volume. Flipper
movement, geometry, directed pivots, rim pursuit, death/re-entry, progression,
and Level 5 behavior remain unchanged. No new issues were observed. This
records visible gameplay acceptance, not manual verification of numeric ROM
constants.

**REFERENCE VERIFIED — Atari ROM:** Normal gameplay calls `enm_shoot` after
enemy movement and existing-shot movement (`$9717-$9723`). Enemy initialization
sets `shot_delay` to zero (`$9977-$9979`). The global firing routine
(`$a2a5-$a303`) applies the `$30` along-position cutoff, decrements delay before
the between-segments test, keeps an expired delay ready during a transition,
tests the active-shot probability table, and reloads the level holdoff only on
successful creation. Medium/default Levels 1-5 use 80/77/74/71/68 delay ticks
and 2/2/2/3/4 active slots. Thresholds for 0-4 active shots are
`00/E0/F0/FA/FF`, with acceptance when the random byte is greater than or equal
to the threshold.

**REFERENCE VERIFIED — divergence:** The former C#/Incitti-derived Flipper
model embedded firing attempts in selected movement branches. Its Level 2
lane changes allowed only about eight timer advances before rim arrival, so
ordinary Flippers could not reach a firing decision. Incitti exhibits the same
silence; it is not authoritative over Neal's direct arcade observations or the
Atari ROM's independent global phase.

**PROJECT DECISION — implementation:** Natural production Levels 1-5 now run
a separate Flipper firing phase after movement. Every new/reconstructed
Flipper starts ready; only successful shots reload its per-enemy delay. The
phase advances while lane-changing but blocks emission until the pivot is
complete. It reuses the established `EnemyBullet`, global collection, player
collision, player-shot destruction, 25-point score, and one `EnemyBullet`
audio event per emitted bullet. The project approximates ROM `enemy_along >=
$30` with `Height <= 343`, mapping source endpoints `$F0/$10` to project
entry/rim heights 0/400; exact equivalence is unavailable. Tanker firing code
is unchanged, but its bullets contribute to Flipper shot pressure/capacity.
Exact arcade Tanker firing integration remains deferred.

## Shared enemy-firing integration — 2026-12-15

**ROM-BACKED:** The Atari ROM uses one shared `enm_shoot` phase for ordinary
Flippers, Tankers, and production Spikers. The previous C# implementation
evaluated Flipper firing independently during the 60-Hz entity simulation,
while Tankers and production Spikers used the existing shared opportunity
scheduler.

**MANUAL ACCEPTANCE — PASS:** Neal completed manual gameplay testing of the
accepted shared firing correction. He reported no new bugs and no observed
regressions, and considered firing behavior improved compared with the
beginning of the Tanker/Flipper firing investigation. The exact comparison
with MAME remained subjective and unquantified.

**PROJECT TRANSLATION:** Production now evaluates ordinary Flippers, Tankers,
and production Spikers through one opportunity-ready phase. C# actor evaluation
order is Tankers, then Flippers, then Spikers; this deterministic host order
is not a claim that C# actors reproduce the ROM's descending enemy-slot order.
The existing `EnemyFiringOpportunityScheduler`, `EnemyFiringGovernor`,
per-actor delay state, shared enemy-bullet collection and capacity, pressure
thresholds, random-before-capacity decision order, and single gameplay RNG
stream remain in use.

**PROJECT TRANSLATION / manually accepted provisional fidelity setting (2026-12-16):**
The shared production enemy-firing opportunity default is 20 Hz across Levels
1-99. Neal manually compared candidate cadences against MAME and selected 20 Hz
as the closest acceptable current approximation. The exact Atari cadence has
not been objectively established; stronger arcade timing evidence may justify
a future revision. `--enemy-firing-hz` remains available for overrides,
including 24 and 27.34375 Hz. New recordings store their cadence; older
recordings without it retain the former 27.34375 Hz playback default.
Neal manually accepted this production timing; it remains a project
calibration rather than a measured arcade frequency. Passive telemetry records
displayed level, actor state/lane/height, projectile lane/height, cadence,
and lifecycle outcomes. Pulsar and
Fuseball conventional-firing behavior is unchanged, and interpretation of
their ROM `$40` shooter-flag bits remains deferred.

Fresh validation passed 568 focused shared-firing, telemetry, and lifecycle
tests. The Release build passed with zero warnings and errors. The full suite
passed 2799 of 2807 tests; the five Level 15 Fuseball/identity failures and
two Level 26 cargo-reconstruction failures remain separate baseline issues.
The historical Level 1-16 campaign recording and checkpoint profile are
preserved but retired from active automated regression because intentional
timing changes invalidated their former trajectories; their mismatch no
longer blocks current closeout.

**AUTOMATED TESTED:** Initial-ready behavior; five holdoffs and capacities;
timer progression through Level 2 below-rim lane changes; transition emission
gates; cutoff semantics; exact inclusive probability boundaries; capacity
rejection without reload; bullet lane/height, collection, audio, and existing
render/collision/lifecycle paths; Tanker firing regressions.

## Level 5 production implementation (2026-11-03)

Natural progression now continues Level 1 -> 2 -> 3 -> 4 -> 5. The production
Level 5 data uses the Original Arcade cross from
`Reference/incitti/levelsets/levelset1.txt`: progression/display/board/palette
4/5/4/0, closed 16-lane geometry, center Y 415, offset -90, 20 original
obligations, four initial Eggs, and 16 height-60 Spikes. `levelset5.txt` is a
different custom set and is not the fifth board in the Original Arcade
campaign.

Level 5 reuses the established Flipper/Tanker/Spiker composition, identity
ledger, death reconstruction, Spike and Avoid Spikes exit, Super Zapper,
audio, and approach systems. Pulsars and Fuseballs remain excluded. A safe
natural Level 4 exit installs a fresh Level 5 wave and begins the existing
approach with blue stars, since transition color is based on the exited
Level 4. A successful Level 5 exit remains terminal; Level 6 is not installed.

**REFERENCE VERIFIED:** Level 5 source geometry, identity, supply, enemy
eligibility, and Spike values.
**PROJECT DECISION:** the bounded Level 4 Avoid Spikes successor path and
terminal Level 5 boundary.
**AUTOMATED TESTED:** exact configuration, production-ledger reconstruction,
Level 4 -> 5 handoff/state carry/recharge/star color, and Level 5 terminal
completion.

### Final natural-progression manual acceptance

**MANUALLY ACCEPTED — C# recreation:** Neal completed the remaining acceptance
run through natural production progression:

- **Level 4 -> 5 transition:** Level 4 completed normally; avoiding/shooting
  Spikes during exit worked normally. The blue-star transition, upcoming
  cross-shaped Level 5 tube, `SUPERZAPPER RECHARGE` message, and
  spinner-controlled Blaster during approach appeared normal. Arrival into
  Level 5 was seamless.
- **Level 5 startup/gameplay:** The HUD, cross-shaped board, carried score and
  remaining lives, and starting Spikes were correct. Flippers, Tankers and
  released cargo, and Spikers behaved normally; Pulsars and Fuseballs did not
  appear. Level 5 began with two fresh Super Zapper charges, and Super Zapper
  behavior appeared normal.
- **Level 5 completion:** Neal finished the wave normally and reached the
  existing terminal behavior; Level 6 did not begin. No crash, bad transition,
  observed accounting problem, malformed board, or other obvious regression
  occurred.

The prior reconciliation established that earlier or later manual validation
covered the remaining original acceptance requirements. Natural production
progression through Levels 1-5 is now manually accepted, including the Level
4 -> 5 transition, Level 5 startup/gameplay, and Level 5 completion into the
existing terminal boundary. This accepted Level 1-5 production foundation is
the baseline for the next development milestone. Level 6 remains unimplemented
at this checkpoint. These observations accept the recreation; they do not
establish new arcade evidence, hidden accounting, or exact timing.

The accepted render-only player-death retraction timing and Blaster animation
were not changed. Level 4 uses palette-0 lane highlighting and the shared
geometry/projection/endpoint-hinge renderer. Its configured spike-avoid exit
reuses the established reverse/retry path and remains terminal; persistent
Spikes do not block enemy-supply resolution. The prominent **Avoid Spikes**
warning remains visible through the configured AvoidSpikes and controllable
pretravel ExitDelay states, then hides when ExitZoom begins. It is also hidden
for death, retry, and terminal completion.
**AVOID SPIKES VECTOR TEXT: MANUALLY ACCEPTED.** The old Raylib default-font,
title-case warning now reads uppercase `AVOID SPIKES` through the shared C#
`VectorFont` pathway used by GAME OVER. Neal visually tested it on all
currently implemented Spike levels and reports, "Looks perfect." The
approximately 56-logical-pixel height, center at `(400,288)`, white color,
warning timing, and tube-exit presentation are preserved. GAME OVER remains
visually unchanged.

The original arcade Tempest presentation strictly uses uppercase lettering
for in-game text; this convention is **ARCADE OBSERVED** and uppercase lettering
is part of the game's visual style. New arcade-style in-game messages should
use uppercase lettering and should normally use the shared Tempest vector-text
system when appropriate. That shared C# rendering rule is a **PROJECT
PRESENTATION DECISION**, not a claim about a newly discovered arcade renderer.
This guideline applies only as future messages are created: it does not
authorize converting the HUD, score/lives, diagnostics, development labels,
approach/recharge text, or any other existing accepted presentation.
Neal manually accepted the late-wave Spiker behavior and overall Level 4 feel.
Later focused exit validation split: post-death Spike shooting passed, while
sustained firing could erase an initially long Spike and exit safely. That
long-Spike behavior failed the first manual acceptance. Neal's final manual
revalidation passed: sustained firing still shortens the Spike, but the
descending Blaster reaches the remaining long Spike and is destroyed. The
post-death Spike shooting correction also passed manual acceptance. These
observations concern visible behavior, not the hidden Atari identity mechanism
or broad arcade fidelity.

Neal's subsequent direct arcade observation corrects the earlier firing
description: rim movement remains available, but new firing is disabled during
the Avoid Spikes warning/pretravel delay and becomes available when down-tube
travel begins. Incitti's `Player.Update` permits firing in these states, but
its shot-update loop also preserves in-flight shots through AvoidSpikes and
StartZoom. The Level 4 implementation now follows the visible observation for
new firing, preserves shots already in flight at avoidance entry, and leaves
Levels 1-3 standard exits and the separate Spiker diagnostic unchanged.
Neal manually confirmed movement during the wait, no new shots during the
wait, firing as travel begins, Spike damage and 1-point scoring, collision/
reverse/retry, and preservation of shots already in flight when the enemy wave
completes. No other obvious Level 4 regression was observed. This is visible
behavior only; it does not verify hidden Atari identity/accounting mechanisms.

Exit policy and Spike spawning are separate configuration choices. Current
natural Levels 1-3 have no Spikes; Level 4 is the first normal Spike level,
and many later levels also contain Spikes. Incitti's Levels 4-7 use the
spike-avoid interval, and Level 4 opts into it. Neal recalls recycled Levels
17 and 18 without Spikes, so presence must remain explicit per level rather
than use a permanent `displayedLevel >= 4` threshold. Neal recalls Level 8 as
the first open normal-progression board and V-shaped. That is an arcade
recollection; neither it nor later levels or open-tube gameplay is implemented.
Future physical open-tube endpoints can legitimately require pursuit reversal,
so the closed-rim latch must not be generalized to all later geometries. No
Levels 5-8 were added.

### Long-term progression notes

The following are Neal's reported arcade observations and design constraints,
not claims established by the current implementation:

- The first 16 levels use 16 distinct board geometries; Level 17 returns to a
  prior geometry and introduces Pulsars. The geometry/palette cycle repeats
  in 16-level groups.
- Pulsars remain development-only until displayed Level 17 is implemented in
  normal progression. Do not treat the direct Pulsar diagnostic as production
  eligibility.
- Levels 65-80 are reported to use an invisible black presentation; Level 99
  is reported as the final fixed level, followed by random level selection.
- Neal reported score rollover after 1,000,000 as an arcade observation. Its
  hardware cause has not been established.

These are documentation constraints for future work, not permission to add
later-level content, palette cycling, open-tube support, or score rollover.

### LONG-TERM DESIGN — attract mode and deterministic replay

The eventual recreation should include an arcade-style attract mode in which
the game plays itself. Prefer deterministic replay of recorded real player
input over an AI-controlled player. A determinism audit found that
`TempestGame.RunOneStep` advances exactly one simulation update per call and
contains no wall-clock reads. `Program` calls it once per rendered frame and
asks Raylib to target 60 FPS; there is no elapsed-time accumulator, so a slow
render frame slows the simulation rather than catching up with extra updates.
`VectorRenderer.Draw` reads game state and does not advance gameplay.
`InputSystem.ReadPlayer` maps Ctrl/left mouse to held fire, mouse delta to
spinner movement, arrow keys and the left gamepad axis to lane movement, and
Space/right-mouse press to Super Zapper. R/P restart is passed separately;
headless tests already call the same `RunOneStep(PlayerInput, ...)` seam.

The game accepts a `Random` instance; all gameplay random draws in
`TempestGame` and its `Level` instances use that injected source. A standalone
`Level` uses `Random.Shared` only when no random callback is supplied. Equal
initial game configuration, equal seeded `Random`, and identical
`PlayerInput`/restart values on each simulation tick have been proven to
produce matching gameplay state in headless tests, including during a bounded
240-tick playback. This guarantees repeatability for the same runtime and
random implementation, not cross-runtime replay compatibility.

`GameplayPlaybackProfile` describes a starting `LevelConfiguration`, random
seed, duration, and tick-indexed player inputs; `PlayerInputReplay` validates
and indexes those frames, with omitted ticks meaning neutral input.
`--gameplay-playback` selects the seeded Level 1 profile, and
`--gameplay-playback-level4` selects the distinct Level 4 profile. Both use the
normal `TempestGame` initialization, fixed-step simulation, and renderer; the
Level 4 option reuses the established isolated Level 4 startup path and does
not simulate campaign progression.

The Level 1 profile retains its accepted 240-tick behavior: move right for 30
ticks, fire while stationary for 60 ticks, activate Super Zapper at tick 90,
then fire while moving left for 59 ticks before remaining neutral. The Level 4
profile also lasts 240 ticks but first fires from its starting lane for 60
ticks, then sweeps right while firing, activates Super Zapper at tick 100,
sweeps left while firing, activates it again at tick 140, and makes a final
rightward firing sweep through tick 179. That initial firing naturally sends
production shots toward the configured starting Spike; the movement and
Super-Zapper inputs also sample the Level 4 mixed wave. All profile data is
deterministic player input only: it does not alter enemies, Spikes, counters,
player position, level state, or RNG. Normal production initialization and
simulation remain authoritative. When either 240-tick profile ends, live input
resumes.

Scenario-appropriate profiles make visible playback useful for focused
observation of meaningful gameplay without manually completing earlier levels.
Headless unit/integration and campaign tests remain the routine automated
regression path; visible playback is selective manual verification, not a
replacement for those tests. Normal manual gameplay remains the final
arcade-fidelity and playability authority. Playback remains a scripted seam,
not a recorder or serialized replay format. Only the Level 1 and Level 4
production configurations are selectable from the command line; arbitrary
scenario setup, serialized random-generator state, recorded-player replay, AI
play, and a complete attract screen remain unsupported.

The four validation layers remain complementary: unit/integration tests
protect precise mechanics; headless gameplay and campaign soak tests rapidly
cover game-state regressions and remain the normal efficient automated path;
visible playback is used selectively when watching a scenario materially
improves manual verification; and normal manual gameplay remains the final
authority for arcade fidelity, rendering/audio, responsiveness and playability.

Neal manually accepted the `--gameplay-playback` demonstration on 2026-11-03:
the Blaster moved and fired autonomously, the Super Zapper operated normally,
the sequence looked like ordinary gameplay rather than a test visualization,
and live spinner/button control resumed normally when playback ended. This is
manual project acceptance of the visible demonstration, not arcade/reference
verification. Playback does not make every automated test visible or replace
headless regression or manual gameplay acceptance.

**Completed playback checkpoints:** commit `3723c45` established seeded,
tick-indexed Level 1 playback with live-input handoff. Commit `47d96bb` is the
accepted scenario-selectable playback foundation: it added direct selectable
Level 4 playback using the existing production configuration and initialization
path. This checkpoint adds separate, scenario-appropriate Level 1 and Level 4
input profiles without changing either scenario's production simulation.

Neal manually accepted the Level 4 playback on 2026-11-03. He verified that it
opens directly on Level 4 without playing Levels 1-3; shows the expected Level
4 board, mixed wave, and Spikes; moves and fires the Blaster autonomously; and
activates Super Zapper normally. The sequence looked like ordinary production
gameplay. After roughly four seconds, autonomous input stopped and spinner
and button control resumed normally. No obvious Level 4 regression, crash, or
malformed startup was observed. This is manual project acceptance of the
scenario-selectable playback infrastructure, not arcade/reference
verification of the scripted sequence.

The smallest next playback checkpoint is Neal's selective visual review of the
new Level 4 profile and its live-input handoff. Use that observation to accept
the profile or make only a narrowly justified adjustment; do not assume a
third scenario or broader replay capability is needed. A later scenario
profile should be added only for a concrete manual-observation question.
Recording, replay persistence, and attract mode remain deferred; this
checkpoint provides no evidence that any of them is the appropriate next
implementation step.

Headless automated tests remain the routine efficient regression path. Visible
playback remains selective manual verification when watching behavior adds
useful confidence, and normal manual gameplay remains the final authority for
arcade fidelity and playability.

Longer-term deferred work includes arbitrary scenario setup where genuinely
useful, recorded-player replay, replay-file persistence if later justified,
and eventual arcade-style attract mode using deterministic recorded-player
playback if feasible. Do not treat these as the next checkpoint. None should
replace headless regression or normal manual acceptance, and playback
infrastructure must not be described as arcade verification.

Focused D1 tests cover configuration/ordered points, all 32 directed
transitions, finite tube/entity projections, lane highlighting, Spiker
identity/return/reconstruction/re-hatch, Tanker cargo/firing, Super Zapper
Spiker resolution, Spike persistence, exit-travel firing/damage/depletion, and
spike-exit collision/retry. Additional tests cover policy configuration,
warning visibility, movement with firing disabled during the warning/delay,
and in-flight shot continuation. See the accompanying AI report for current
validation results. Automated tests establish C# behavior only.

### Earlier focused visual acceptance (long-Spike result superseded)

An earlier focused visual review accepted the warning/controllable interval,
movement without new firing during avoidance/delay, firing and Spike
damage/scoring during travel, in-flight shot continuation, and retry. A later
targeted manual run found that continuous fire could still erase an initially
long Spike and exit safely. That failure supersedes the earlier exit acceptance.
Neal's final manual revalidation then passed the corrected long-Spike boundary:
continuous fire shortened the Spike, but the Blaster collided with the
remaining Spike and was destroyed. The natural Level 1 -> Level 2 -> Level 3
-> Level 4 campaign was also manually accepted.

## D2 natural Level 3 -> Level 4 progression (2026-11-02)

The production resolver maps Level 1 -> 2 -> 3 -> 4 and has no Level 4 ->
Level 5 successor. Natural Level 3 begins the existing interactive approach
only after its existing identity/cargo ledger and active representation are
fully resolved and the successful exit travel completes. Natural Level 4
reuses the exact Level 4 configuration and gameplay path accepted in D1,
including its 17 original obligations, four initial Eggs, and independent
persistent starting Spikes.

Fresh Level 4 installation carries score and current lives, starts with two
Super Zapper charges and no stale flash/pending targets, and uses the existing
approach's movement, firing suppression, projection, and timing. Level 4
retains the accepted death reconstruction. Neal's manual correction requires
movement but no new firing during AvoidSpikes/ExitDelay, firing from the first
ExitZoom update, and continued travel of shots already in flight when
AvoidSpikes begins; the natural and diagnostic Level 4 paths share this
behavior. Its successful exit is temporarily terminal: R starts a fresh
natural Level 1 campaign. The `--level4-test` diagnostic remains isolated and
replays Level 4 on completion or Game Over. No Level 5, score rollover, later
geometry, palette cycle, audio, font, window, or other deferred presentation
work is included.

Automated validation covers resolver boundaries, ledger-gated Level 3
completion, the Level 3 -> 4 approach and handoff, fresh Level 4 state,
score/lives carry, death/reconstruction, Avoid Spikes firing/movement and
in-flight shot behavior, terminal completion, campaign restart, and diagnostic
isolation. Neal manually accepted the natural Level 1 -> 2 -> 3 -> 4 campaign
and the corrected firing boundary. This accepts the visible behavior only,
not the hidden Atari identity mechanism.

## Rim pursuit direction latch correction (2026-11-02)

Starting checkpoint: `09a558e Implement natural Level 3 to Level 4 progression`.
Neal's arcade observation is **ARCADE VERIFIED**: after a rim pursuer commits
right or left, it does not reverse when the Blaster crosses behind and the
opposite route becomes shorter. Neal manually accepted this behavior on the
currently implemented closed-rim Levels 1-4. This verifies persistence, not
the hidden selection point or a universal rule for later levels.

Literal Incitti behavior is recorded separately as **REFERENCE VERIFIED**:
Flippers call `FindShortDir` on each climbing update and again at each rim-pause
expiry; Pulsars recalculate on climbing and descending updates. Both source
types reuse their single direction field for lane transfer and reverse at
endpoints on open boards. Fuseballs move laterally with a probabilistic
shortest-direction update rather than rim pursuit; Tankers only climb/release
cargo; Spikers build then retreat. None of those latter three types receives a
rim-pursuit latch. C# Flippers (including Tanker cargo) and development-only
Pulsars use a separate nullable pursuit direction. Cargo's below-rim outward
route remains independent. Death reconstruction, fresh hatches, new levels,
and restarts create new entities, so the latch is not carried into a new life.

Automated coverage includes right- and left-committed Flippers, repeated
player-side crossovers, Pulsar crossover, Tanker-cargo route separation,
Level 3's 270-degree rim transition, and fresh-Flipper reconstruction. Directed
transition geometry, collision order, shooting, identity ledgers, all-rim
completion, natural Level 1 -> 2 -> 3 -> 4 progression, and development
diagnostics remain regression targets. No accounting or level-composition
changes are included. Future open/unconnected tubes have physical endpoints
where pursuit may legitimately reverse. Neal recalls Level 8 as the first open
normal-progression board and V-shaped; that is recollection only. At this
2026-11-02 checkpoint, open-rim and Level 8 support were deferred. The later
ROM-derived Level 8 implementation and its final manual acceptance are
documented at the end of this file. The closed-rim latch is not generalized
to unspecified later levels.

## Level 4 Spike death/exit lifecycle correction

The production identity-ledger death path cleared its runtime shot-collision
order before reconstructing unresolved enemies as Eggs, but did not restore
the surviving level-owned Spikes. The Spike objects and their shortened
heights remained in `CurrentLevel.Spikes`, while player shots no longer
visited them. The correction seeds the cleared order from those same
persistent Spike objects before ordinary enemy reconstruction. A regression
now shortens a Spike before death, checks object/height persistence, and
confirms that the same Spike remains shootable after respawn. The test was
verified to fail without the registration restoration.

The original C# exit path advanced the player, processed shots, then checked
the Spike's already-shortened height against only the post-movement player
depth. Continuous fire could remove 10 Spike units every three updates while
the Blaster descended only 3 or 3.2 units. At close range, shot slots recycled
before the 10-shot cap mattered; the three-update cooldown, rather than shot
capacity, bounded firing. Since damage per firing cycle slightly outpaced exit
travel, an initially long Spike could be completely destroyed before contact.
Neal's close-range shot-slot recycling explanation was a plausible hypothesis;
the code trace found this actual rate and collision-order mechanism.

ExitZoom now uses a four-update firing cooldown. Each travel update checks the
Blaster's previous-to-current depth against the still-existing Spike height
before advancing shots, so reaching or crossing the pre-shot tip wins over
same-update damage. This swept boundary is a C# project decision; it does not
claim Atari's internal update order. A short Spike still clears before contact.
The long-Spike continuous-fire reproduction first failed on the old behavior
because it reached Level Complete with the Spike removed; it now dies into
ReverseZoom with the Spike remaining. A same-update shot race proves the
collision is not retroactively rescued, and a complementary test proves a
Spike removed on an earlier update cannot collide later. Retry preserves prior
damage/score, consumes one life, keeps the enemy wave resolved, and permits
another exit attempt. Final-life collision still reaches Game Over.

Incitti's source has a 10-shot cap, `shottimer > 2` (effectively one shot per
three player updates), shots spawned at the player's current depth and moved
by 6 per update, and same-lane Spike hits that subtract 10 and score 1. Its
main loop advances exit depth, updates existing shots, checks Spike/player
collision, then runs `MainPlayer.Update` to create new shots. This is
**REFERENCE VERIFIED**. Neal's final manual Level 4 result is **ARCADE
VERIFIED**: despite continuous firing shortening the Spike, the Blaster
reaches the remaining long Spike and is destroyed. The C# four-update exit
cooldown and swept contact ordering are explicit **PROJECT DECISIONS**, not
source equivalence or measured Atari constants.

Spike presence remains explicit level configuration. Neal recalls recycled
Levels 17 and 18 without Spikes; this recollection does not establish a
general later-level rule. Levels 1-3 have no Spikes in the verified current
natural progression; Level 4 is its first normal Spike level, and many later
levels contain Spikes. Neal recalls Level 8 as an open, V-shaped board; this
remains an arcade recollection, not an implemented geometry. Do not encode
Spike presence as a permanent `displayedLevel >= 4` threshold. This
2026-11-02 correction did not include Level 5, Level 8, Level 17/18,
invisible-level, or open-tube implementation; the later ROM-derived Level 8
implementation and acceptance are documented at the end of this file.

The first long-Spike manual validation exposed the sustained-fire safe-exit
defect, and the first automated long-Spike test was insufficient: it accepted
both short and long Spike destruction instead of enforcing the collision
boundary. Close-range shot-slot recycling was investigated. C# findings showed
the 10-shot cap was not the rate limit because hit shots recycle immediately;
the effective three-update firing cadence allowed damage slightly faster than
exit travel, while collision inspected only the post-shot tip without swept
crossing. A stronger real-production sustained-fire regression was added and
proved the old behavior reached safe `Complete` with no Spike. The corrected
path reaches `ReverseZoom` with the Spike still present. Neal's final manual
revalidation passed: sustained firing still shortens the Spike, but the
Blaster collides and is destroyed. The earlier post-death manual check also
passed, including preservation of shortened Spike height and renewed
shootability. Retry and final-life behavior remain protected by automated
coverage. No further gameplay test is requested.

## Level 6 production implementation (2026-11-04)

Natural Level 5 completion now progresses to Level 6 only after the existing
Avoid Spikes exit and successful travel reach the progression commit point.
The new immutable production configuration uses the Original Arcade triangle
from `Reference/incitti/levelsets/levelset1.txt`: progression/display/board/
palette identity 5/6/5/0, closed 16-lane geometry, center Y 360, offset -40,
depth 400, ready position 50, player lane 7 at 0.5, 22 original obligations,
four initial Eggs, and 18 reserve. Its exact source-ordered vertices are:

```text
(-116,145), (-171,145), (-137,72), (-102,0), (-68,-72), (-34,-145),
(0,-218), (34,-145), (68,-72), (102,0), (137,72), (171,145), (116,145),
(54,145), (0,145), (-54,145)
```

Level 6 enables Flippers, Tankers, and Spikers, excludes Fuseballs/Pulsars,
uses 16 starting height-60 Spikes and Avoid Spikes, and retains the accepted
production identity ledger, cargo, reconstruction, hazard, and approach
systems. Source-derived Flipper tuning is turn speed 9 degrees per update,
20-update lane pause, and 23-update rim pause. ROM-backed production firing
uses a successful-shot holdoff of 65 updates and a three-shot capacity.
Levels 1-5 firing values are unchanged.

The Avoid Spikes wait uses a narrow configuration threshold: 70 means 71
updates under the existing `counter > threshold` state transition. This is
the source-derived Level 6 interval. Levels 4 and 5 retain their accepted
151-update waits. Firing, movement, warning, damage, collision, reverse/retry,
life-loss, and in-flight-shot behavior were not retuned.

**REFERENCE VERIFIED:** Level 6 board, identity, supply, Egg, eligibility,
Spike, and source-derived Flipper timing data; ROM-backed Flipper firing values.
**ACCEPTED C# REUSE:** The existing production picker remains unchanged,
including candidate 3 being accepted as Tanker even though Incitti rejects
that candidate when Fuseballs are disabled. This preserves Levels 3-5 policy
and does not claim literal source equivalence or a newly verified arcade
distribution.
**PROJECT DECISION:** The successful Level 5 Spike exit installs fresh Level 6
state through the normal initializer, carries score/lives, recharges the
Super Zapper, clears stale runtime targets, and begins the existing approach.
The exited Level 5 produces the established mixed-color starfield. Level 6 is
temporarily terminal; the reference continues to Level 7 clover, but Level 7
is outside this milestone. Natural terminal restart starts fresh Level 1.
The **DEVELOPMENT ONLY** `--level6-test` selector uses the same production
configuration and Flipper firing phase, remains isolated from natural
progression, and replays/restarts on Level 6.

Automated coverage verifies the Level 5 -> 6 safe handoff, fresh ledger/wave,
score/lives and Super Zapper state, 16 Spikes, mixed approach, 71-update
Level 6 wait, unchanged 151-update Level 4/5 waits, Level 6 firing values,
reconstruction, terminal/restart behavior, direct diagnostic behavior, and
campaign-soak arrival at Level 6. The focused suites passed 86 tests; the full
solution passed all 719 tests, and the build succeeded with zero warnings or
errors. Full results are recorded in
`AI-Logs/Reports/2026-11-04-level6-implementation-report.md`.

### Level 6 manual acceptance - PASS (2026-11-04)

Neal played Level 6 multiple times and found no gameplay issues.
**LEVEL 6 MANUAL ACCEPTANCE: PASS.** He accepted Level 6 as the next production
campaign milestone. At that checkpoint, Levels 1-6 were the accepted
production campaign foundation and Level 7 was unimplemented; the Level 7
section below supersedes that status. No further Level 6 retuning or manual
gameplay test is requested.

This is manual acceptance of the C# recreation, not new **ARCADE VERIFIED**
evidence for exact Level 6 timing, random composition, Spiker speed, firing
constants, internal accounting, or other hidden mechanics. Existing
**REFERENCE VERIFIED**, **PROJECT DECISION**, and accepted C# reuse
classifications remain unchanged.

### Deferred audio-fidelity issue - non-blocking (2026-11-04)

Sound-effect volume balance requires future review across the current game;
this is not Level-6-specific. During manual gameplay, Neal specifically
identified the enemy-destruction/explosion effect triggered when a Blaster
shot destroys an enemy as significantly too loud relative to other effects.
It is not yet established whether any additional individual effects require
adjustment; do not assume they are incorrect before manual identification.
Review broader sound-effect balance when addressing this deferred issue.

The issue is non-blocking, and Windows volume adjustment is an acceptable
temporary workaround. No audio change is authorized during this Level 6
closeout: AudioSystem, audio events, WAV assets, gain, pitch, gameplay timing,
and event timing remain unchanged. The earlier audio acceptance below is a
historical listening result; this later volume observation records its narrow
outstanding refinement without reopening accepted PlayerShot behavior.

## Sound effects foundation (2026-11-02)

The 12 authoritative mono, 16-bit, 22,050 Hz PCM WAV effects are required game
content under the repository-root `sfx/` directory. Keep those source files
there and tracked; `Tempest.Game.csproj` links them into `sfx/` under the build
output without maintaining duplicate source copies. `AudioSystem` loads each
WAV once relative to `AppContext.BaseDirectory`, owns its Raylib sound
resources, and unloads them before the composition root closes the audio
device. PlayerShot owns exactly one persistent Raylib Sound voice. Every
accepted PlayerShot event stops that voice if playing, then restarts the same
voice from sample zero. No player-shot aliases are allocated. All other clips
retain four Raylib playback voices backed by one loaded sample. When all four
voices for those clips are busy, a new event is skipped rather than interrupting
an already-playing effect; this bounded overlap policy is a **PROJECT DECISION**.

The accepted player-shot policy (2026-11-03) is a **PROJECT DECISION**
based on **REFERENCE VERIFIED** Incitti playback: `tempest.bmx:650` calls
`PlaySound(shotsfx, schan)` on the persistent channel allocated at line 983.
Classic FreeAudio replaces the previous channel playback and starts from zero.
The WAV, gain, pitch, firing cadence, projectile limit, input, and simulation
remain unchanged. Neal **MANUALLY ACCEPTED / ARCADE VERIFIED** isolated shots,
sustained firing, and the final uninterrupted shot after releasing Fire.
He reports that Blaster firing now sounds exactly like Atari Tempest and
slightly better than Incitti's already-nearly-perfect result. The earlier
isolated-playback concern did not remain in his final listening tests.
Freeze this behavior: one persistent voice, stop if playing and restart from
sample zero for every accepted shot, unchanged authoritative shot.wav, no
pitch/volume adjustment, trimming, sample edits, or cadence changes. Do not
further tune the Blaster-shot sound.

The semantic audio-event seam is separate from audio hardware. Headless
`TempestGame` instances default to `SilentAudioEvents`; automated event tests
inject a recording sink. Neither path initializes Raylib audio or loads WAVs.
Production audio calls are attached to existing successful gameplay events
and do not change simulation timing, RNG use, collision ordering, scoring,
enemy accounting, lives, or progression.

### Pulsar pitch-preserved preparation

- **PROJECT IMPLEMENTATION** — `AudioSystem` owns loading, bounded Pulsar
  preparation, reuse, voice aliases, and disposal. Gameplay supplies only the
  effective fixed-step destructive duration and Raylib playback-rate diagnostic.
- **PROJECT IMPLEMENTATION** — `pulse.wav` is the authoritative source:
  mono PCM16 at 22050 Hz, 5880 frames, SHA-256
  `7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`.
  The source file is not replaced or modified.
- **PROJECT IMPLEMENTATION** — production Levels 17-32 and diagnostic Level
  200 use semantic hazard-duration preparation. Effective hazard durations
  within 0.01 ms of the authoritative 266.666667 ms source duration use the
  exact original `pulse.wav` bytes with no SoundTouch processing. The tolerance
  only accounts for fixed-step/millisecond conversion precision.
- **PROJECT IMPLEMENTATION** — non-baseline hazards prepare once in memory
  with `SoundTouch.Net` 2.3.2 using mono 22050 Hz processing, `Rate = 1.0`,
  `Pitch = 1.0`, and tempo equal to source frames divided by target frames.
  The prepared sound is reused for all voices and pulses; no DSP runs per pulse.
  Raylib receives an ordinary in-memory PCM16 WAV wave/sound.
- **MANUALLY ACCEPTED / PROJECT CALIBRATION** — Neal passed integrated
  production-level-200 play testing with the 2000-ms cycle and approximately
  266.667-ms unsafe interval. The baseline and prepared-audio cases retain the
  accepted recognizable Pulsar character/pitch; no blocking audio/runtime
  regression was observed. SoundTouch.Net 2.3.2 is the accepted pitch-preserving
  preparation implementation for this use case, not an arcade-exact waveform or
  hardware-emulation claim.
- **MANUALLY ACCEPTED WORKING CALIBRATION** — Level 200 uses 120/16/104
  updates for 2000/266.667/1733.333 ms. This is not an arcade-exact claim.
- **MANUALLY ACCEPTED — LEVELS 17-32** —
  production Levels 17-32 select the same typed shared Pulsar policy as Level
  200: 120 cycle updates, 16 destructive updates, and 104 safe updates. This
  promotes the manually accepted Level 200 project calibration, not an
  arcade-exact timing claim. Existing per-level supply, species selection and
  maxima, cargo policy, Spike state, movement configuration, geometry,
  palette, and progression identity remain in place. The candidate also
  promotes the shared safe-cycle admission gate, accepted glyph/warning
  presentation, transition eligibility, and baseline pulse-audio path.
  Neal manually play-tested the production Levels 17-32 promotion and reported
  `manual play is OK`. Automated validation remains independent of this manual
  acceptance. Levels 33+ remain unchanged.
- **DEVELOPMENT-ONLY** — `--pulsar-cycle-ms` changes the complete cycle only;
  `--pulsar-hazard-ms` changes the effective destructive interval and semantic
  preparation target; `--pulsar-audio-rate` is a low-level coupled pitch/rate
  A/B override applied after preparation. These runtime diagnostics are
  accepted for direct starts at production Levels 17-99 and development Level
  200; omitted options preserve each level's current typed or legacy defaults.
  Overrides remain with the live production session through natural progression.
- **PROJECT DIAGNOSTIC** — Level 33+ diagnostic overrides use the existing
  legacy 181-update cycle/39-update pulse baseline unless cycle or hazard is
  supplied. This does not promote arcade timing or retune production defaults.
  Levels 1-16 reject the options.
- SoundTouch.Net package metadata reports `LGPL-2.1-or-later`; the project does
  not add a separate dependency or licensing mechanism beyond the existing
  package manifest without a repository policy requiring one.

**REFERENCE VERIFIED** against Incitti:

- `tick.wav` for Blaster lane movement; `shot.wav` when a player shot is
  created; `bullet.wav` when an enemy bullet is created; `spikeshot.wav` when
  a shot shortens a Spike.
- `pulse.wav` when the shared Pulsar pulse window begins while a Pulsar is
  active; `zap.wav` when each eligible enemy's delayed zap resolution
  completes; `killedbybullet.wav` for bullet-caused Blaster death.
- `killedbyflipper.wav` for Flipper, Spike, Pulsar, and Fuseball contact
  deaths; `flippershot.wav` for player-shot destruction of Flippers, Pulsars,
  Fuseballs, Tankers, and Spikers.
- `zoomout.wav` at accepted ExitZoom entry; `zoomin.wav` at LevelApproach
  entry.

Zap resolution does not play for rejected targets, canceled timers, or enemies
removed by ordinary shots. Natural Tanker release, enemy escape/retreat,
non-destructive hits, and non-enemy targets do not use the enemy-destruction
sound.

**PROJECT DECISIONS:** a lane crossing emits at most one movement sound per
simulation update, even if a large input crosses multiple lanes. Separate
Raylib aliases permit overlapping one-shots for effects other than PlayerShot;
their four-voice cap prevents restarting existing sounds under bursts.
These choices preserve gameplay and avoid an unbounded stream of spinner ticks.
AudioSystem architecture, the silent/recording headless seam, bounded overlap
for non-PlayerShot effects, and resource/output-copy strategy are **PROJECT
DECISIONS**, not claims about Atari implementation internals.

**ARCADE VERIFIED / MANUALLY ACCEPTED (2026-11-03):** Neal directly compared
against original Atari Tempest behavior and Incitti. All implemented sound
effects and their timing remain correct; no gameplay regression was observed.
This acceptance specifically includes final PlayerShot single-channel playback.
These are Neal's listening observations, not conclusions from automated tests.

`bonus.wav` is loaded and has a semantic `BonusLife` event, but the current C#
game has no score-threshold extra-life award. It remains a required asset
intended for tracking alongside the other eleven WAVs. The event is intentionally
not emitted until the actual extra-life gameplay milestone exists; no lives
or score-rollover rules were added merely to exercise audio. Bonus playback is
deferred and is not included in the manual playback acceptance.

Manual launch commands:

```powershell
dotnet run --project src/Tempest.Game
dotnet run --project src/Tempest.Game -- --pulsar-test --lives 10
```

### Recorded-input round-trip playback (accepted and frozen)

This section supersedes the earlier note that replay-file persistence remained
deferred. Neal has completed manual visual acceptance of the record/replay
round trip; the recorded-input playback implementation is now frozen as accepted.

The new recording mode captures the effective `PlayerInput` and separate restart
input supplied to each `TempestGame.RunOneStep` call, in simulation-tick order.
The current main loop advances once per rendered frame at its 60 FPS target and
has no catch-up accumulator; a slow render frame slows simulation rather than
creating additional ticks. Recording therefore adds exactly one input frame for
each simulation call, including neutral input during frozen gameplay states.
Normal close saves the completed file using a same-directory temporary file and
a non-overwriting move. Forced termination does not preserve a partial session.

The originally accepted human-readable JSON schema used format version `1`.
It stores the deterministic random seed, starting scenario identifier
(`level1`), exact simulation-tick duration, and one ordered entry for each
tick. Each entry contains all `PlayerInput` fields and the separately sampled
restart control. The file stores only starting metadata and player inputs:
evolving enemies, player position, score, collisions, Spikes, level
transitions, and random outcomes remain the responsibility of the production
simulation. Loading rejects malformed data, unsupported identifiers/versions
or scenarios, and incomplete or non-contiguous frame sequences.

At that original acceptance point, file recording started only from a new
ordinary Level 1 game using default starting lives. It did not capture an
already-running game or support arbitrary scenarios. The commands used for the
accepted manual round trip were:

```powershell
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\manual-roundtrip.json
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\manual-roundtrip.json
Get-Content Temp\GameplayRecordings\manual-roundtrip.json
Remove-Item Temp\GameplayRecordings\manual-roundtrip.json
```

The recording command refuses an existing destination; close the game normally
to save and see the tick count. The playback command validates and loads the
file before opening gameplay, runs the normal simulation with its recorded seed,
then returns to live controls at the exact recorded boundary. User recordings
belong under the already-ignored `Temp/` directory; do not commit them. Curated,
tracked long-term playback assets would need a separate location and review.

Repeatability is expected only with the same compatible game implementation,
.NET runtime/random behavior, starting configuration, default initialization,
and per-tick inputs. This is not a cross-version or cross-runtime compatibility
promise. It does not provide state snapshots, migration, or protection against
changes to simulation logic. Automated headless round-trip tests are
infrastructure evidence, not visual acceptance. Manual comparison remains the
way to assess recognizable movement, firing, Super Zapper timing, enemy behavior
and the playback-to-live-control handoff.

Neal successfully recorded normal manual production Level 1 gameplay. Live
spinner/button controls behaved normally while recording, the playback file was
successfully created on normal exit, and starting a separate run from that file
reproduced the recorded gameplay visually. Neal judged the complete round trip
"100% perfect", 100% correct, and exactly what he wanted.

Recorded playback supports observation-focused manual validation: Neal can
concentrate entirely on watching gameplay behavior for problems without
simultaneously controlling the Blaster. Normal manual gameplay remains equally
important for validating controls, responsiveness, gameplay feel, difficulty,
and arcade fidelity from the player's perspective. These are complementary
validation methods, not substitutes for one another.

The original Level 1 input/frame mechanics remain frozen as accepted.
Attract mode, idle detection, replay playlists, replay UI/browser or selection
UI, replay editing, automated visual assertions, replay compatibility or
migration infrastructure, curated long-term playback assets, and other
advanced replay features remain deferred until there is a concrete future need.

### Silent offline playback-to-MP4 export (manually accepted)

`--export-playback-video <recording> [output.mp4]` is an accepted
**DEVELOPMENT / TESTING UTILITY** for converting a deterministic gameplay
recording into reviewable video. This is a **PROJECT DECISION**, not arcade
behavior evidence, and it does not change simulation, gameplay, recording,
playback controls, or adaptive Test Player behavior.

The exporter restores the existing production playback session, advances
exactly one fixed simulation tick per output frame, and renders the resulting
normal gameplay and HUD through the production `VectorRenderer` in a hidden
Raylib graphics context. It writes the centered 960x1280 portrait viewport at
60 FPS and excludes development diagnostics outside that viewport. Conversion
is not host-paced to real time. The resulting MP4 is silent H.264/YUV420p.

FFmpeg is an external runtime dependency resolved from `PATH` or supplied as a
full path through `--ffmpeg-path`. The project does not install, download, or
redistribute it, and validates the selected executable's `libx264` support.
Incomplete temporary output is removed on failure or cancellation.

An omitted output path uses the recording directory and base name, replacing
`.json` with `.mp4`. The exporter selects the first available base,
`-2`, `-3`, and subsequent name; existing files are preserved. Concurrent
automatic exports reserve distinct destinations safely. Explicit output paths
remain supported and retain no-overwrite protection.

**MANUALLY ACCEPTED BY NEAL (2026-12-27):** MP4 appearance, output size,
conversion time, automatic filename generation, and preservation of existing
MP4 files through numeric suffixes all passed. Synchronized audio, direct live
gameplay recording, and replacement of FFmpeg with a native or integrated
encoder remain intentionally deferred.

## Self-describing production recording format v2 (manually accepted)

The file-recording extension preserves the manually accepted Level 1
record/playback baseline and gives new production recordings a canonical
`GameplayStartupConfiguration`: starting displayed production level,
effective starting lives, rim-speed multiplier, and random seed. The level is
resolved through the same `LevelProgression` production catalog used by
`--level N`; the serialized file does not contain `LevelConfiguration` data.
Only implemented production Levels 1–7 are accepted today.

New JSON retains the `tempest-gameplay-input` format identifier and uses
version 2 with these startup fields: `StartingDisplayedLevel`,
`StartingLives`, and `RimSpeedMultiplier`. It also retains `Format`,
`Version`, `RandomSeed`, `DurationTicks`, `Frames`, and the version-1
`StartingScenario` member, whose version-2 value is the stable category
`production`. Each frame retains `SimulationTick`, `RestartPressed`, and the
complete input fields `Fire`, `MouseDeltaX`, `Left`, `Right`, `ZapPressed`,
and `ControllerAxis`. Unknown JSON members remain rejected. Version 1 is
read using its original strict schema and defaults to Level 1, 3 lives and
rim speed 1.0; its seed and frames are unchanged. Version 2 is not expected to
be readable by older builds.

The supported file-command grammar starts with a transport flag and filename,
then permits compatible options in any order:

```text
--record-gameplay <file> [--level N] [--lives N] [--rim-speed N] [--speed N] [--spinner-sensitivity N] [--game-over-density N]
--playback-file <file> [--speed N] [--game-over-density N]
```

Recording defaults resolve to Level 1, 3 lives and rim speed 1.0 before the
generated nonnegative seed is selected. Duplicate, missing, malformed,
unsupported-level and unknown arguments fail before window startup.
Special development scenarios are incompatible with file recording and
playback. Playback rejects explicit `--level`, `--lives` and `--rim-speed`
overrides even when they match the file; the recording is authoritative for
all simulation identity. The positive finite `--game-over-density` multiplier
is renderer-only, composes with either file mode, and is intentionally not
serialized.

### Interactive pacing diagnostic

`--speed <multiplier>` is a **DEVELOPMENT / DIAGNOSTIC PROJECT FEATURE** for
live play, recording, and visible playback. Its accepted range is 0.25–4.0
inclusive; omission and `--speed 1` both retain the normal 60-FPS target. The
requested target is `60 * multiplier`, converted to integer FPS by rounding to
the nearest integer with exact half values away from zero. Headless playback
rejects the option and remains unthrottled.

Only the interactive host-loop rate changes. Each ordinary loop still makes
one simulation step and one draw, so every gameplay value and rule remains
unchanged per tick. The setting affects wall-clock time for all tick-driven
behavior, while input sampling and rendering remain coupled to the loop.
There is no catch-up simulation if the host misses its target. Audio samples
keep their normal rate and pitch; event spacing changes with gameplay pacing.
Recordings continue to contain only per-tick inputs; `--speed` is not a
recorded setting. This diagnostic is not ROM-backed behavior or a difficulty
control, and is not evidence that the accepted 1.0 speed should be retuned.

**MANUALLY ACCEPTED BY NEAL:** Live gameplay and existing recorded-gameplay
files were tested at slower and faster settings; the feature worked as intended
with no problems reported. Recorded files play correctly at different visible
speeds. Pause, forward/grouped stepping and reverse scrubbing preserve their
simulation-boundary behavior at different selected speeds. Faster playback is
particularly useful for inspecting several recorded levels quickly, and the
diagnostic is expected to help test harder future levels. The accepted default
remains 1.0. Neal's subjective observation that approximately 0.95 might feel
slightly closer to his arcade machine was minor and does not justify changing
the default or tuning normal gameplay; it is not evidence of arcade timing.

The startup configuration and seeded `Random` are applied before
`TempestGame` constructs the Game Over sequence or production wave, so initial
random consumption remains in the same order as the recording. The same
normal production initializer handles direct Levels 1–7, including Level 5
geometry, Spikes, `$53` Flipper policy and onward Level 5-to-6 progression.
The accepted input contract is unchanged: one effective frame per
`RunOneStep`, including neutral/restart frames; no tick renumbering; recorded
input ends at its original duration and live input resumes immediately after.
The existing full-game restart policy is also retained: a production campaign
restart begins at Level 1 and restores configured starting lives while
retaining the rim-speed multiplier.

User recordings remain disposable files under ignored `Temp/` and are not
committed. File writing remains at normal window close, uses a temporary
sibling, and refuses to overwrite an existing destination. No playback
controls, snapshots, seek/loop behavior, overlays, signatures, or headless
runner are part of this milestone.

Automated format/parser/startup and deterministic replay tests cover the
version-2 implementation. **RECORD / PLAYBACK VERSION 2: MANUALLY ACCEPTED.**
Neal manually tested a direct production Level 5 recording and separate
playback. Playback restored production Level 5 and 10 lives; reproduced
Blaster movement and firing, Super Zapper use, deaths if any occurred, and
Level 5 enemy/Spike behavior; progressed to Level 6 correctly if the recording
reached that point; and returned to live control normally when recorded input
ended. Neal found no problems. This is acceptance of the C# implementation,
not new arcade evidence. Malformed-file cases and every automated edge case
were not manually verified.

Playback speed, backward stepping, rewind, automatic looping, playback
start/end frame, true seeking, snapshots, deterministic state signatures, a
dedicated headless playback runner, playlist/browser UI, and attract-mode
integration remain deferred.

### Live spinner/mouse sensitivity diagnostic

`--spinner-sensitivity <multiplier>` scales the live horizontal mouse delta
used as Tempest's spinner control. Default is `1.0`; finite invariant-culture
values from `0.1` through `4.0`, inclusive, are accepted. Neal's physical USB
spinner is observed to move the Windows cursor horizontally and is read through
the existing `Raylib.GetMouseDelta().X` path. The same multiplier applies when
an ordinary mouse is used horizontally. Vertical movement, wheel, buttons,
keyboard and controller input are not scaled; direction mapping and open
Level 8 endpoint behavior remain as accepted.

Scaling occurs at live input acquisition before simulation and recording
receive the `PlayerInput`. Fractional deltas remain floats. There is no new
clamp, smoothing, dead zone, filtering, or Windows pointer/device setting
change. Live recordings store effective scaled per-tick input without adding a
recording field; visible and headless playback do not rescale it and reject
this option. Input diagnostic mode rejects it as inapplicable. The setting is
independent of `--speed`.

This is a **DEVELOPMENT / DIAGNOSTIC / MANUAL-CALIBRATION PROJECT FEATURE**,
not ROM behavior, an arcade difficulty setting, tube geometry, or automatic
hardware calibration. **MANUALLY ACCEPTED BY NEAL:** the feature works
correctly, all manual tests passed, clockwise/counter-clockwise behavior
remains correct, and no blocking gameplay regression was found. Neal manually
tested approximately `0.8` and found it improved control with his physical
spinner. This is a manually observed optional calibration alternative, not a
universal, arcade-verified, ROM-backed, accepted-default, or required hardware
value; the default remains `1.0`. This multiplier is not a literal Atari
spinner-count conversion, and no further tuning is required for this
milestone.

### Shared deterministic playback session and visible controls — Phase 2 manually accepted

**PHASE 1 AUTOMATED ACCEPTANCE PASSED. VISIBLE RECORDED-PLAYBACK CONTROLS
PHASE 2: MANUALLY ACCEPTED.**

`GameplayPlaybackSession` owns a validated production startup configuration,
the normal `TempestGame`, the replay source/cursor and deterministic forward
execution. Boundary 0 is the restored startup before recorded frame 0;
consuming frame N calls `RunOneStep` once and produces boundary N+1. The
session's `RunToBoundary(N)` advances only through those same single steps,
rejects out-of-range and earlier targets, and reports completion at the exact
recording duration without consuming an extra frame.

`GameplayStateSummary` is an immutable, bounded copy of playback/startup
metadata, selected live game values and stably ordered Flipper diagnostics.
The session remains Raylib-independent. Visible `--playback-file` delegates
its cursor, boundary, frame retrieval, playback input gates, production
`RunOneStep` execution and completion state to the session. A small
`VisiblePlaybackController` owns only pause/resume, one-tick forward step and
one-time completion-report state. The compatible built-in Level 1 profile
also uses the session. The Level 4 profile retains its terminal diagnostic
startup and existing visible playback path because the production session
does not model that startup contract.

Neal manually accepted the initial visible playback and the repeat/group
navigation refinement. Space toggles pause/resume on a press edge. While
paused, each Right Arrow tap advances exactly one recorded tick; one tick per
tap is ideal. Held Right repeats that same one-tick operation on Raylib's
native `IsKeyPressedRepeat` events, and release stops repeats. The accepted
workflow is playback scrubbing: move quickly through uninteresting portions,
release near an event, and inspect it one tick at a time. Neal accepts the
native repeat cadence as-is; its incidental resemblance to real-time playback
is not a speed requirement and must not be retuned toward real time.

Shift+Right advances five sequential ordinary ticks. Each native Right repeat
while Shift remains held executes another five-step group. At the end,
navigation stops at the final boundary without consuming a nonexistent frame.
While running, Right events do not add steps: each outer iteration still
advances one ordinary recorded frame. No held-key polling or per-render-frame
stepping is used.

Debugger commands are separate from `PlayerInput` and are never recorded.
They do not activate Super Zapper or move the Blaster. Every forward tick
still executes the ordinary production session step in sequence, preserving
frame input gates and audio. Near completion a group advances only through
remaining recorded frames. While paused, the outer window loop remains
responsive and redraws the same game state without advancing simulation,
tick-based presentation or audio events; existing voices may finish naturally.
Each step's ordinary audio events can play once.

A small uppercase `PAUSED  boundary / duration` overlay uses the shared
`VectorFont` and reflects the boundary after either one- or five-tick
navigation. Running playback reports completion once. If a paused operation
consumes the final frame, the final state renders and remains paused; no live
input or nonexistent frame is consumed. Further Right events do nothing at
the final boundary. Neal accepted this behavior, the existing audio policy,
and Space resuming the live-input path on the next outer iteration, restoring
ordinary gameplay mappings.

These are C# playback/debugger decisions, not arcade behavior evidence.
Recording v1/v2 schemas and production simulation are unchanged.

### Phase 3B backward scrubbing — manually accepted

**REVERSE RECORDED-PLAYBACK SCRUBBING PHASE 3B: MANUALLY ACCEPTED.** Neal
tested the real 12,761-tick `Temp\GameplayRecordings\levels1-7.json` and
reports, "This is perfect. It does everything I need it to do." He especially
values holding Shift for faster navigation. The accepted editing-style
workflow is to hold Left or Right to scrub, release near an event, tap an
arrow for exact one-tick inspection, and hold Shift with an arrow for repeated
five-tick groups. Space remains pause/resume; native repeat timing is not
retuned.

While paused, Left tap/repeat requests -1 boundary and Shift+Left tap/repeat
requests -5 ticks, clamped at zero. Right and Shift+Right retain +1 and +5
ordinary sequential simulation ticks. The tested round trips are
N -> Left -> N-1 -> Right -> N and
N -> Shift+Left -> N-5 -> Shift+Right -> N. The paused debugger can rewind
from the final recorded boundary without forcing live-input handoff.

Backward navigation constructs a fresh session from recorded startup, silently
replays ordinary frames from boundary zero to the exact target, then replaces
the active visible session. It does not reverse simulation operations.
Intermediate ticks are not rendered; the existing window remains open and
the paused overlay follows the reconstructed state. Historical audio is
suppressed and the visible audio provider is retained for later steps,
including after repeated reconstruction. Debugger controls remain outside
`PlayerInput` and do not modify recording contents. Live-input handoff remains
one-way; after resume, Left/Right are live movement, Space is Super Zapper,
and unrecorded play cannot be rewound.

Neal confirms replay-from-start remains responsive while scrubbing late in
the recording, so snapshots are not currently needed. No formal benchmark was
performed or claimed; snapshots remain deferred absent a demonstrated need.
Recording v1/v2, metadata, frame format, strict validation and read-only
playback are unchanged, as are Phase 3A's `--headless-playback`, `--boundary`
and `--json` semantics. This is accepted C# debugger behavior, not arcade
behavior evidence.

### Paused playback screenshot capture — manually accepted (2026-11-07)

**PAUSED-PLAYBACK SCREENSHOT/PLAYBACK MILESTONE: MANUALLY ACCEPTED.**
On 2026-11-07, Neal confirmed screenshots save correctly under
`C:\Users\nrnob\source\repos\Tempest\UserData\Screenshots\` and Ctrl+Shift+S
captures only while visible file playback is paused. Pause/resume, forward
stepping and reverse stepping work as designed. He manually inspected the
saved screenshots and confirmed valid gameplay captures at the selected
playback boundaries. This is final acceptance of the C# development-tooling
milestone, a **PROJECT DECISION**, not ROM-backed or new arcade behavior
evidence. The earlier path-correction manual-retest gate is now satisfied.

Investigation of the installed Raylib-cs 8.1.0 package confirms it bundles
native Raylib 6.0. `Raylib.TakeScreenshot(string)` is available, but neither
the binding nor the native runtime API exposes a screenshot-key setter or
runtime disable switch. Raylib 6.0 `rcore.c` handles `KEY_F12` by writing
`screenshot%03i.png` in the process working directory. Native F12 remains
active and cannot be disabled through supported configuration; rebuilding/
replacing Raylib and platform-specific hooks/interception are out of scope.
Neal's diagnostic of the prior physical screenshot attempt observed exactly
one logical F12 event, no F11 event, no Tempest capture request/destination,
and a new native `screenshot000.png`. The earlier F11 separation assumption
was wrong; the project-owned path had not fired.

Tempest now uses Ctrl+Shift+S while paused visible file playback. Either
Control and either Shift key work; S is press-edge based. The project has no
conflicting S or Ctrl+Shift+S mapping. Ctrl is otherwise fire during live play, but
paused file playback does not read `PlayerInput`. F12 remains Raylib-owned and
is not a Tempest command. The opt-in `--screenshot-key-diagnostic` samples
Control/Shift state and S/F12 press edges for one 18-frame window after the
first S or F12 press, then reports once: chord observations, request,
Raylib-relative path, expected full destination, file existence/length, and
new or overwritten generic screenshot files. It does not log unrelated keys.

Neal's pre-correction diagnostic proved Ctrl+Shift+S was detected, F12 was
false, a project capture request was created, and no generic native screenshot
appeared. The project file was absent because the absolute Windows path handed
to Raylib 6 was mangled by prepending the process working directory. The
correction retains the full .NET path for directory creation, collision-safe
reservation, output verification and success reporting, but passes Raylib a
forward-slash relative path. Errors report both the Raylib path and expected
full path.

The current development data root is the process working directory, not
`AppContext.BaseDirectory` (the application binary root). From the repository
root, screenshots go beside `Temp\` to `UserData\Screenshots\`; no
`bin\Debug\net9.0\UserData` is used. Root-level `UserData/` is ignored. The
first accepted capture creates `UserData\Screenshots`; startup creates no
directory, and screenshot capture does not create
`UserData\GameplayRecordings`. A future packaged standalone build can provide
its own suitable application data root; packaged-root detection is out of
scope.

Bare recording filenames now resolve coherently under development-root
`UserData\GameplayRecordings\`; explicit relative paths such as
`Temp\GameplayRecordings\...` and absolute paths retain their semantics.
Existing recordings are not moved or rewritten. Recording format, startup
metadata, gameplay/playback behavior, and the established capture order
(gameplay and PAUSED overlay, capture callback, then drawing completion) are
unchanged. Ctrl+Shift+S remains paused visible file playback only, separate
from `PlayerInput`, and does not advance simulation, boundary, cursor or RNG.
The corrected path and screenshot/playback workflow are now manually accepted.
Collision-safe repeat suffixes and capture isolation remain covered by
automated tests; Neal's final acceptance confirms saved image validity and
the selected playback boundaries.

The separate Blaster-hit enemy explosion remains deferred; Neal observes a
brief arcade explosion while the current C# enemy disappears immediately.

### Headless recorded-playback analysis — Phase 3A manually accepted

**HEADLESS RECORDED-PLAYBACK RUNNER PHASE 3A: MANUALLY ACCEPTED.** Neal
tested real recordings under ignored `Temp\GameplayRecordings\`; they remain
disposable development files and were not committed. For
`testlevel5-3.json`, a request for boundary 4820 reached exactly 4820/7260,
leaving 2,440 frames with `RequestedBoundaryReached`. Completion reached
7,260/7,260 with zero remaining frames and `RecordingCompleted`, ending in
Level 7 Complete with score 21,805 and 8 lives. Boundary 999,999 was rejected
with exit code 5 and the valid range 0 through 7,260.

`level1.json` completed at 797/797 in Level 2 Approach with score 1,725 and
20 lives. `levels1-7.json` completed at 12,761/12,761 in Level 7 Complete
with score 39,545 and 15 lives. Neal reports the real 12,761-tick recording
completed without perceptible delay in ordinary development use. No formal
timing instrumentation or benchmark was used or is needed.

`HeadlessGameplayPlaybackRunner` accepts a validated recording or recording
path and delegates every tick to `GameplayPlaybackSession`, the same
production session used by visible file playback. Boundary 0 is restored
startup before frame 0; after D recorded frames the state is at boundary D.
Run-to-boundary stops exactly at N, rejects negative/over-duration targets
and does not consume frame N. Run-to-completion executes all recorded frames,
even through Game Over, Level Complete, death or another non-Playing state.
The runner has neither live-input polling nor visible live-input handoff.
Its optional in-process observer receives immutable summaries at boundary 0
and after each sequential step; it cannot access mutable game entities.

The thin development CLI dispatches before Raylib window, audio-device,
input, renderer and frame-pacing setup. It uses `SilentAudioEvents`, runs
sequentially without real-time delays, and reads recordings without modifying
them. Human-readable output is the default. `--json` emits a stable explicit
camel-cased diagnostic DTO with requested/achieved boundary, duration,
remaining frames, completion reason, selected copied gameplay state and
stably ordered Flipper details. Exit codes are 0 for success, 2 for invalid
command, 3 for recording load/validation failure, 4 for simulation exception,
and 5 for an out-of-range boundary. Simulation exceptions are printed with
type, message, stack and inner-exception details.

Example diagnostics:

```powershell
dotnet run --project src\Tempest.Game -- --headless-playback <recording-file>
dotnet run --project src\Tempest.Game -- --headless-playback <recording-file> --boundary 4820 --json
```

Accepted deterministic gameplay recordings may also have versioned checkpoint
profiles containing compact semantic state summaries. These profiles are
regression oracles: normal tests replay the recording, compare the first
semantic boundary mismatch, and never rewrite the profile. Regeneration
requires explicit authorization after a legitimate accepted behavior change.

For Copilot investigation, compare fresh JSON summaries at N-1, N and N+1,
then add a focused typed regression test for any confirmed change. The CLI
does not implement an assertion language or first-divergence comparison.
Recording v1 compatibility (Level 1, three lives, rim speed 1.0), v2 startup
metadata, and recording schemas remain unchanged. Accepted playback controls
include Space pause/resume, Right +1, Shift+Right +5, Left -1 and Shift+Left
-5 while paused. The runner is read-only and provides VS Code Copilot a
project-owned boundary/state interface for the same recording Neal can scrub
visually; comparisons of nearby fresh runs can guide focused regression tests.
Phase 3B backward visual scrubbing is manually accepted using replay-from-start
reconstruction; Neal confirmed responsiveness on the real 12,761-tick
recording, so snapshots are not currently needed. Paused-playback screenshot
capture and its corrected UserData output are manually accepted as of
2026-11-07, including pause/resume and forward/reverse stepping. A Blaster-hit
enemy still disappears immediately in C#, while Neal observes a brief small explosion in the arcade;
that separate visual-fidelity issue remains deferred. These are accepted C#
tool and workflow decisions, not arcade behavior evidence.

**NEAL-OBSERVED / DEFERRED VISUAL-FIDELITY GAP:** A Blaster-hit enemy
currently disappears immediately in the C# game. Neal observes that the
original arcade briefly replaces a destroyed enemy with a small explosion
animation. This is a separate deferred presentation milestone; it was not
implemented in Phase 2 and is not new source-backed arcade evidence.

### Headless Test Player measurement baseline — December 15, 2026

**2026-12-16 cross-level firing-analysis correction — COMPLETE.** The saved
eight-seed Levels 8/12/16, 20/24/27.34375 Hz evidence was corrected from
immutable lifetime and event artifacts without gameplay reruns. The corrected
cross-run physical identity is cadence + seed + displayed level + species +
origin + `PhysicalActorId`; lifetime identity adds `LifetimeId`. Raw actor-ID
collisions across seeds are distinct physical actors. Lifetime episodes and
physical-actor shot distributions remain separate. The correction found
three-shot Tanker and Spiker lifetimes that the original report had omitted.
No production cadence or firing behavior changed.

**DEVELOPMENT-ONLY / READY WITH DOCUMENTED BASELINE FAILURES.** The adaptive
headless player, fixed seed banks, randomized sampling, paired A/B support,
passive actor/lifetime telemetry, ordinary/cargo Flipper identity, and
firing-specific statistical aggregation are implemented as test/development
infrastructure. Fresh focused validation passed 81 headless/telemetry tests
and 55 relevant Tanker/Spiker firing tests. A fresh Release build passed with
0 warnings and 0 errors.

**2026-12-15 statistical reporting correction — ACCEPTED.** The 20-pair
Level 1 and Level 7 pilot completed 80 simulations without rerunning the
experiment. The accepted correction keeps gameplay seed pairs as the bootstrap
resampling unit, sorts replicate means before 2.5%/97.5% lookup, and records
explicit `VariantB-Minus-VariantA` metadata without reversing arbitrary variant
order. For 27.34375 Hz minus 20 Hz, corrected Tanker and Spiker 95%
bootstraps are respectively `+9.2424044705` to `+18.0065566378` percentage
points and `+3.4232825407` to `+24.5121210392` percentage points. These are
descriptive C# pilot results, not arcade-verified cadence or equivalence.

The original Level 1 247-shot totals at both frequencies do not establish
scheduler independence. The pilot retained 2,284 eligible firing decisions at
20 Hz and 2,729 at 27.34375 Hz. Flippers remain in the shared opportunity
phase; opportunity timing, random checks, allocations, trajectories, and
distributions are separate from successful-shot totals.

The original pilot JSON and corrected derived summary remain outside the
repository in the protected Copilot session-state directories. They were not
overwritten or used for gameplay reruns.

The full suite passed 2,792 of 2,802 tests. The ten failures are established
baseline conditions: one Level 3 / ExitZoom accepted-recording mismatch,
two Level 6 firing tests, five Level 15 Fuseball/identity tests, and two
Level 26 cargo reconstruction tests. The reconciliation report establishes
that the nine non-playback failures predated telemetry and were reproduced
with the same assertions; the Level 3 mismatch has an established prior
signature. Telemetry is passive and was not used to tune firing, cargo,
movement, player policy, or accepted recordings.

Pulsar/Fuseball adaptive support, visible adaptive play, machine-learning
attract mode, statistical firing-frequency experiments, and firing-frequency
arcade-fidelity conclusions remain deferred. The next authorized milestone is
read-only Atari ROM Flipper firing architecture investigation, with no
gameplay implementation in this checkpoint.

### Headless Test Player timing-data strategy — December 16, 2026

**NEAL-SPECIFIED / DEVELOPMENT-ONLY / MANUALLY ACCEPTED FOR THE CURRENT
TIMING-DATA OBJECTIVE.** The integrated Level 7 Test Player strategy is
accepted as sufficiently effective for planned enemy-firing measurements. It
is not accepted as complete expert Tempest play, and its acceptance does not
establish arcade fidelity.

The accepted integrated policy keeps exit lane preparation and firing,
enemy-projectile interception/evasion, rim-Flipper combat, and
prospective-lane safety in separate policy concerns. Read-only state is
captured from the production simulation and converted to ordinary
`PlayerInput`; normal production movement, shooting, collisions, deaths,
progression, and enemy behavior remain unchanged. The Test Player does not
learn during play and uses no machine learning.

Fixed-seed and randomized-seed modes remain distinct. Fixed seeds support
reproducible A/B comparisons and playback; randomized seeds support broader
sampling. Passive telemetry records outcomes and does not steer player policy
toward a desired measurement. Super Zapper use remains scenario-controlled,
with disabling required for clean enemy-lifetime/firing measurements.

Manual acceptance includes anticipatory exit preparation, accepted exit lane
and Spike handling, firing during exit/descent, and all reviewed exits
completing correctly. Enemy-projectile defense detects credible incoming
projectiles, normally uses available Blaster fire for interception, evades
when interception is unavailable or inappropriate, avoids unnecessary
oscillation, and resumes ordinary play after the threat clears.

Rim-Flipper combat gives immediate survival priority and prefers one normal
shot against an attacking or pivoting rim Flipper when shot availability
allows; otherwise it evades by moving under/past or away under the existing
safe-lane policy. Movement and Fire may occur simultaneously.

Prospective-lane safety evaluates the next lane before entry. It rejects a
relevant observable incoming projectile and a high-rim Flipper whose
observable destination is the proposed lane. Ordinary targeting and defensive
lane selection use the same safety concept. If no safe alternative exists,
the policy remains in place rather than manufacturing a false safe lane.

Neal judged the final post-correction player slightly more cautious and
better defensively, sufficiently effective for useful timing-data collection,
and no further defensive or survival refinement is required for that objective.
The final five accepted post-correction seeds were Level 7 with 20 lives,
normal mortality, Super Zapper disabled, 27.34375-Hz requested enemy-firing
opportunities, and a 12,000-tick bound:

- seed 1558015003: Level 10, Playing, 19 lives, 1 completed death;
- seed 1950150346: Level 9, Playing, 18 lives, 2 completed deaths;
- seed 1382399979: Level 10, PlayerDying, 18 lives, 2 completed deaths plus
  an active final death lifecycle;
- seed 1491869523: Level 9, Playing, 14 lives, 6 completed deaths;
- seed 961028781: Level 9, ExitDelay, 18 lives, 2 completed deaths.

These outcomes are developmental scenario evidence, not acceptance criteria
for higher displayed level. The five recordings remain protected local
assets and are replayable through the production playback mechanism.

The prior five-recording death attribution established 18 death-lifecycle
starts: 11 Flipper collision starts and 7 enemy-projectile collision starts.
It identified multiple-Flipper convergence, one-Fire-per-continuous-threat
latching, movement into destination lanes, re-entry into dangerous projectile
lanes, late/interrupted interception, Spike-obstructed shots, and multiple
projectile pressure. The prospective-lane correction addressed hazard lane
entry and destination-lane safety only; it did not perform a new complete
death-attribution pass and did not eliminate every previously observed cause.

Known non-blocking limitations include multi-Flipper/second-shot latching,
multiple same-lane projectile handling, Spike-obstructed interception, late
interception, broader offensive targeting, expert-like general play, and
future visible adaptive play. Neal observed that the current player attacks
Spikers in the tube prominently but does not aggressively target Tankers or
below-rim Flippers/enemies. He expects more offensive destruction could reduce
rim pressure in a future milestone. This is a development hypothesis, not a
proven result, and offensive refinement is explicitly deferred.

Recorded deterministic playback, adaptive headless play, visible playback,
automated mechanics tests, and Neal's normal manual gameplay remain
complementary. The Test Player itself does not prove arcade firing fidelity;
its manual MAME timing observations remain external evidence.

### Adaptive Test Player final acceptance (2026-12-23)

**DEVELOPMENT-ONLY / FINAL MANUAL ACCEPTANCE: PASS / DEVELOPMENT COMPLETE.**
Neal completed multiple full Levels 1-99 campaigns with different deterministic
seeds without losing a life. After the starting-lives integration he verified
the 3-life default, the positive `--lives N` override, completion of Levels
1-99, approximately 20 additional levels beyond Level 99, continuous
post-Level-99 play, and no deaths during that extended campaign. The accepted
targeting, movement, and defensive strategies remain satisfactory. Possible
minor refinements are indefinitely deferred.

The completed development controller includes predictive Tanker attack
planning, offensive Flipper and rim-Flipper targeting, final-step rim safety,
predictive Fuseball and Spiker interception/avoidance, Pulsar and released
Pulsar anticipation, complete-route planning, projectile defense, safe-exit
routing, emergency and end-of-wave Super Zapper use, deterministic seeds,
direct levels, visible speed control, recording/playback, and bounded headless
campaigns. It starts with 3 lives in both visible and headless modes unless
`--lives N` is supplied.

Visible play supports Levels 1-99 starts and then continues through the
production Level 99 repeat until normal Game Over or quit; the bounded
headless mode retains its explicit Level 99 and time/process limits. Recording
captures the controller's executed, production-gated inputs through the
ordinary recording format. The controller consumes production-derived state
and emits ordinary `PlayerInput`; it does not replace production movement,
collision, damage, RNG, progression, enemy behavior, or scoring.

This is a **DEVELOPMENT-ONLY** test and diagnostic player. Its strategies do
not reproduce or claim original arcade AI and are not
**ARCADE-OBSERVED**, **ROM-BACKED**, or **REFERENCE-DERIVED** behavior. Its
accepted manual status is a **PROJECT DECISION** for development tooling.
Focused automated tests establish mechanical and deterministic contracts;
they do not independently establish Neal's manual full-campaign observations.

### Independent headless campaign testing and reconstruction (accepted 2026-12-26)

**DEVELOPMENT-ONLY / PROJECT DECISION / MANUAL ACCEPTANCE: PASS.** The
`--headless-campaign-runner` mode provides independent Windows-terminal
execution for sequential fresh-seed campaigns without VS Code Copilot or
interactive game launch. It reuses the accepted `VisibleAdaptivePlayerController`
and `HeadlessAdaptiveCampaignRunner`; no adaptive offensive/defensive policy,
prediction horizon, gameplay timing, or enemy behavior was changed.

Each invocation supports a session-duration limit, sequential optional seed
count, starting seed, selected starting and ending levels, lives, independent
campaign timeout, output directory, and optional deterministic failure
recording. The independent runner defaults to Levels 1-96; explicit ranges
through Level 99 remain supported. This utility range is a **PROJECT DECISION**
for development testing and does not change production level definitions.
Every seed receives a fresh controller, game, RNG, score, lives, and policy
state.

Incremental JSON Lines record campaign results, every available Blaster death
event, and runtime failures. The unique session directory also contains start
identity and machine-readable and human-readable summaries. Optional
`--record-campaign-failures` retains the exact adaptive input prefix from the
campaign's original launch and creates an ordinary version-2 gameplay
recording for deaths, timeouts, interruptions, exceptions, or other qualifying
failures. Its metadata associates the campaign, result, death/failure event,
terminal endpoint, and replay boundary; visible and headless playback use the
original seed/start/lives and normal deterministic playback path. Recording is
opt-in and does not affect adaptive decisions. The `PrimaryEvent`
deserialization correction preserves strict JSON loading for both generated
metadata and the original accepted failure recording.

Pressing Q requests graceful termination after the active campaign; Ctrl+C
retains its existing simulation-tick interruption path. Both request paths
persist completed records and finalize the session without starting another
campaign. Completion, life exhaustion, timeout, exception, interruption, and
graceful stop remain distinct outcomes; timeouts and exceptions are not
reported as successful.

Neal manually ran:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 5m --starting-seed 1235
```

On December 26, 2026, seeds 1235-1239 all completed through Level 99. The
session recorded one death, zero timeouts, zero exceptions, normal
`SessionDurationReached` termination, and a valid results-directory report.

Visible `--reproduce-level N` reconstruction is distinct from direct startup.
It advances one existing bounded controller and `TempestGame` headlessly from
the original start until natural entry into the requested level, preserving
the same RNG stream, score, lives, global state, and
`AdaptiveOffensivePlayerPolicy` instance. The visible window opens paused at
the target's fresh `LevelState.Approach`; Space resumes ordinary adaptive play.
No recorded death is required. Reconstruction remains a **DEVELOPMENT-ONLY**
utility and is deterministic only for the same source revision, seed, original
start/lives, and configuration.

The visible Test Player's accepted default is 3 lives; `--lives N` remains an
explicit positive override. The adaptive controller strategy is unchanged.

The execution investigation measured a typical Levels 65-96 campaign at
approximately 38-42 seconds under the observed conditions. Session setup and
finalization were negligible, disabled recording added no per-tick work, and
the runner bypassed rendering and audio initialization. One telemetry-history
allocation optimization had only uncertain, small potential benefit, so no
optimization was warranted.

Ten consecutive Levels 65-96 campaigns in one process allocated approximately
147-155 GB cumulatively per campaign yet showed no persistent managed-memory
growth. Post-warmup working set remained approximately 63-67 MiB, and a
separate post-session diagnostic full GC reduced live managed memory to about
0.775 MiB. Cumulative allocation is allocation activity, not simultaneously
occupied memory. No memory-retention problem or memory optimization was
demonstrated, and the measurements were not repeated for closeout.

Neal manually accepted failure reproduction, the `PrimaryEvent` correction,
Option C reconstruction, and the runner range/Q/lives workflow. Automated
results remain separate evidence: 120 deterministic failure-recording tests,
117 playback-correction tests, 134 reconstruction regressions, and 90
runner-range/graceful-stop regressions passed in their respective runs.
Those totals are not a single combined suite count, and they do not replace
the manual acceptance of visible behavior.

### Adaptive Test Player accepted survival refinements (2026-12-24)

**DEVELOPMENT-ONLY / MANUAL ACCEPTANCE: PASS.** The accepted controller now
consolidates five interdependent protections without replacing aggressive
offense:

1. Predictive last-resort Super Zapper use checks production destruction
   delays and proven alternatives, preserving ordinary action and offensive
   Zapper behavior when survivable.
2. Validated ordinary survival actions execute the controller's existing legal
   movement, firing, and combined movement/Fire decisions and reevaluate on the
   next update.
3. Proactive escape enforcement intervenes only when waiting would close the
   last valid route; it does not create persistent defensive retreat.
4. Rim-Flipper offensive ownership cancels a displaced open-rim defensive
   route. This corrects the manually accepted seed 220 exception while
   preserving continued legal offense.
5. `PotentialCargoReleaseLanes` is a narrowly gated defensive envelope beside
   exact `CargoReleaseLanes`. It accounts for same-update Tanker cargo capacity
   expansion, correcting seed 224 without altering production admission,
   collision, identity, RNG, or release behavior.

These changes share the existing predictive, route-validation, maneuver
cancellation, and safe-Fire machinery. Defensive systems protect aggressive
offense rather than replace it. No production gameplay behavior changed.

Focused validation covered 50 controller tests and all 8 Pulsar cargo
lifecycle tests. Seeds 224, 1, 85, and 93 completed through terminal Level 99
with zero deaths and zero controller exceptions in the recorded correction
validation. A fresh Release build and historical `git diff --check` passed.
Neal manually accepted visible adaptive gameplay and the consolidated
survival behavior. For seed 224 he confirmed survival, Tanker destruction,
immediate destruction of the released Pulsars, and continued aggressive
offense. This is not a claim that every deterministic seed was manually
reviewed.

Adaptive controller regression tests should primarily protect behavioral
invariants rather than incidental historical lane, level, or tick selections.
Exact deterministic values remain appropriate when they are essential to the
behavior under test, but strategy changes may legitimately alter routes,
timing, and selected targets. Historical exact-decision expectations must not
override accepted behavior or conceal illegal movement, a missed survival
action, stale maneuver ownership, or a genuine regression. Successful campaigns
supplement these focused contracts; they do not replace them.

Closeout validation must use the exact staged candidate. Unrelated production
changes that only alter deterministic controller trajectories are not missing
implementation dependencies; a required dependency must be necessary for the
accepted controller to compile or preserve its essential behavior.

### Level 5 post-death invalid-direction fix (manually accepted)

**NEAL-OBSERVED / PRODUCTION-LIFECYCLE-REPRODUCED / C# ROOT CAUSE PROVEN /
FIX IMPLEMENTED / MANUALLY ACCEPTED.** Neal's failure trace identified an
unhandled `ArgumentOutOfRangeException("direction")` from
`Flipper.BeginPivot()` through `Level.CalculateDirectedLaneTransition()`;
the abnormal CLR result was `-532462766`. The production-realistic regression
used Level 5 Tanker cargo release, cargo/Blaster collision, death and
re-entry. Death discarded runtime entities while preserving unresolved cargo
identity in the ledger. The identity returned as a fresh Egg, and
`CreateFreshTankerCargo` reconstructed it with the default `Direction == 0`.
Level 5's `$53` Spike-sensitive policy could then begin a below-rim pivot
before assigning a direction. The strict geometry validation correctly threw.

The proven C# defect was missing direction initialization for reconstructed
Level 5 cargo. `$53` exposed the invariant gap; it was not proven incorrect,
disabled or weakened. The accepted fix assigns reconstructed cargo a valid
reference-shortest direction toward the player and makes `BeginPivot` enforce
the `{-1, +1}` direction invariant before building a transition. The strict
geometry guard, existing Level 7 programmed-direction restoration, and Level 5
Spike gate, threshold, climbing behavior and timing remain unchanged. This is
a C# lifecycle finding, not new arcade evidence.

Neal extensively tested Level 5, repeatedly exercised the former crash
sequence without recurrence, and verified death/re-entry, ordinary gameplay
and Level 5-to-6 progression. No obvious Flipper, Spike, Tanker or cargo
regression was observed. He also manually tested all other currently
implemented production levels without an unexpected exit or obvious neighboring
regression. Several recordings and separate playbacks reproduced gameplay
correctly. A supplied Level 5 playback completed after 7,260 simulation ticks,
reported live controls resumed, and later exited with
`Exit reason: WindowShouldClose`; no exception occurred and Raylib cleanup
completed normally. The normal-exit diagnostic remains low-noise and does not
alter exit selection. Gameplay exceptions remain visible through the ordinary
uncaught .NET path. Neal accepted the fix; manual testing does not claim to
isolate every automated cargo identity or direction edge case. Automated
results are recorded in
`AI-Logs/Reports/2026-11-06-level5-post-death-invalid-direction-acceptance-closeout-report.md`.

## Production Level 7 clover (manual acceptance passed)

Natural Level 6 progression now commits to Level 7 only after the successful
Spike exit reaches the existing progression boundary. The fresh Level 7
configuration is progression/display/board/palette 6/7/6/0, with the exact
source-ordered closed 16-vertex clover, center Y 310, offset -10, depth 400,
ready position 50 and player lane 7 at 0.5. It has 20 ROM-backed original
obligations represented by four initial Eggs and 16 reserve, with Flippers,
Tankers carrying Flippers, and Spikers eligible; Pulsars and Fuseballs and
their cargo are excluded. The 25-original Incitti calculation is intentionally
not used. Sixteen height-60 Spikes start one per lane.

Level 7 explicitly uses successful-shot holdoff 62 and active shot capacity
3. Its Avoid Spikes threshold is 30, producing 31 avoidance updates before
the unchanged 21-update pretravel and exit; Levels 4/5 remain at 151 and Level
6 remains at 71. Existing Spike damage, scoring, collision, retry and exit
mechanics are reused.

**ARCADE VERIFIED:** Neal observed no ordinary individual Flippers entering
Level 7 from the bottom; Tankers enter and release Flippers. The visible
below-rim lane-change sequence is `2-3-2-2-2`, superseding the prior
two/three-route interpretation. The ROM's `$24` program independently traces
as 2/reverse/3/reverse/repeat; the direct arcade observation governs the
visible Level 7 implementation. C# uses per-Flipper counters for the
observed five-block sequence and reverses at each block boundary. The repeat
boundary, fixed initial physical direction `+1`, 9-degree turn and
2-height-per-update cadence are **PROJECT APPROXIMATIONS**, not arcade-verified
timing or handedness. There is no generic 20-tick below-rim pause. Flip-start
updates do not advance along the tube; active turning updates advance both
angle and height, retaining the complete directed sweep at reflex hinges.
Existing rim pursuit and its persistent direction remain separate and
unchanged. These project approximations remain despite completed perceptual
gameplay acceptance; they are not claims of arcade timing or handedness.

**ARCADE VERIFIED:** The no-individual-bottom-Flipper observation does not
remove Tanker cargo Flippers or already active Flippers. **ROM-BACKED:** the
Level 7 normal picker has Flipper minimum/maximum 0/5 (the zero minimum makes
ordinary Flipper selection unreachable), Tanker 1/2, Spiker 2/4, and seven
physical enemy places (indices 0-6; 6 is the highest slot index). A selected
Tanker consumes one generic pending unit;
its two Flipper children are allocated separately. Death reconstructs the
unresolved active and pending quantity as generic supply without restoring
species, cargo association, or movement programs. With one generic unit, the
selector first creates a Spiker. At the no-pending Spiker condition, that same
unit may become a Flipper-carrying Tanker at the bottom; this is not a
two-Flipper merge or another supply decrement.

The Level 7 implementation opts into a dedicated picker and reconstruction
rule; Levels 1-6 keep the existing selector and ledger behavior. The ledger
clears unresolved Level 7 original species, discards unmaterialized latent
carrier cargo, and transfers released cargo units into generic re-entry
records while preserving resolved outcomes and unit counts. The final-pending
Spiker conversion reuses the same original identity and adds only latent
Tanker cargo. Mapping the ROM `$f2`/`$f0` along-coordinate branch to the C#
Spiker return-to-height-zero boundary is a **PROJECT APPROXIMATION**; it is
not literal ROM timing. The existing Level 7 `Height <= 370` deep-cargo
threshold remains a project approximation.

Tankers themselves remain straight-lane climbers. Neal directly observed that
deep player-shot Level 7 Tanker cargo siblings move apart in opposite
directions for two lane changes, reverse, then travel at least three more
before another apparent reversal or rim arrival. Only deep player-shot Level
7 releases use fresh independent two/three route state with opposite initial
directions. Near-rim/natural releases retain the accepted cargo path.
`Height <= 370` is a named **PROJECT APPROXIMATION** at the release seam, not
an exact conversion of the ROM along-coordinate threshold. Reconstructed
cargo gets fresh route state, not the destroyed instance's runtime phase.

The Level 6 -> 7 safe boundary carries score/lives, installs a fresh ledger,
enemies and Spikes, restores two Super Zapper charges, clears stale state, and
uses the existing mixed-color approach with rim control but no firing or
Zapper input. Level 7 is terminal by **PROJECT DECISION**: natural restart
starts a fresh Level 1 campaign; the isolated `--level7-test` diagnostic uses
the exact production configuration, movement, cargo policy and firing, and
replays Level 7. It composes with `--lives`. At this Level 7 implementation
checkpoint, Level 8 was not yet implemented; its later accepted production
implementation is documented below.

Automated tests cover Level 7 configuration/geometry, movement boundaries,
independent routes and cargo reconstruction, firing, exit timing, safe/failed
progression, terminal/direct-mode policy and campaign arrival. This correction
passed 37 focused Level 7/firing tests, 190 focused Level 1-7/shared-seam
regression tests, and all 743 solution tests. `dotnet build
TempestCSharp.slnx` succeeded with zero warnings/errors and `git diff --check`
passed. Tests verify C# behavior, not arcade fidelity. Levels 1-6 were not
intentionally retuned; their acceptance remains unchanged. **LEVEL 7 MANUAL
ACCEPTANCE: PASS.** Neal manually verified no individual Flippers entering
from the bottom, normal Tanker entry and Flipper release, and the visible
`2-3-2-2-2` below-rim lane changes. As a highly experienced original Tempest
arcade player, he judged the corrected Level 7 gameplay extremely difficult
to distinguish from arcade gameplay. This is a perceptual acceptance
judgment, not cycle-exact or mathematically identical emulation.

The exact one-enemy death/re-entry visual case was **NOT MANUALLY REPRODUCED**.
It is difficult to force during normal play, is not an observable gameplay
problem, and is non-blocking for acceptance; Neal may continue trying to
observe it later. The underlying one-unit reconstruction and final-pending
behavior retain separate ROM-backed and automated-test evidence. Do not
describe this visual case as manually verified or leave overall acceptance
pending because of it. See the evidence distinctions and source findings in
`TEMPEST-BEHAVIOR-SPEC.md`. No audio or reference implementation was changed.

## Level 7 speed and candidate closeout (2026-11-11)

**ARCADE OBSERVED / MANUALLY ACCEPTED:** Neal compared the completed Level 7
candidate with the original arcade game and MAME. Tankers and Spikers move at
the same accepted visible rate; Tanker and Spiker shots share the same visible
rate and travel visibly faster than their firing enemies. Spikers continue
firing during later ascent cycles. Neal judges the overall Level 7 speeds
extremely close to arcade play, appearing effectively identical. This is a
perceptual acceptance, not a numeric arcade measurement. Level 7 speed fidelity
is closed; no further speed tuning is wanted.

**PROJECT DECISION:** Normal Level 7 Spikers use
`Tanker.DevelopmentClimbSpeed` as their shared movement authority. The current
C# value is 1.75 depth units per simulation step and is Incitti-derived; it is
not ROM-measured. The bounded `--level7-spiker-speed` calibration override
remains **DEVELOPMENT ONLY**. The redundant
`--level7-spiker-match-tanker-speed` command-line option was removed. Its
optional version-2 recording metadata remains loadable for compatibility, so
existing version-1 and version-2 recordings remain supported. Tanker and
Spiker projectiles continue using the shared `EnemyBullet` movement path;
their implementation value is C# behavior, not a ROM-derived numeric claim.

**MAME OBSERVED:** Neal reproduced the rare end-of-Level-7 Tanker surge in
MAME after the Blaster died with approximately seven or fewer enemies
remaining at a narrow point in their lifecycle. He no longer considers this a
C# discrepancy or gameplay issue. It is rare in ordinary play. No Tanker cap
or change to admission, reconstruction, concurrency, enemy supply, or Tanker
creation is warranted by this behavior. The earlier Spiker-to-Tanker
explanation remains a discarded, unproven hypothesis.

**C# MEASURED:** The existing headless playback CLI completed all 2,808 input
frames of `Temp\GameplayRecordings\lvl7-SpikerTankerMatch.json` and advanced
from Level 7 Playing into Level 8 Approach. This establishes bounded playback
and startup restoration, not per-tick population or lifecycle telemetry.
Fine-grained telemetry was blocked when Windows Application Control blocked
`tests\Tempest.Game.Tests\bin\Debug\net9.0\Tempest.Game.Tests.dll` with
`0x800711C7`. Security was not weakened, the blocked artifact was not
repeatedly retried, and no telemetry success was claimed. Telemetry remains
an optional future diagnostic direction, not a Level 7 acceptance
requirement.

The accumulated accepted Level 7 concurrency, admission, reconstruction,
cargo allocation, movement, repeated-cycle firing, recording compatibility,
and diagnostic work is closed with this milestone. The surge does not justify
a gameplay correction. No Level 8 work was begun as part of this closeout.

## 2.5-calibrated rim pursuit acceptance (2026-11-05)

**MANUAL ACCEPTANCE: PASS for implemented Levels 1-7.** Neal manually tested
the normal calibrated rim pursuit across all seven implemented levels and
reported that they feel right. The faster rim movement materially addresses
the initial problem: it is no longer extremely easy to camp in one rim lane
and single-tap or hold Fire to destroy nearly every Flipper after rim arrival.
Chasing rim Flippers create meaningful pressure; spinner movement, awareness
and shot timing matter again. Temporary stationary defense and careful shots
remain useful, and no regression was observed across Levels 1-7.

The accepted normal C# rim-turn rate is the former per-level configured rate
multiplied by **2.5**. This is a **PROJECT DECISION / MANUAL CALIBRATION**:
Neal's direct arcade comparison establishes the chosen value, not a literal
Atari ROM multiplier. The ROM-backed evidence is limited to separate
top-of-tube Flipper processing and level-derived top acceleration.

`--rim-speed <multiplier>` remains a development diagnostic around the
accepted normal rate. Omitting the option and `--rim-speed 1` are identical;
`--rim-speed 0.4` approximately reproduces the former C# rim rate. Other
positive finite values remain diagnostic multipliers. No special faster
adjacent-lane "pounce" branch was found in the bounded trace of the master ROM
source's rim-pursuit flow. This is not proof about untraced code elsewhere;
geometry, directed angle, contact timing or perception may explain the
impression.

Neal rejected the earlier player-shot/Flipper contact-ordering experiment:
it produced no useful perceptual improvement and made shot timing/feel seem
subtly wrong. That experiment is not accepted behavior; preserve the baseline
shot/contact order. Open-tube pursuit remains a future-level qualification,
not covered by Levels 1-7 acceptance. Rim pause, below-rim movement (including
Level 7's accepted `2-3-2-2-2` route), firing, shots and Super Zapper strategy
remain unchanged. Historical analysis is preserved in
`AI-Logs/Reports/2026-11-04-level1-stationary-rim-combat-comparison-report.md`;
do not treat that analysis harness as production regression authority.

## Future production-level preimplementation workflow

Before implementing each future production level, perform a bounded
preimplementation ROM/arcade analysis of that level's geometry/topology,
palette, enemy supply and eligibility, starting Spikes, Flipper movement
program and Spike interaction, ordinary versus Tanker-cargo movement, Tanker
and Spiker behavior, Pulsar/Fuseball behavior where applicable, firing and rim
behavior, Super Zapper state, exit/Avoid-Spikes behavior, progression, and
other explicit level-specific enemy mechanics. Use the checked-in arcade ROM as
the ROM authority and distinguish ROM evidence, direct arcade observations,
Incitti reference behavior, current C# behavior, and project translations.

Proceed one level at a time:

`analyze one level -> implement one level -> automated validation ->
direct-launch/manual arcade testing -> correct discrepancies -> manual
acceptance -> document -> commit/push -> next level`

This is a recommended development workflow, not gameplay behavior or a
production code policy. It is intended to avoid filling gaps with generic
assumptions and revisiting multiple levels after implementation.

For each level, explicitly investigate its ROM-defined Flipper movement
program instead of inferring movement from another level or accepting a
generic “moves normally” check. Investigate Tanker-cargo movement separately
when the ROM selects behavior by release cause or depth. Manual acceptance
should identify the distinguishing cadence or pattern to observe.

## Direct production-level startup and controller exit (2026-11-06)

The **DEVELOPMENT ONLY** `--level N` option starts fresh at an implemented
production level. At this note's 2026-11-06 checkpoint, Levels 1–7 were
implemented; accepted Level 8 and Level 9 milestones later extended that
range. It selects the same production configuration and initialization path
as campaign progression, with fresh score, lives from `--lives` (or the normal
default), Super Zapper, wave and transition state. The option chooses only
the starting level: ordinary
production progression continues after a successful exit. It exists to make
the agreed one-level-at-a-time manual arcade testing workflow practical;
legacy `--levelN-test` selectors remain separate terminal diagnostics.

The controller button that emits V makes it an unsafe quit alias, so V has no
production action. Enter was accepted as an immediate-exit convenience on
2026-11-06, but Neal's 2026-12-27 accepted correction removed that alias.
Escape and window-close behavior remain unchanged, and leaderboard initials
confirmation retains Enter. The development input diagnostic continues to
report both physical key events. The accepted range at the 2026-11-06
checkpoint was production Levels 1–7; direct startup uses fresh-game state and
continues ordinary progression.

**Observed / unresolved / non-blocking / deferred (2026-11-06):** During
manual testing, the game unexpectedly exited on multiple occasions and the
console ended with `INFO: Window closed successfully`. This message does not
establish what initiated shutdown. Neal wondered whether a controller
interaction might be involved and noted that other controller buttons emit
ordinary keyboard Alt, Control, and Shift events; no such cause or combination
is established. This was not investigated, no logging or mapping changes were
made, and no input diagnostics were launched for it. If the exits continue or
become disruptive, investigate later as a separate bounded input/exit task.
No level or trigger was isolated in this earlier entry; whether it is related
to the separate Level 5 post-death report below is unknown.

## ROM-derived and manually accepted Blaster-hit type-0 vector effect (2026-11-08)

The local ROM listing corrects the earlier destruction-effect investigation:
`draw_explosions` `$b79a` uses type-0 table offset `$00`, not the nine-entry
hit-by-shot offset. The age calculation `(frame >> 1) & $fe` selects graphic
table entries 0, 0, 1, 2 at ages 0, 3, 6, 9. These entries are the ROM's
size-1, size-2, and size-3 explosion vectors (`$14c2`, `$14f8`, `$1522`),
each declaring color index 0. The `$1b18`…`$1b04` sequence and `$1b1a`
color-index changes are not the common type-0 shot-destruction program.

C# now captures a fixed lane/depth effect for confirmed normal Blaster hits on
ordinary Flippers, Tankers, materialized cargo Flippers, Spiker bodies,
Pulsars, and enemy projectiles. Spikes, Fuseball/Fuzzball, Super Zapper, and
player death remain excluded. The eight-slot pool uses the ROM's descending
free-slot scan and greatest-age replacement, including lowest-index ties.
Effects stay outside collision, score/audio, enemy/projectile accounting,
ledger identity, and level completion.

The renderer reproduces the reachable size-1/2/3 vector entries. C# advances
existing effects before shot collision so a new age-zero effect is visible;
ages 0 and 3 select the same size-1 picture, while 6 and 9 select sizes 2 and
3. This adds an initial visible simulation boundary compared with the ROM's
post-hit update order but does not change C# level-completion timing. Effects
naturally freeze when no simulation steps run and are reproduced through
deterministic playback.

**PROJECT TRANSLATION:** The C# renderer maps ROM color index 0 to the existing
`Color.White` and applies the project's perspective/vector conventions. These
are implementation translations, not literal ROM RGB or projection data.

**NEAL MANUAL ARCADE-FIDELITY ACCEPTANCE (2026-11-08):** Neal play-tested the
common type-0 effect against the arcade presentation and accepted it as
visually identical. He confirmed the explosion geometry/drawing and animation
timing, pausing recorded gameplay and stepping forward and backward to inspect
each phase. This is acceptance of the resulting C# drawing and timing to Neal's
satisfaction; it does not reclassify project translation choices as ROM facts.
Treat this common type-0 effect as closed and frozen unless a future regression
or new arcade/ROM evidence justifies revisiting it. Fuseball/Fuzzball special
destruction remains a separate deferred investigation and implementation.

## Level 5 ordinary Flipper selection correction (2026-11-08)

**ROM-LISTING-BACKED:** The local annotated ROM's `min_flippers` range at
`$94d1` sets the ordinary Flipper minimum to zero from Level 5 onward. The
ordinary selector at `$9a15-$9a86` only selects types with a nonzero minimum.
Level 5's nonzero Flipper maximum (`$94da`) remains relevant to active/cargo
accounting; Tanker cargo is created through a separate path. The Level 5 ROM
limits are Flipper 0/5, Tanker 1/1, and Spiker 2/3.

**EXISTING PROJECT BEHAVIOR PRESERVED:** Production Level 5 still has 20
original identities, four initial Eggs, 16 reserve identities, and the existing
50-tick release cadence. Its Tanker cargo identities remain owned by their
original Tanker; death reconstruction retains Tanker/cargo state and clears
only an unresolved ordinary Flipper species selection so that it must pass the
Level 5 policy again. Levels 4, 6, and 7 retain their existing selectors.

**PROJECT TRANSLATION:** The shared mixed C# selector now rejects an ordinary
Flipper candidate for Level 5 while leaving Tanker and Spiker candidates and
the separate Tanker-cargo creation route intact. No ROM active caps, release
timing, movement, scoring, effects, or progression behavior is changed. This
is a bounded selector correction, not a literal port of the ROM scheduling
algorithm. The Level 3-6 identity ledger and its reconstruction behavior are
project implementation mechanisms, not literal ROM behavior.

**NEAL MANUAL ACCEPTANCE (2026-11-08):** After several production Level 5
playthroughs, Neal accepted the correction. He observed no ordinary Flippers
entering directly from the bottom. Tanker-released cargo Flippers remain
valid. The original supply remains 20.

Level 6 admission was a separate evaluation at this checkpoint; its accepted
concurrency closeout is recorded below. The broader observation that C#
levels can take substantially longer to clear than the arcade remains
unresolved and is deferred for future investigation; this correction does not
claim to resolve it. Also deferred are Level 3-5 active/type-cap differences,
the Level 6 Super Zapper entry pause, separate Hard-supply mode in C#, exact
release/pending pacing, and literal ROM-to-C# Spike-height equivalence.

## Production Level 8 ROM-derived open tube — manually accepted (2026-11-08)

### Evidence and scope

The local Rev 2 CPU ROM binaries and the annotated local ROM listing establish
the Level 8 source data. The implementation is a blind C# translation from
those local sources; no MAME, screenshots, gameplay video, Incitti geometry,
online chart, or other Tempest implementation was used to determine the tube.
The ROM bytes are read-only reference inputs.

**REV-2-BINARY-CONFIRMED / RAW-ROM-DATA:** Displayed Level 8 is internal level
index 7, selects shape row 7, and has `lev_open[7]=$FF`. Shape row 7 preserves
16 ordered vertices and 15 consecutive playable lanes (0-14), with no lane
from vertex 15 back to vertex 0. Its raw X bytes are
`10 1E 2C 3A 48 56 64 70 90 9E AC BA C8 D6 E4 F0`; raw Y bytes are
`F0 D0 B0 90 70 50 30 10 10 30 50 70 90 B0 D0 F0`. The angle sectors are
`0D 0D 0D 0D 0D 0D 0D 00 03 03 03 03 03 03 03 00`.

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Shape presentation data
includes scale `$18`, Y3D `$B0`, Y2D `$0060`, Flipper scale `$0240`, and tube
color index `$05`; the Level 1-16 color block is `00 04 08 0C C3 07 0B 0B`.
These are ROM values, not C# pixels or RGB values.

### Geometry and topology

**PROJECT TRANSLATION / SCREENSHOT-SUPPORTED ORIENTATION:** The loader
subtracts `$80` from each raw coordinate, scales by `25/14`, and reflects
centered Y (`yScreen = -yCentered`) for the screen-down projection. Neal's
authorized `UserData/Screenshots/Level8-orientation.png` places both endpoints
at the top and the short connector at the bottom, opposite the unreflected
candidate. Y reflection is the minimum correction: it leaves X and the ROM
left/right endpoint identities unchanged. X reflection does not correct the
vertical inversion; a 180-degree rotation additionally swaps those endpoint
identities, and axis swaps/quarter-turns do not match the upright screenshot.
The reflection preserves every relative distance and angle, all 16 ROM
vertices and their order, and open topology. `CenterY=300`, `YOffset=0`, the
existing 400-unit depth, blue tube rendering, and initial Blaster lane 7 remain
project presentation/startup choices.

`Level.PlayableLaneCount`, `IsPlayableLane`, `TryGetAdjacentLane`, and
`IsOpenEndpoint` express topology-aware movement. Level 8 Blaster traversal
clamps at lanes 0 and 14; Eggs, Flippers, Pulsars, Fuseballs, and Tanker cargo
use valid neighbors and reverse where their open-end behavior requires it.
Tanker cargo keeps two distinct child identities and chooses valid endpoint
routes. The renderer draws 16 longitudinal rails, 15 near-rim edges, and 15
far-rim edges without a closing side. Closed Levels 1-7 retain their wrap
behavior.

### Wave, enemies, and lifecycle

**REV-2-BINARY-CONFIRMED:** Medium/default supply is 24, the ordinary active
creation gate is six, Tanker limits are 1/2, Spiker limits are 2/4, Flipper
limits are 0/5, and Pulsar/Fuzzball limits are 0/0. Ordinary bottom entry is
restricted to Tankers and Spikers; Tanker cargo can create two Flippers.
Latent cargo does not add original/generic supply.

**PROJECT TRANSLATION:** The Level 8 selector enforces the known minima,
maxima, and active gate with deterministic seeded selection after minima are
met. Active/released Flippers and two latent Flipper slots per active Tanker
count against the five-Flipper type maximum before another Tanker can be
selected. The exact ROM post-minimum Spike-height/random-start selection has
not been translated. Tankers preserve carrier and cargo accounting, and a
final pending Spiker converts in place without adding original supply.

The ROM cargo split is unsigned: ROM-equivalent along `<$20` uses straight
Flipper entry `$07`; `>=$20`, including equality, uses the Level 8 `$19`
program. The C# conversion maps ROM `$F0` to height 0 and `$10` to height 400,
then compares the corresponding ROM-equivalent coordinate. Natural Tanker
release is below `$20` and uses `$07`; deep player-shot destruction uses
`$19`. That program repeats one along interval followed by a directed flip,
without Level 7's 2/3 reversal program or a Spike test. Movement speeds,
firing cadence, direction-bit mapping, and the C# selector remain project
translations where no validated timing conversion exists.

**PROJECT TRANSLATION / MANUALLY ACCEPTED PRESENTATION:** Starting ROM Spike
`$C8` maps through `(0xF0 - rawAlong) * 400 / (0xF0 - 0x10)` to approximately
71.428571 C# height. Fifteen starting Spikes are created on lanes 0-14. Neal
accepted the resulting Level 8 Spike presentation and gameplay. Existing Spike
growth and erosion remain C# behavior; ROM erosion is position-driven and is
not claimed to be identical.

**ROM-LISTING-BACKED / PROJECT CORRECTION:** During active ExitZoom, the
shared exit simulation now permits normal player firing, advances shots,
applies existing shot-versus-Spike erosion, and checks Blaster contact with a
remaining Spike in the current lane. It preserves normal shot capacity,
cooldown and sound, and does not run enemy-wave simulation. Active exit
hazards are separate from the Avoid Spikes interstitial policy: Level 8 keeps
Standard exit and does not receive that earlier presentation. Exit collision
uses the existing C# depth/height mapping and reverse-zoom death/re-entry path.
If the wave is already resolved after a life loss, Standard exit retries
without entering the Avoid Spikes state.

**PROJECT CONTROL MAPPING / MANUALLY ACCEPTED:** Physical spinner
rotation is the invariant: positive mouse delta is clockwise and negative is
counter-clockwise. In the accepted Levels 1-7 point order, increasing lane
indices trace clockwise. The screenshot-authorized Y reflection makes Level 8
increasing indices trace counter-clockwise without changing its canonical
ROM-derived lane identities. The Blaster movement path derives clockwise
lane-index direction from the tube outline and transforms spinner delta only;
the open-endpoint topology still clamps with no wrap. Consequently Level 8
clockwise spinner motion travels toward lower indices and visually left, while
counter-clockwise travels toward higher indices and visually right. Keyboard
and controller directions remain screen-relative; enemy, Spike, shot, and
cargo lane identities and movement semantics are unchanged. Tests verify the
angular direction from geometry for Levels 1-8 and exercise both Level 8
endpoints and reversals.

The two reported `SimulationTests` failures exercise the Level 1 Spiker
development scenario, where the runtime `SpikeExitEnabled` mode is active
although its configuration uses Standard exit. After a cleared-wave Spike
collision, that mode retains its `AvoidSpikes` retry. Retry selection therefore
uses the active Spike-exit mode rather than only the configured presentation
policy. Level 8 has Standard exit with no Spike-exit mode; its cleared-wave
death returns to Playing, then the next completion check starts Standard
ExitDelay instead of an Avoid Spikes interstitial.

Death uses generic unresolved reconstruction: unresolved species and movement
selection clear, latent cargo disappears with a lost Tanker, released
unresolved cargo returns as generic units, resolved outcomes stay resolved,
and identities are not duplicated. Natural Level 7 -> 8 progression carries
score/lives, restores Super Zapper charges, and uses the existing approach.
Direct `--level 8` uses the production configuration. Level 8 is the terminal
production level; completion does not load Level 9 and restart follows the
existing fresh-Level-1 policy.

The existing recording v2, visible/headless playback, pause/stepping,
reverse reconstruction, screenshot capture, and interactive `--speed`
diagnostic retain the generic starting-level representation; `--speed` is
not serialized. Neal manually confirmed that an existing Levels 1-7 recording
plays correctly and that playback pause/resume, forward/reverse stepping, and
the `--speed` diagnostic have no observed regression. Automated progression
tests cover the natural Level 7 -> 8 handoff; manual validation of that exact
transition is not claimed here.

**MANUALLY ARCADE-FIDELITY ACCEPTED:** Neal's final manual play test accepts
the ROM-derived Level 8 tube shape, corrected display orientation, open
topology, both endpoint presentations, clockwise/counter-clockwise spinner
mapping, endpoint clamping and reversal, and no wrap across the open gap.
Level 8 gameplay also passes, including the accepted supply/species/cargo
behavior, the shallow `$07` versus deep `$19` Tanker-cargo route, the repeating
one-along-interval/one-flip `$19` result, and starting-Spike presentation.
Active-exit firing, exit shot movement and Spike interaction, active exit Spike
hazards, and corrected retry behavior also pass. No remaining blocking Level 8
gameplay problem was found; no further Level 8 tuning is currently required.
This is acceptance of the resulting project presentation and gameplay, not a
reclassification of project translations as literal Atari constants or
hidden hardware behavior. At this 2026-11-08 checkpoint, Level 8 was terminal;
the accepted Level 9 closeout below supersedes only that production boundary.

## Production Level 1 four-Flipper maximum (2026-11-09)

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Level 1 has ten original
Flipper obligations and a maximum of four concurrently active Flippers. The
separate ROM six-total-active ordinary-enemy gate is not implemented.

**ACCEPTED PRODUCTION RULE:** The maximum applies to every normal
production Level 1 lifecycle, including no-option campaign startup, `--level 1`,
campaign/Game Over restart, and death/re-entry. The count is the authoritative
active Flipper collection: it starts at normal Egg hatch and ends only when the
existing lifecycle removes the Flipper, including destruction, completed
Super Zapper resolution, rim clear, or death reconstruction. Delayed Zapper
targets remain active until normal removal.

**PROJECT TRANSLATION:** At four active Flippers, a ready Egg stays in its
existing `ReadyToHatch` state and remains unresolved. It is not discarded,
returned to reserve, counted as destroyed or rim-cleared, retargeted, or
rerolled. The cap checks collection occupancy before calling the hatch factory,
so a blocked Egg does not consume hatch randomness. When a slot opens it
hatches through the existing path. This ready-Egg wait is not represented as
the ROM's literal pending-entry data structure or timing mechanism.

**UNCHANGED LEVEL 1 POLICY:** Supply remains 10, with four starting Eggs and
six reserve originals. The accepted 50-tick reserve release and approach
policy, approach limits, movement, deterministic lane/direction choices,
accepted 2.5 rim-speed calibration, rim pause and targeting, player/enemy
firing, shot capacities and timing, bullet simulation/rendering/collision,
scoring, lives, Super Zapper, and recording format are unchanged. There is no
new six-total-active gate. Recordings restore their existing startup identity;
replay under this candidate uses production Level 1 behavior, so historical
trajectory compatibility is not claimed.

At lifecycle boundaries, conservation remains:
`reserve + Eggs + active Flippers + destroyed + rim-cleared = 10`.

**MANUALLY ARCADE-FIDELITY ACCEPTED:** Neal's final production play confirmed
that no more than four Flippers are simultaneously active, fewer Flippers
visibly occupy the tube, ready Eggs wait and later hatch, and all ten
obligations appear and resolve. The wave remains substantial without feeling
artificially sparse. Enemy bullets are visible and behave normally; rim
pursuit remains threatening, stationary defense is not trivially safe, and
spinner control, player firing, Super Zapper, and death/re-entry remain
normal. Level 1 completion and natural Level 1-to-2 progression worked with
Level 2 unchanged at that acceptance point; the later Level 2 promotion is
recorded separately above. Neal manually played and recorded the production
campaign through Levels 1-8 with no blocking regression observed.

**AUTOMATED TEST EVIDENCE:** Production default/direct startup, active-count
maximum, waiting-Egg persistence and hatch, accounting, determinism,
death/re-entry, Super Zapper, completion/progression, enemy-bullet visibility,
recording/playback, and Levels 2-8 regression coverage are automated
invariants, not arcade observations.

The acceptance supports production Level 1's arcade-like feel; it does not
establish that every hidden timing value or the C# Egg waiting mechanism
literally matches the Atari ROM. The later Level 2 policy is documented
separately above; the ROM's global `max_enm` mechanism remains **DEFERRED**.
Level 9 and unrelated tuning are outside this accepted milestone.

## Production Level 3 mixed-admission concurrency (2026-11-09)

**ROM-BACKED (local Rev. 2 listing and binary):** The Level 3 ordinary
admission mechanism selects between Flippers and Tankers using species
availability, unmet minimums, and seven physical enemy places (slots 0 through
6). Ordinary admission permits at most one active Tanker. The Flipper table
maximum is four, but it is not a hard four-Flipper population ceiling:
availability subtracts two latent cargo Flippers per Tanker using wrapping
byte arithmetic, then clamps availability to physical free places. Tanker
selection requires nonzero Flipper availability, not two free Flipper units.
Rim and transitioning enemies continue to occupy slots; latent cargo affects
species availability but is not itself a physical occupant. Released Tanker
cargo bypasses ordinary species selection.

Level 3 is therefore not a Level 1/2-style four-Flipper cap. A Tanker can be
selected while three Flippers are active; subsequent wrapping availability
can admit more Flippers, subject to physical places. The ROM has 15 generic
pending entries, not a fixed Flipper/Tanker mixture. Pulsars, Spikers, and
Fuseballs are not ordinary Level 3 entry types. The local Rev. 2 evidence
establishes this admission mechanism; it does not establish a measured
population distribution or visible frequency of wrapping cases.

**ACCEPTED PROJECT IMPLEMENTATION:** Canonical production Level 3 now applies
a dedicated mixed-admission policy before a ready Egg is constructed or its
ledger identity/type is committed. It uses the one-Tanker ordinary-entry
maximum, ROM-informed Flipper availability and minimum preference, and a
seven-place ordinary-admission count. Occupancy includes active Flippers
(ordinary and released cargo), Tankers, pending shot-cargo activation, and
other active enemies; rim, transition, and pending-Zap enemies remain counted
while present in their active collections. A denied Egg waits ready with its
stable identity and selected type intact. This is a C# translation of the
admission boundary, not the ROM's literal pending-entry data structure or
timing. It does not change Levels 1 or 2 or broaden admission policy to other
ledger waves.

The policy preserves stable C# ledger identities and the accepted complete
two-Flipper Tanker-cargo release. Released cargo bypasses ordinary species
selection and waits for a physical place on reentry; an already committed
original waits without changing type. **PROJECT DECISION / PROJECT
TRANSLATION:** At saturation, retaining the complete cargo pair can produce
more than seven live C# enemy objects, unlike literal ROM slot allocation,
which can fail to allocate the second child. Ordinary admission remains
closed until a physical place opens. The C# behavior is not a strict
seven-live-object reproduction at every cargo-release edge case, and manual
acceptance does not resolve or measure the internal saturation case.

**NEAL MANUAL ACCEPTANCE (2026-11-09): PASS.** Neal tested the accepted
production Level 3 mixed-admission candidate and judged: “As far as I can
determine, it is perfect. Exact game play as the arcade game.” All eight
checks passed:

1. Level 3 felt less overcrowded and matched arcade gameplay.
2. More than one Tanker was not observed simultaneously through normal entry.
3. Tanker destruction still released both Flippers normally.
4. Enemy-entry cadence looked natural, without obvious freezing or unnatural
   gaps.
5. Flipper population varied naturally rather than appearing rigidly capped
   at four.
6. Death and reentry behaved normally.
7. Super Zapper behavior remained normal.
8. Rim combat and eventual level completion remained normal.

This is manual acceptance of visible Level 3 gameplay, not proof of hidden
ROM-internal equivalence, strict occupancy at the complete-pair saturation
edge, exact timing, or the frequency of any internal arithmetic state. The
Level 3 ROM concurrency investigation and manually accepted mixed-admission
milestone are closed; Level 4 concurrency remains separate and is not part of
this acceptance.

## Accepted production Level 4 concurrency/admission (2026-11-09)

**ROM-BACKED (local Rev. 2 listing):** The investigated default displayed
Level 4 has 17 generic original pending entries (Hard has 19). Ordinary
selection is Flipper 1/4 and Spiker 1/2; ordinary Tanker, Pulsar, and Fuseball
availability is zero. Seven physical enemy places are shared. The unmet
Spiker minimum precedes the unmet Flipper minimum, so ordinary admission can
stop at four Flippers plus two Spikers with one physical place unused. This is
not a global four-Flipper cap. Rim and other still-live enemies continue to
occupy physical places. A retreating Spiker converts to a Tanker only after
generic pending supply is exhausted; its released cargo bypasses ordinary
species selection. Level 4 therefore has no ordinary Tanker admission, not
zero live Tankers.

**ACCEPTED PROJECT TRANSLATIONS / APPROXIMATIONS:** C# preserves stable
original and cargo identities with exact ledger accounting; this is not a
literal reproduction of the ROM's generic reconstruction mechanism. While
generic original supply remains, an intermediate Spiker retreat returns the
same identity through reserve/Egg rather than following the ROM's live
shortest-Spike hop. The project's reserve/Egg count maps to ROM generic
pending supply. When that count reaches zero, the same original identity
converts to a Tanker at the existing C# retreat boundary; its height/timing is
an approximation, not a ROM coordinate claim. This terminal conversion
prevents endless final-Spiker recycling. A retained converted Tanker can
reenter under physical-headroom rules, preserving its type and cargo, rather
than ordinary Tanker selection. Complete Tanker cargo pairs remain intact;
their release can temporarily exceed seven live C# objects, and ordinary
admission waits until capacity reopens. These translations are not strict
seven-live-object ROM fidelity.

**MANUALLY ARCADE-FIDELITY ACCEPTED (visible gameplay):** Neal judged,
“As far as I can determine, Level 4 is identical to the arcade game.” This is
strong acceptance of the visible Level 4 gameplay he tested, not evidence of
unobserved internal ROM mechanisms. Manual acceptance does not turn the
documented C# translations into ROM-backed behavior.

**AUTOMATED VALIDATION:** Focused Level 4 Release tests passed (39/39), the
complete affected test project and full solution Release tests passed
(1,154/1,154), and the full solution Release build passed with 0 warnings and
0 errors. The earlier Debug VSTest execution remains **BLOCKED** before test
execution by Windows Application Control `0x800711C7`; it is not a test pass
or a gameplay defect. Release was the separate successful route and did not
weaken or bypass Windows security.

## Production Level 5 concurrency and generic death reconstruction (2026-11-10)

**ROM-BACKED (local Rev. 2 listing):** Easy/Medium Level 5 has 20 generic
pending originals (Hard has 23). Ordinary species availability is Flipper
0/5, Tanker 1/1, Spiker 2/3, Pulsar 0/0, and Fuseball 0/0 (minimum/maximum).
Seven shared physical enemy places are used. The selector checks unmet
minima in descending species order, so Spiker minimum 2 precedes Tanker
minimum 1. Flipper availability may be positive, but its zero minimum keeps
it out of ordinary selection. Latent two-Flipper Tanker cargo reduces
Flipper availability without occupying places; released cargo bypasses
ordinary selection. Ordinary species availability can be exhausted with
physical places still open. At zero generic pending supply, the existing
live Spiker changes in place to a Flipper-carrying Tanker rather than
admitting an ordinary Tanker. Species maxima limit ordinary admission; they
are not absolute late-wave live-population caps.

**ACCEPTED LEVEL 5 PROJECT TRANSLATION:** The canonical production
configuration uses a Level-5-specific ordinary policy: Tanker/Spiker only,
the above minima/maxima, seven-place admission headroom, latent cargo
availability accounting, and terminal Spiker-to-Tanker conversion at the
existing C# retreat boundary. A blocked ready Egg waits without losing its
identity or consuming repeated selection randomness; admission recomputes
current state. Converted Tankers retain project identity and cargo accounting
and reenter under physical headroom, outside the ordinary Tanker maximum.
Released cargo bypasses species choice. Complete cargo-pair identity and
accounting remain preserved even where this C# behavior can temporarily
exceed seven live objects; ordinary admission then waits for headroom.

**PROJECT TRANSLATION / APPROXIMATION:** The shortest-Spike `$CC` selector
threshold uses the established ROM-along/world-height mapping (about 64.29
C# world-height units); C# height is not a literal ROM coordinate. The
stable identity ledger, ready-Egg wait, admission timing, retreat boundary,
and reconstructed IDs are project mechanisms, not literal Atari identity or
timing behavior.

**ROM-BACKED CONCEPT / ARCADE-OBSERVED CONSEQUENCE:** ROM death
reconstruction turns active enemies into generic pending supply. Neal
observed that unresolved quantity survives death while pre-death Flipper
species/presentation does not: Flippers do not independently return from the
bottom or reappear on the rim, and reconstructed Level 5 obligations later
use ordinary Tanker/Spiker selection. He observed four unresolved enemies
become four obligations and eight unresolved materialized cargo Flippers
become eight obligations, not four former-Tanker obligations.

**ACCEPTED C# DEATH-RECONSTRUCTION TRANSLATION:** Each unresolved
materialized cargo child is terminalized under its historical cargo identity
and contributes one fresh unselected generic original obligation. Two
children are not collapsed into their former Tanker. Resolved/terminal cargo
stays terminal; latent unreleased cargo does not add obligations. Historical
Flipper species, cargo-Egg presentation, lane, height, and rim placement are
not retained. Reconstructed obligations use normal Level 5 Tanker/Spiker
selection, and repeated deaths conserve the then-current unresolved
quantity. Stable IDs and this one-child mapping are not claims about literal
Atari identity behavior.

**REJECTED TRANSLATIONS:** Cargo-Egg reconstruction was rejected because it
made individual Flippers enter from the bottom after death. Captured-position
Flipper restoration was also rejected because it preserved Flipper
presentation and could return Flippers to the rim. The historical
investigation reports retain those experiments.

**MANUALLY ARCADE-ACCEPTED (visible gameplay):** Neal's final result was:
“The bug no longer is present in level 5. Level 5 plays as expected. No
regressions in levels 1-4.” His acceptance includes the observable
post-death behavior above. It does not establish hidden ROM scheduling or
`zap_running` timing equivalence.

**AUTOMATED VALIDATION:** The final candidate passed the focused generic
reconstruction group (7 tests), complete focused Level 5/ledger/cargo groups
(88), affected regressions (767), and full Release solution tests (1,171),
all with 0 failures and 0 skips; the Release solution build passed with 0
warnings and 0 errors. VSTest executed each test stage. Final closeout
validation is recorded in the paired AI report.

**DEFERRED:** ROM ordinary entry pauses during `zap_running`; the accepted C#
Super Zapper lifecycle is not redesigned around that gate. Manual acceptance
does not establish hidden zap timing. Exact Atari admission cadence,
coordinate/timing equivalence, hard-mode supply behavior in C#, and strict
seven-live-object fidelity during complete cargo-pair release remain outside
this accepted translation. Level 6 concurrency was not started.

## Production Level 6 concurrency and Tanker-cargo movement (2026-11-10)

**ROM-BACKED (local Rev. 2 listing):** Default Easy/Medium supply is 22
generic pending originals; Hard supply is 25, but C# has no separate Hard
supply mode. Ordinary minima/maximums are Flipper 0/5, Tanker 1/2, Spiker
2/4, Pulsar 0/0, and Fuseball 0/0. Seven shared physical enemy places bound
ordinary admission; active enemies remain physical occupants through climb,
retreat, transition, and rim states. The zero Flipper minimum excludes
ordinary Flipper entry despite positive availability; unmet Spiker minimum
precedes Tanker minimum.
Latent Tanker cargo uses no physical place but reduces Flipper availability.
Materialized cargo occupies places and bypasses ordinary species selection.
Ordinary availability can stop admission with a place unused; species maxima
limit ordinary selection, not all late-wave populations.

After both minima are met, when Tankers and Spikers are available, selection
uses the current pending entry's segment Spike, not a global shortest-Spike
scan. A zero/depleted segment is `$FF`; `$CC` or greater selects Spiker and
below `$CC` selects Tanker. A retreating Spiker converts in place to a
Flipper-carrying Tanker only when mapped generic pending supply is actually
zero, not merely while admission is blocked. This conversion bypasses the
ordinary Tanker maximum. The accepted C# conversion preserves project
identity/accounting semantics rather than reproducing literal ROM identities.

**ROM-BACKED DEATH RECONSTRUCTION:** Active physical enemies plus remaining
generic pending supply become generic post-death obligations; species
commitments are discarded. A live Tanker with latent cargo is one active
obligation, not three. Each unresolved materialized cargo child is one
obligation. **ACCEPTED C# TRANSLATION:** The canonical Level 6 ledger clears
pre-death species commitments, conserves unresolved quantity, leaves terminal
outcomes terminal, excludes latent cargo from the quantity, and counts
materialized cargo individually, including after repeated deaths. This stable
identity accounting is not literal ROM identity reproduction.

**PROJECT TRANSLATION:** C# maps the pending Egg lane to its matching Level 6
segment; live Spike height uses the existing ROM-along conversion, and a
missing depleted Spike maps to `$FF`. The conversion and C# world height are
not literal ROM coordinates. C# retains both Tanker cargo identities and
materializes the complete pair; pair release may temporarily exceed the ROM's
seven places, after which ordinary admission waits for headroom.

**ROM-BACKED TANKER-CARGO MOVEMENT:** Deep Level 6 cargo at ROM
`enemy_along >= $20` uses `$0b`: eight along-tube advances, a lane flip at
fixed depth, then an immediate new eight-advance interval. Direction persists
through flips, and the two children start opposite. Near-rim/natural cargo
below `$20` uses `$07` for straight climbing without repeated below-rim lane
flips; normal top/rim handling follows.

**ACCEPTED C# MOVEMENT TRANSLATION / APPROXIMATION:** The existing Tanker
ROM-along-position conversion and `$20` boundary select Level 6 `$0b` or `$07`
behavior without claiming coordinate identity. `$0b` performs its visible
climb/held-depth-flip cadence without an added below-rim pause; `$07` climbs
straight. Both use the existing accepted rim behavior.

**NEAL'S LEVEL 6 MANUAL ACCEPTANCE (ARCADE-OBSERVED, VISIBLE SCOPE):** Neal
accepted ordinary Level 6 admission and manual gameplay; the previously
repeatable first-ten-second pending-lane depleted-Spike crash is resolved.
He accepted the deep-release cadence frame by frame: straight movement,
one flip with no visible climb, then another straight interval, persistent
travel direction, and opposite directions for the pair. He separately
accepted the natural/near-rim cargo behavior. No Level 1-5 regression was
reported. These Level 6 observations are distinct from the earlier Level 5
arcade observations that motivated generic-obligation reconstruction; they
do not establish hidden ROM counters or literal coordinate/timing identity.

**AUTOMATED VALIDATION:** The focused Release Level 6/admission/cargo/firing
selection passed 43 tests. The affected regression selection covering cargo,
Flipper, Spiker/Spike, death/re-entry, Super Zapper, progression, rim,
recording/playback, and Levels 1-5/7-8 passed 777 tests. The required full
Release solution test passed 1,189 tests with no failures or skips; the
Release solution build passed with zero warnings and errors. VSTest completed
the blame-hang run without generating a sequence file.

**DEFERRED:** ROM ordinary enemy creation pauses during `zap_running`; C# has
no literal equivalent admission pause, and this remains deliberately
untouched. Manual acceptance does not establish hidden zap timing. No Level 7
concurrency work, other-level movement investigation, or broader movement
refactoring is included.

## Production Level 9 ROM-derived open tube and Spiker correction — manually accepted (2026-11-12)

**ROM / REV. 2 EVIDENCE:** Displayed Level 9 uses shape row 13 (`lev_remap=$0D`):
16 ordered vertices form an open stepped tube with 15 playable lanes and no
closing edge. The row-13 coordinates, angle data and presentation fields are
preserved in code and tests. The 27-unit wave supply, six-unit ordinary-entry
gate, Tanker/Spiker selection bounds and `$53` Flipper route are
ROM-listing-backed; the shape bytes and presentation fields remain
REV-2-BINARY-CONFIRMED. The deterministic post-minimum Tanker/Spiker picker is
a project translation, not a literal reproduction of ROM selection.

**PROJECT TRANSLATIONS:** Level 9 starts with 15 Spikes on lanes 0–14 at the
current translated height (about 85.7143 C# depth units). This is not a literal
ROM pixel/height. The Level 9 `$53` Flipper policy moves along its current lane
and checks the live Spike after movement; a live tip blocks a turn until the
Flipper reaches or passes it, while a missing/depleted Spike permits the turn.
Natural and shallow Tanker cargo use straight `$07`; deep shot-released cargo
at raw along `$20` and above uses `$53`. Ordinary bottom Flippers, Pulsars and
Fuseballs are excluded. Tanker latent cargo accounting, final-pending
Spiker-to-Tanker conversion, generic post-death reconstruction, repeated
Spiker firing, and the six-unit ordinary gate are part of the accepted
implementation.

**NEAL'S LEVEL 9 MANUAL ACCEPTANCE (overall mechanics):** Level 9 mechanics
pass manual testing. The corrected candidate also closes the blocking
projectile-lag defect: the Spiker projectile is visibly faster than its firing
Spiker. Record this as an ARCADE/MAME-OBSERVED fidelity requirement and a
MANUALLY ACCEPTED Level 9 relative-speed result. The exact natural Level 8→9
handoff has automated progression coverage; no separate manual transition
acceptance is claimed. Invisible ledger identities and synthetic edge cases
remain automated-test evidence, not Neal's manual observations.

**PROJECT CALIBRATION / UNRESOLVED ABSOLUTE SPEED:** Normal production Level 9
Spiker speed is 2.0 C# depth units per active step; shared enemy-projectile
movement remains 3.0. Neal accepted the visible relative relationship, not an
exact arcade value for 2.0. The bounded ROM listing yields equal raw Level 9
Spiker/projectile speed fields, which conflicts with the arcade/MAME-observed
projectile-faster requirement; this ROM/static contradiction remains
UNRESOLVED and is not concealed by the C# calibration. Neal reports the C#
recreation feels significantly more difficult/faster overall across
implemented levels, so absolute Level 9 speed equivalence cannot be isolated.
No Level-9-only speed retuning is part of this closeout.

**DEVELOPMENT ONLY:** The optional `--level9-spiker-speed` numeric override
and its recording/playback metadata are calibration tooling. Normal production
remains 2.0; recording format version 2 and older Level 9 recordings without
override metadata remain compatible.

**PROGRESSION AND BOUNDARY:** Natural Level 8→9 progression, direct `--level 9`,
recording/playback startup and the terminal Level 9 boundary are implemented.
The handoff is covered by automated progression tests, with no separate manual
acceptance claim. At this 2026-11-12 closeout, production Level 10 remained
unimplemented; the later development-only diagnostic candidate is recorded
separately below. The 2026-11-23 accepted integration supersedes this boundary:
the chain at that checkpoint was `9 -> 10 -> 11 -> 12`. Subsequent work
extended it through Level 15.
Accepted Levels 1–8 are frozen and unchanged by this milestone.

**DEFERRED POST-LEVEL-9 MILESTONES (not Level 9 blockers):**

1. Improve held reverse-playback stepping responsiveness while preserving
   exact single-frame reverse taps; investigate accelerated held reversal if
   key-repeat limits require it.
2. Refine whole-game screen, tube perspective/scale/placement and HUD layout;
   use Level 9 as an initial presentation reference, regression-check earlier
   accepted tubes, define the 16 distinct layouts once and recycle from Level
   17 onward, keep internal gameplay dimensions constant, and consider
   fullscreen/borderless presentation. Revisit the apparent enemy-shot size
   only as part of this broader scale comparison; the arcade/C# size
   difference is uncertain and is not an accepted discrepancy or reason to
   retune the accepted enemy-shot rendering.
3. Investigate the cross-level difficulty/timing discrepancy without
   presuming one global movement multiplier.
4. Investigate the Spiker/projectile relative-speed invariant separately for
   the Level 4 candidate and production Levels 5, 6 and 8. Do not retune those
   accepted levels in this Level 9 closeout.

## Enemy-shot ROM vector rendering (2026-11-12; manually accepted)

**ROM-BACKED:** Four distinct enemy-shot vector pictures are selected by a
global timer-based modulo-four model. Each has four disconnected lit segments
and four point-like marks, preserving verified logical geometry, draw order,
and deliberate asymmetries. Blank beam movements are not visible lines. ROM
color indices do not establish RGB values.

**PROJECT TRANSLATION:** A dedicated deterministic phase selects one shared
frame for all enemy bullets, advancing one frame per four `RunOneStep` calls.
The exact arcade real-time frequency and mapping to simulation steps remain
unresolved; this cadence is not ROM-proven. Logical Y-up coordinates map to
screen Y-down, the current normalization/scale is a project translation, and
zero-displacement marks use one-pixel rasterization. The current white
presentation remains accepted for this milestone; ROM color indices do not
establish that RGB translation. `EnemyBullet.Rotation` and all projectile
gameplay/state remain unchanged.

**NEAL MANUAL VISUAL/PLAYABILITY ACCEPTANCE:** Neal reports that the new shots
look pretty good, are not distracting, and do not make the game more difficult
to play. He manually accepted the current candidate as tested. Arcade shots
may possibly appear larger, but that comparison is unclear because the overall
arcade presentation is also larger. This is not an established arcade/C#
discrepancy, does not justify changing enemy-shot size, and is not a claim of
pixel-identical or proven exact-size fidelity. Any broader comparison belongs
to the deferred whole-game presentation refinement; no further enemy-shot
size or rendering change is currently requested.

**GAMEPLAY PRESERVED:** The milestone changes presentation only. Enemy-shot
creation, speed, trajectory, firing, collision, lifecycle, scoring, sound,
enemy/level behavior, difficulty/timing, gameplay geometry, player shots, and
recording/playback schema or input behavior were not changed.

**AUTOMATED VALIDATION — PASS (Neal-supplied final run):**
`dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --blame-hang-timeout 2m`
completed with 1341 passed, 0 failed, and 0 skipped. The Blame collector's
"All tests finished running, Sequence file will not be generated." warning
was not a test failure. An earlier Application Control block prevented test
discovery for a prior run; it did not prevent Neal's final run, which loaded
the test assembly and completed all tests. No root cause for the different
outcomes is established. See
`AI-Logs/Reports/2026-11-12-enemy-shot-rom-four-frame-closeout.md` for the
closeout and validation record.

## Diagnostic Level 10 Atari presentation — manually accepted (2026-11-17)

**HISTORICAL SCOPE:** The campaign exclusion below was the boundary of this
2026-11-17 closeout. The same Level 10 configuration was later integrated
between production Levels 9 and 11, and Neal manually accepted startup and
progression on 2026-11-23. Its Level-7-like gameplay remains a PROJECT
TRANSLATION, not a claim of authentic arcade Level 10 mechanics.

**ROM-BACKED / PROJECT TRANSLATION:** Diagnostic Level 10 uses the recovered
Rev. 2 shape-row-9 open geometry, its raw Level 10 presentation metadata, and
the established raw-shape normalization used for the open Level 8 and 9
definitions. The C# model translation, reciprocal presentation projection,
and Level-7-like gameplay remain explicit project engineering translations;
this milestone is not an implementation of authentic Level 10 arcade gameplay.

**NEAL MANUAL ACCEPTANCE — PASS:** Neal replayed the existing genuine-geometry
Level 10 recording with `--atari-presentation` and judged the candidate's
placement and gameplay perfect. No further bug regression was observed. The
characteristic depth-dependent enemy slowdown defect was absent during the
accepted replay. These statements apply to the accepted C# candidate at the
observed scope; they do not claim pixel-identical arcade fidelity or manually
validated authentic Level 10 gameplay.

**FROZEN PRESENTATION TRANSLATION:** The accepted final screen-space Level 10
placement is a +50 logical-pixel downward translation. It is applied after
projection, preserving the accepted horizontal center, existing
projection/perspective, raw geometry, open topology, and tube/entity
registration. The Level 10 presentation is frozen unless a future
independently demonstrated regression requires reopening it.

**HISTORICAL DEVELOPMENT-ONLY GAMEPLAY BOUNDARY (2026-11-17):** At this
closeout, diagnostic Level 10 was outside production campaign progression. It
used Level-7-like enemy supply, timing, movement, wave and firing behavior on
genuine Level 10 geometry; its 15-lane spawn sequence was the geometry-required
adaptation. The later production integration preserves those mechanics as a
PROJECT TRANSLATION; it does not establish arcade Level 10 gameplay.

**AUTOMATED VALIDATION:** Closeout reruns the focused DiagnosticLevel10Tests,
full regression suite, Release build, and `git diff --check`; the final
closeout report is the authoritative record for this run's results.

## Level 8 Atari presentation - manually accepted (2026-11-17)

**ROM-BACKED INPUT / PROJECT TRANSLATION:** Displayed Level 8 continues to use
the recovered Rev. 2 shape-7 geometry, tube-table index 7 metadata, and the
existing `LevelLoader.LoadLevel8OpenTube` production geometry. Its Atari
presentation uses the existing Level 8 model-frame mapping and shared
projector for tube points and gameplay entity anchors. The placement is an
engineering translation, not a ROM placement constant.

**NEAL MANUAL ACCEPTANCE - PASS:** Neal reports that all Level 8
`--atari-presentation` manual tests passed, no regressions were observed, and
the visuals look perfect. No further Level 8 presentation work is wanted.

**FROZEN ACCEPTED PRESENTATION TRANSLATION:** The accepted final logical Y
placement is **+212.28139**, applied after projection to Level 8's projected
points and entity anchors. It vertically centers the complete tube envelope
in the HUD-cleared gameplay composition without an X correction. This
Level-8-specific placement is frozen; do not retune geometry, metadata
selection, placement, projection, scale, perspective, or entity presentation
without a separately demonstrated regression or explicitly authorized
milestone.

**PRESERVED BEHAVIOR:** The Level 8 milestone changes presentation only.
Gameplay, simulation timing, RNG, recording/playback simulation, and entity
behavior remain unchanged. The accepted diagnostic Level 10 +50 logical-pixel
placement remains frozen; Level 7's separate presentation investigation is
unchanged.

## Level 9 Atari presentation - manually accepted (2026-11-17)

**ROM-BACKED INPUT / PROJECT TRANSLATION:** Displayed Level 9 uses the
recovered Rev. 2 geometry and existing Level 9 ROM presentation metadata.
Displayed Level 9 selects shape row 13 with 16 ordered vertices, open topology,
and 15 playable lanes. The existing model-frame mapping and shared tube/entity
projection path remain in use. The recovered geometry and presentation
metadata retain their existing ROM/Rev. 2 evidence classifications; the C#
model-frame mapping and final placement are project translations, not Atari
ROM constants or claims of hardware-equivalent rendering.

**NEAL MANUAL ACCEPTANCE - PASS:** Neal reports that Level 9 tube
presentation, open topology, horizontal placement, vertical placement beneath
the HUD, Blaster/rim registration, enemy registration, player/enemy shot
registration, along-tube motion, rim motion, and gameplay all passed manual
testing. No regressions were observed, and nothing more needs to be changed.

**FROZEN ACCEPTED PRESENTATION TRANSLATION:** The accepted final
Level-9-specific post-projection logical Y placement is **+180.96825**. No
horizontal correction is required. This placement uses the existing recovered
geometry and shared tube/entity projector. Level 9 presentation is frozen:
geometry, shape-row selection, point order, topology, lane count, projection,
perspective, scale, horizontal and vertical placement, entity registration,
motion presentation, gameplay timing, and gameplay mechanics are not to be
reopened or retuned without a separately demonstrated regression or an
explicitly authorized future milestone.

**PRESERVED BEHAVIOR:** This milestone changes presentation only. Gameplay,
simulation timing, RNG, recording/playback simulation, and entity behavior
remain unchanged.

## Blaster Atari-presentation rim orientation - manually accepted (2026-11-17)

**PROJECT DECISION — MANUAL ACCEPTANCE (PASS):** During ordinary
Atari-presentation `Playing`, the Blaster body travels around the outside of
the visible rim. Neal accepted the outward orientation, including ordinary rim
movement and direction changes; no further orientation adjustment is wanted.

**PROJECT TRANSLATION:** The render-only correction determines the interior
side from the projected near-to-far rails corresponding to the Blaster's rim
edge, then selects the opposite normal for the body. The shared geometry rule
supports closed and open tubes, reflected presentation geometry, and either
player movement direction without per-level normal signs. It preserves the
existing rim anchor, lane identity, movement, spinner response, highlighted
lane, six-line artwork, size, firing, collision, and gameplay state. It is
limited to Atari-presentation `Playing`; exit, Approach, transition, death,
and legacy rendering are outside this correction.

**BRIGHTNESS DECISION:** The temporary RGB-multiplier experiment established
that values below 1.0 visibly reduce brightness, while values above 1.0 offer
no useful visible improvement. No production brightness change will be
pursued. The existing yellow Blaster color/intensity remains accepted as-is;
the temporary `--blaster-brightness` diagnostic and its option/configuration
surface have been removed. This is a concluded diagnostic, not a gameplay or
presentation failure.

**EVIDENCE AND PRESERVATION:** The accepted visual result is a project
decision, and projected rail selection is its project translation; neither
claim is ROM-backed. Gameplay position and movement are unchanged. Existing
accepted geometry and placement, including Levels 8 (+212.28139), 9
(+180.96825), and diagnostic Level 10 (+50), remain frozen. No Level 7
architecture or separate Blaster-exit behavior is changed or reconsidered.

## Blaster Exit/Approach scale correction — manually accepted and frozen (2026-11-17)

**PROJECT DECISION — MANUAL ACCEPTANCE (PASS):** Neal reports that the
Blaster tube-exit defect is fixed on all tested levels, the previous extreme
stretching during exit is gone, and no further work is wanted on this defect.

**PROJECT TRANSLATION — ACCEPTED/FROZEN:** Shared Atari-presentation travel
artwork uses the active adapter's local scale relative to the stable
gameplay-rim adapter scale:

```text
BlasterHeight =
    20
    * CurrentAdapterLocalScale(
        live Blaster depth,
        active presentation offsets,
        active K/ZOffset)
    / StableGameplayRimAdapterLocalScale(
        normal gameplay rim,
        no Approach offsets,
        baseline K=70,
        baseline ZOffset=5)
```

Both scales use the applicable presentation adapter. The stable baseline is
evaluated without mutating live camera state. This is a presentation correction
for the established shared ExitZoom/Approach regression, not a claim about
literal Atari ROM or hardware behavior.

This correction is frozen. Do not retune ordinary Playing, ExitZoom, or
Approach size; the local-scale normalization or stable baseline; exit or
Approach camera; tube geometry or projection; or accepted level placements
without a separately demonstrated regression or an explicitly authorized
milestone. Gameplay and exit simulation are unchanged. The accepted ordinary
Playing outward orientation and current yellow color/intensity remain; the
brightness diagnostic remains removed. Accepted Level 8 (+212.28139), Level 9
(+180.96825), and Level 10 (+50) placements remain unchanged, and Level 7
architecture was not changed.

## ExitZoom focal compensation — manually accepted and frozen (2026-11-18)

**PROJECT TRANSLATION — MANUAL ACCEPTANCE (PASS):** Neal reports that the
ExitZoom focal-point regression is fixed. Level 5 remains fixed, Levels 8 and
9 now exit properly, ordinary Playing presentation remains correct, and
gameplay remains normal. Neal wants no further work on this bug. This is a
presentation-only correction; gameplay and exit simulation are unchanged.

**ACCEPTED PIVOT AND LIFECYCLE:** Closed tubes use the arithmetic center of
their mapped far-rim vertices. Open tubes calculate the common intersection
of their mapped near-to-far rails from the active geometry; they do not use
the midpoint of the terminal endpoints on the omitted closing chord. The
open pivot is computed with a double-precision least-squares fit over
non-degenerate mapped rails and validated by maximum perpendicular residual.
The numerical tolerance is
`max(1e-5, coordinateScale * 32 * float epsilon)`, with `coordinateScale`
equal to the largest absolute mapped coordinate. No focal coordinates are
hardcoded by level.

At ExitZoom onset the mapped pivot is latched. As projection changes, the
shared logical-space translation remains
`latchedPivotAtExitStart - currentMappedPivot`. It is calculated after the
active Atari presentation adapter and accepted per-level placement and
applied before the common portrait host camera. The same translation reaches
the tube, Blaster, Spikes, and tube-space presentation objects. It is inactive
outside ExitZoom, including ordinary Playing and Approach.

**EVIDENCE AND PRESERVATION:** These focal rules are an accepted **PROJECT
TRANSLATION** that resolves the demonstrated project regression. ROM tube
data does not designate the closed far-rim center or open rail-convergence
point as an ExitZoom focal point, and does not specify this C# compensation
architecture. Neal's manual testing establishes the accepted project result,
not ROM behavior. Accepted ordinary Playing placement is unchanged, including
Level 8 `+212.28139`, Level 9 `+180.96825`, and Level 10 `+50`. The separately
accepted Blaster Exit/Approach scale correction remains unchanged. At this
2026-11-18 milestone, Level 10 was diagnostic-only and not required for this
acceptance. Level 7 was outside this focal-point milestone. Its later
reconstruction acceptance covers compatibility with shared ExitZoom and
Approach presentation, not a Level-7-specific focal rule.

## Shared ExitZoom perspective progression — manually accepted (2026-12-26)

**ROM-BACKED:** Atari's exit updater applies one accelerating `zoomspd`
increment to player along-coordinate state and global projection depth.

**PROJECT TRANSLATION:** C# normalizes its unchanged physical exit progress,
applies one accelerating presentation curve, and derives both rendered Blaster
depth and camera K/ZOffset from that shared value. The acceleration mapping is
not exact ROM timing or a complete ROM projection emulator. Collision and
gameplay `Player.Depth`, exit duration and completion, ordinary Playing,
geometry/calibration, focal compensation, and LevelApproach remain unchanged.
The candidate introduces no per-level camera patches, viewport clamps, or
Blaster screen-space pinning.

**MANUAL ACCEPTANCE — PASS:** Neal observed no visible improvement and no
visible regression. Level 12, the principal concern, remains visually
acceptable; the other observed exits also appeared acceptable. Acceptance is
based primarily on unified handling and maintainability, not demonstrated MAME
visual equivalence or a visible Level 12 correction. No further ExitZoom
perspective investigation or refinement is requested.

## Level 7 Atari presentation reconstruction — manually accepted (2026-11-18)

**NEAL MANUAL ACCEPTANCE — PASS:** The severe Level 7 Atari-presentation
depth-motion bug is resolved; Level 7 now plays as expected. Enemy movement
from deep to near appears normal, player-shot movement from near to deep
appears normal, and rim movement appears normal. The tube and gameplay
entities remain registered, the reconstructed tube structure is acceptable,
Level 7 geometry does not need further correction, and no further
Level-7-specific presentation work is wanted for this milestone. Neal also
compared C# and MAME/arcade-reference captures side by side.

**REFERENCE-DERIVED PRODUCTION AUTHORITY:** `LevelConfiguration.Level7Production`
continues to use `LevelLoader.LoadLevel7Clover()` as the one authoritative
production geometry: its 16 ordered points and closed 16-lane topology are
shared by tube and gameplay-entity presentation through
`AtariPresentationAdapter`. The adapter Jacobian remains the local-scale
authority; the final presentation translation is applied consistently and
the common portrait camera is applied once. The removed record-06
two-geometry runtime path is not active. The production clover is not claimed
to be a literal conversion of Atari record 06.

**PROJECT TRANSLATION — ACCEPTED PLACEMENT:** The accepted adapter placement
is `Level7VerticalPlacement = 228.99702f`; horizontal correction is zero.
This placement does not change production points, order, center, offset,
position, depth, topology, lane count, or any gameplay rule. The accepted
normal Flipper path uses gameplay-selected directed transitions, production
geometry, and shared adapter projection, including ordinary and cargo
Flippers.

**PRESERVED EVIDENCE AND BEHAVIOR:** Raw Level 7 record-06 coordinates,
metadata, point order, closed topology, catalog data, Level 7 ROM presentation
metadata, and provenance tests remain preserved as ROM/Atari-backed evidence;
record 06 does not drive the ordinary visible Level 7 tube. The reconstruction
is presentation-only: gameplay state, timing, RNG, recording/playback
determinism, and rendering's read-only relationship to simulation are
unchanged. Accepted Blaster presentation and ExitZoom focal compensation,
Approach/transition behavior, and Levels 8 (+212.28139), 9 (+180.96825), and
diagnostic Level 10 (+50) remain frozen. Legacy/off-option behavior remains
unchanged.

**SEPARATE DEFERRED WHOLE-GAME PRESENTATION MILESTONE:** Neal's side-by-side
comparison found the recognizable Level 7 structure consistent between C#
and the reference, with no accepted evidence of incorrect point order,
connectivity, lane structure, or rail attachment. The C# capture appears
horizontally broader relative to its height. This is a whole-game
viewport/screenshot-proportion issue, not a Level 7 geometry defect; the
captures are not claimed to be pixel-identical. Investigate logical
portrait/playfield dimensions, X/Y scale, viewport aspect, gameplay-area
proportions below the HUD, host/window mapping, screenshot output, and
cross-level consistency only in that separate milestone. No viewport, camera,
HUD, tube geometry, or per-level placement changes are authorized by this
acceptance.

**RETIRED DEVELOPMENT DIAGNOSTICS:** The Level 7 visible-runtime trace and
framebuffer-capture switches, their dedicated renderer instrumentation,
source files, and tests were specific to investigating the reconstructed
presentation and have no continuing general purpose. They are removed after
manual acceptance. Generic playback, screenshot capture, pause, stepping,
and shared diagnostic facilities remain.

## Atari vector gameplay HUD — closeout (2026-11-20)

- **NEAL MANUAL ACCEPTANCE — PASS:** The Atari-presentation vector HUD was
  manually accepted across all implemented/tested levels. It is considered
  extremely close to the arcade presentation; remaining small differences are
  not worth further tuning for this milestone.
- **ROM/DISASSEMBLY EVIDENCE:** Digits 0-9 and uppercase A use documented
  DVG glyph coordinates. Reserve-life Blaster geometry uses the applicable
  documented Atari/disassembly evidence. Digit 1 is one visible vertical
  stroke.
- **PROJECT TRANSLATION:** Layout constants, glyph scales, spacing, stable
  score edge, Raylib palette choices, and the 25-symbol reserve display cap
  are project presentation decisions. The accepted score right edge is
  `192.5`, score baseline is `75`, score scale is `1.50`, level baseline is
  `75`, and reserve-life baseline is `100`.
- **LIVE STATE:** Score and level remain live. Zero displays as one `0`;
  positive score leading positions remain blank. High score and initials come
  from the active leaderboard; the high-score right edge aligns with the
  level's rightmost digit with visible initials spacing. Levels 1-9 render
  without a leading zero, and reserve-life rendering excludes the active
  Blaster. Drawing may cap at 25 but never mutates player lives.
- **DIAGNOSTICS:** HUD `--hud-*` controls remain development-only absolute
  overrides. The accepted HUD state is frozen; no junction-brightness artifact,
  visual retuning, or further HUD/layout work belongs to this milestone.

## Level 15 tube identity and Level 11 remap correction — 2026-11-21

- **ARCADE-OBSERVED:** Neal identifies the preserved open tube as the arcade
  Level 15 tube. Gameplay is generally good and runs normally; detailed Level
  15 gameplay fidelity is not formally accepted, and presentation tuning is
  pending as needed.
- **ROM/DISASSEMBLY-BACKED:** `get_tube_no` uses zero-based `p1_level` as the
  lookup index into `lev_remap`, then uses the returned shape row for geometry
  and tube metadata. Displayed Levels 11-16 map respectively to shape rows
  `8, 12, 14, 15, 10, 11`.
- **RECOVERY CORRECTION:** The prior candidate copied geometry and metadata
  row 10 but called it Level 11 because it treated `lev_remap[10]=$08` as the
  geometry-row identity. The value `$08` is the correct shape row for genuine
  Level 11; displayed Level 15 uses lookup index 14 and
  `lev_remap[14]=$0A`, selecting row 10. The prior C# recovery conflated the
  lookup index with the selected row.
- **LEVEL 11 HANDOFF:** Genuine row 8 is open and has X
  `10 1E 2D 3C 4B 5A 69 78 87 96 A5 B4 C3 D2 E1 F0`, Y all `40`, and angle
  bytes all `00`; scale `$0A`, camera height `$A0`, Y offset `$0100`,
  Flipper scale `$02D0` (low `$50`, high `$05`), and open `$FF`. It is ROM
  evidence only; Level 11 remains unimplemented.
- **PARAMETER SEPARATION:** `curlevel+1` selects effective gameplay
  parameters, independently of the tube lookup/remap. The Level 15 direct
  candidate retains the displayed-Level-11 parameter row only as an explicit
  development baseline. No Level 15-specific gameplay evidence or acceptance
  is claimed. Generic Fuseball identity conservation and $24/$07 Tanker-cargo
  Flipper factory support remain independent of tube identity.
- **PROGRESSION AND PRESENTATION:** Production progression stops at Level 9;
  diagnostic Level 10 is unchanged; Levels 11-14 are not skipped or
  fabricated. Direct Level 15 preserves row-10 geometry without joining the
  campaign. The neutral Atari-presentation default only enables existing
  calibration controls; Level 15 presentation fine-tuning remains pending.

## Genuine Level 11 final closeout - 2026-11-22

- **ARCADE-OBSERVED — FINAL ACCEPTANCE:** Neal accepted genuine row-8 Level 11
  tube identity and open-tube playability, overall gameplay, spinner direction
  (clockwise -> left; counterclockwise -> right), direct Fuseball behavior,
  initial Spike length, normal Spike collision/growth/routing, terminal
  Spiker-to-Tanker conversion, ordinary $24 Flipper routing, $07/$24
  Tanker-cargo behavior, enemy systems, firing, Super Zapper, death/re-entry,
  HUD, wave completion, and the ROM-backed terminal Fuseball correction.
- **PROJECT DECISION — PRESENTATION:** Level 11's accepted Atari-presentation
  calibration is Y gain `1.5`, tube scale `1.1`, and vertical offset `0`.
  These are now production defaults. Existing CLI values remain absolute
  overrides and Levels 1-10 retain their accepted calibration.
- **ROM-BACKED MAPPING:** The displayed-level-to-shape-row correction remains
  frozen. Displayed Level 11 uses lookup index 10 and remapped shape row 8;
  direct Level 15 uses lookup index 14 and remapped row 10.
- **PROJECT TRANSLATION — GENERIC CORRECTNESS:** The direct Fuseball runtime
  identity correction preserves stable original identity, shot/zap collision
  resolution, active-enemy and all-rim accounting, death/re-entry, completion,
  and fail-closed representation. Tanker cargo retains generic $24 repeating
  and $07 straight routes. Terminal Fuseball behavior is supply-state driven
  at the translated toward-rim boundary and has no fixed extra-cycle count.
- **PROJECT TRANSLATION — LEVEL 11:** Generic pending supply is 27; the
  production policy has seven physical enemy slots, dynamic selection,
  direct Fuseball eligibility, corrected initial Spike translation from the
  ROM `$B0` tip source, and terminal Spiker-to-Tanker conversion.
- **HISTORICAL PROGRESSION BOUNDARY:** At this Level 11 closeout, Level 11 was
  terminal and Level 12 remained unimplemented. The 2026-11-23 accepted
  integration implemented production Level 12 and made it terminal at that
  checkpoint. Later work accepted Levels 13-15 and extended the campaign.

## Production Fuseball visual-animation closeout - 2026-11-22

- **ROM-BACKED:** The tracked Atari disassembly contains four Fuseball
  vector-picture records with changing vector presentation. The exact
  original animation clock remains unresolved; neither frame-exact timing
  nor coordinate equivalence of the existing project geometry is claimed.
- **PROJECT TRANSLATION:** The existing shared simulation-tied modulo-16
  visual counter selects four existing phases by division by four. Previously
  it advanced only in the development `FuseballTest` path, leaving production
  on phase zero; it now advances once per qualifying active-play step in both
  production and the development scenario. Legacy and Atari presentation
  select the same phase. The existing geometry, five color groups and 25-line
  structure were not redesigned. Fuseball gameplay and other presentation
  systems are unchanged.
- **PROJECT DECISION — MANUAL ACCEPTANCE:** Neal judged the subtle production
  animation and cadence near perfect, with normal movement and gameplay; the
  figure no longer appears rigidly static while moving. Freeze this accepted
  translation: no additional geometry, color, phase-order or cadence tuning
  is wanted.

## Level 12 final closeout - 2026-11-23

- **ARCADE-OBSERVED — FINAL MANUAL ACCEPTANCE:** Level 12 is closed. No further
  issues remain that block Level 12 acceptance. Neal accepted its genuine tube
  identity and geometry, corrected closed topology, normal gameplay, spinner
  and observed enemy behavior, Flippers, Tankers and cargo, Spikers,
  Fuseballs, starting Spikes, firing, Super Zapper, death/re-entry, wave
  completion, HUD level 12, Atari presentation, accepted vector-digit
  Fuseball bonus popup, and closed-rim Flipper behavior.
- **ROM/DISASSEMBLY BACKED — GEOMETRY AND PRESENTATION INPUT:** Displayed
  Level 12 maps to shape row 12, with recovered ordered geometry and angle
  data, closed metadata, and the recovered presentation metadata. The
  production definition uses `Continuous = true`, 16 playable lanes, and
  final-to-first wraparound. Its model-frame mapping remains the established
  open-tube normalization; it is a project translation, not a recovered
  Level-12-specific arcade camera.
- **PROJECT DECISION — PRESENTATION:** The accepted first-pass Level 12
  defaults are tube Y gain `1.3`, scale `0.8`, and vertical offset `0`.
  `--tube-y-gain`, `--tube-scale`, `--tube-vertical-offset`, and
  `--calibration-guides` remain absolute development overrides. Accepted
  Levels 1-11 and direct Level 15 are unchanged.
- **ROM/DISASSEMBLY BACKED / PROJECT TRANSLATION — ENEMY POLICY:** Raw
  per-species parameter-table values are evidence about those table fields,
  not proof that a species is eligible or reachable in a production wave.
  The Level 12 C# selector allows Flippers, Tankers, Spikers, and Fuseballs;
  Pulsars are not selected. The raw Level 12 Pulsar minimum/maximum values of
  `2` do not enable them. Neal established that Pulsars do not appear before
  Level 17; Level 12 introduces none. Do not infer eligibility from raw table
  values or add Pulsars to Level 12.
- **PROJECT DECISION — PROGRESSION AND VALIDATION:** Level 12 was the terminal
  production level at that checkpoint. A deterministic
  production-backed headless soak bounded to 1,200 ticks checks admission,
  enemy lifecycle, lane validity, and ledger identity conservation. It
  supplements but does not replace Neal's manual gameplay acceptance.
- **PROJECT TRANSLATION — FUSEBALL BONUS PRESENTATION:** In Atari
  presentation, Fuseball bonus values use the accepted Atari HUD vector-digit
  geometry, including the accepted digit `1`. The existing popup value,
  30-tick lifetime, gameplay/tube position, and legacy text presentation are
  preserved. Fuseball scoring awards, animation, and gameplay are unchanged.
  This is a global presentation correction for future levels with Fuseballs.
- **PROJECT TRANSLATION — OPEN-RIM FLIPPER PURSUIT:** An actual failed
  adjacency at an open endpoint reverses live `Direction` and synchronizes
  `RimPursuitDirection`, so pursuit continues away from either endpoint.
  Below-rim programmed routes and closed tubes are unaffected. The pursuit
  latch predates Level 12; the exact stale-latch oscillation became possible
  when open-end neighbor fallback was later added without synchronizing it.
  This historical latent defect was discovered during current testing, not
  introduced by Level 12.
- **DEVELOPMENT ONLY — LEVEL 11 REGRESSION TEST:** The terminal-Spiker test
  now follows the converting original identity and its cargo rather than
  requiring every unrelated legitimate Spiker to disappear. This corrects an
  overbroad assertion only; Level 11 production gameplay is unchanged.
- **PROJECT DECISION — DEFERRED EXITZOOM:** Level 12's generic ExitZoom remains
  visually imperfect. The geometry-derived Level-12-specific correction was
  manually judged worse, rejected, and surgically removed; the prior generic
  path was restored. This presentation-only discrepancy does not block
  gameplay acceptance. Do not claim an arcade-matched Level 12 exit or reopen
  the correction.
- **PROJECT DECISION — BLASTER-DEATH BASELINE:** Blaster-death fidelity
  experiments were rejected and restored to the accepted pre-refinement
  presentation. Their investigation and rejection history remains in
  AI-Logs; experimental production and test code is not part of this closeout.

## Accepted production start selectors and Level 10 integration — 2026-11-23

- **PROJECT DECISION — SELECTOR SEMANTICS:** `--start-level N` starts a fresh
  game at a production campaign member and then follows normal progression.
  Production `--level N` starts already use that same continuing production
  behavior; both selectors now accept production Levels 1-15.
- **PROJECT DECISION — FRESH START:** Both production selectors use ordinary
  fresh-game initialization at the selected level, without synthetic history
  for skipped levels. Level-specific `--levelN-test` and scenario selectors
  remain separate development diagnostics.
- **NEAL MANUAL ACCEPTANCE — PASS:** Neal verified `--start-level 10` startup
  and continuation into Level 11, and normal play through Level 9 -> 10 -> 11
  -> 12 with score and lives carried. No further selector or Level 10
  progression adjustment is required.
- **PROJECT DECISION — PRODUCTION CHAIN:** Level 10 is a production member in
  `9 -> 10 -> 11 -> 12`; the later accepted Level 13 integration extends it
  to `9 -> 10 -> 11 -> 12 -> 13`. Later work extends it through Level 15.
- **ROM-BACKED / PROJECT TRANSLATION — LEVEL 10:** Established Level 10 raw
  geometry and presentation metadata retain their ROM/disassembly-backed
  status. Its preserved Level-7-like gameplay remains a PROJECT TRANSLATION
  where arcade Level 10 mechanics have not been independently established.
  Manual integration acceptance does not upgrade that gameplay evidence.
- **RECORDING / PLAYBACK:** Recording format, deterministic seed and input
  semantics are unchanged. Existing recordings that continue beyond Level 10
  completion or Game Over follow the corrected production progression and
  restart behavior.

## Accepted Level 13 production integration - 2026-11-23

- **NEAL MANUAL ACCEPTANCE — PASS:** Displayed Level 13 is accepted as a
  genuine row-14 production level with closed-tube gameplay, spinner behavior,
  normal gameplay and enemy mix, Tanker behavior/cargo, Spiker and Fuseball
  behavior, no Pulsars, starting Spikes, firing and Super Zapper,
  death/re-entry, wave completion, Level 13 HUD, and normal Atari Playing
  presentation after calibration. It follows Level 12 and was terminal
  at that checkpoint. `--start-level 13` is a genuine production
  start; subsequent promotion extends progression through Level 15.
- **ROM-BACKED — SHAPE AND PRESENTATION:** Displayed Level 13 maps to shape
  row 14. The bounded, disassembly-anchored local K1 read established ordered
  X `B0 80 50 47 18 30 18 47 50 80 B0 B9 E8 D4 E8 B9`, Y
  `E6 D0 E6 B9 AE 80 52 47 14 30 14 47 52 80 AE B9`, and angles
  `0A 06 0C 08 0E 0A 00 0C 02 0E 04 00 06 02 08 04`. Metadata: scale `18`,
  camera `20`, signed Y placement `-352`, closed, Flipper scale `0400`.
  Point centering, `25/14` scaling and Y inversion are PROJECT TRANSLATIONS.
- **ROM/DISASSEMBLY-BACKED — PARAMETER ROW / PICKER:** Ordinary/hard supply
  is `1A`/`1D` (26/29); active limit is 6 with 7 physical slots. Raw species
  min/max values are Flippers `0/5`, Tankers `1/2`, Spikers `2/3`,
  Fuseballs `1/1`, Pulsars `0/0`; Pulsar fire-enable is zero. The ROM picker
  calls only types with a nonzero minimum, so Level 13 production selects
  Tankers, Spikers and Fuseballs, not ordinary Flippers or Pulsars. The
  accepted no-Pulsars-before-Level-17 boundary remains intact.
- **ROM-BACKED / PROJECT TRANSLATION — SPIKE AND MOVEMENT:** Raw starting
  Spike `A0` is an Atari along-coordinate, translated as
  `(F0 - A0) * Level.Depth / 224` to about `142.857` C# height. Flipper program
  `$53` reuses the existing spike-sensitive C# path. Tanker cargo types are
  `01/01`; the established `$53` deep shot-release and `$07` straight paths
  use the `$20` along threshold. Raw shot holdoff `44` is reused as the
  established simulation-tick approximation; enemy-shot limit is 2. These
  mappings are not independent Level 13 timing or handling acceptance.
- **PROJECT TRANSLATION — PRESENTATION / SPINNER:** The accepted presentation
  uses the closed ROM-backed topology, 16 playable lanes, proper final-to-first
  wraparound, and existing raw geometry model-frame normalization `(25/14,-1)`.
  Neal manually accepted tube Y gain `1.2`, scale `1.0`, vertical offset `0`,
  and depth-Y gain `0.3` against MAME. The depth-Y value is a manually accepted
  PROJECT TRANSLATION, not an Atari ROM constant; raw camera-height metadata
  and row-14 geometry are unchanged. The transformed polygon derives spinner
  sign under the existing clockwise-left convention.
- **PRESENTATION FINDING:** The genuine row-14 geometry was not shown to be
  wrong and the near-rim affine silhouette remains structurally preserved.
  The shared reciprocal-depth camera-origin term causes the large
  depth-dependent vertical drift. Existing Y gain, scale, and vertical offset
  cannot independently adjust that degree of freedom; the general
  development-only `--tube-depth-y-gain` control exposes it. It remains
  independent of the other controls, accepts finite signed diagnostic values,
  uses `1` as neutral, and retains per-level availability. The selected Level
  13 `0.3` does not rewrite ROM camera-height data.
- **KNOWN DEFERRED DISCREPANCY — EXITZOOM:** Level 13's exit perspective is
  not fully correct and is similar in character to the separately deferred
  Level 12 issue, but it does not block acceptance. Neal would prefer the
  Blaster to remain visible throughout the exit. Apparent camera/Blaster speed
  divergence is an observation/hypothesis, not a proven simulation defect.
  Accepted global ExitZoom behavior is preserved and no Level-13-specific
  correction or further investigation was performed. A separate future
  deterministic playback/state diagnostic may distinguish real simulation
  divergence from projection-created apparent motion; this is not unresolved
  gameplay.
- **DEVELOPMENT ONLY — VALIDATION:** The production geometry, topology,
  selection, cargo, startup, progression and deterministic 1,200-tick
  headless production soak are automated; the soak **PASSED**. Fresh
  focused/full-suite validation and Release build results are recorded in the
  paired final closeout report. No interactive game was launched.

## Level 14 production closeout - 2026-11-24

- **STATUS — IMPLEMENTED AND MANUALLY ACCEPTED:** Neal reports Level 14 was
  good on the first pass, requiring only minor presentation calibration.
  Normal gameplay, genuine tube/topology, spinner, enemy behavior and cargo,
  Spikers, Fuseballs, absence of Pulsars, starting Spikes, firing, Super
  Zapper, death/re-entry, wave completion and Level 14 HUD pass. No regressions
  or new gameplay bugs were observed; no gameplay correction is required.
  Production continues `9 -> 10 -> 11 -> 12 -> 13 -> 14`, and
  `--start-level 14` is a genuine campaign start. Subsequent promotion adds
  the accepted Level 15 configuration after Level 14.
- **ROM/DISASSEMBLY-BACKED — TUBE:** The established Level 14 mapping selects
  row 15. Bounded reads of the authorized Rev. 2 K1 image recovered X
  `10 1E 21 28 3C 55 66 73 8D 9A AB C4 D8 DF E2 F0`, Y
  `7E 6A 51 3A 2C 2C 38 4E 4E 38 2C 2C 3A 51 6A 7E`, angles
  `0E 0C 0D 0E 00 02 02 00 0E 0E 00 02 03 04 02 00`, remap `0F`, scale
  `0C`, camera `B0`, signed Y offset `+320`, open flag `FF`, and Flipper
  scale bytes `50/04` (translated value `0250`).
- **ROM/DISASSEMBLY-BACKED — PARAMETERS / PICKER:** Ordinary/hard supply is
  `1C`/`20` (28/32); active/physical limits are 6/7. Raw min/max:
  Flippers `0/5`, Tankers `1/2`, Spikers `2/3`, Fuseballs `1/1`, Pulsars
  `0/0`; Pulsar fire-enable `00`. The nonzero-minimum picker reaches Tankers,
  Spikers, and Fuseballs only. Tanker cargo bytes are `01/01`; the Flipper
  program is `$07`, Flipper/Tanker speed `A4`, Spiker speed `00`, Fuseball
  movement probability `DC`, and shared enemy-shot speed `C0`. Fuseball speed
  derives from Flipper speed in ROM startup. Pulsar speed is globally
  initialized as `FE:A0`; Level 14's zero gates keep it unreachable.
- **ROM-BACKED / PROJECT TRANSLATION — SPIKES AND FIRING:** Starting Spike
  raw `A0` is an Atari along-coordinate translated by
  `(F0 - A0) * Level.Depth / 224` to about `142.857` C# height. Raw shot
  holdoff `29` (41) is reused as a PROJECT APPROXIMATION in C# ticks;
  enemy-shot limit is 2, including Tanker bullets.
- **PROJECT TRANSLATION — SYSTEMS / PRESENTATION:** The open tube has 15
  playable lanes, no artificial wrap, and uses the existing endpoint
  reversal/pursuit behavior. Row centering, `25/14` scaling, Y reflection,
  `(25/14,-1)` model frame, and geometry-derived spinner sign are project
  translations. Level 14 uses accepted calibration `(1,1.1,200,1)`, generic
  Approach/ExitZoom and HUD, plus the general depth-Y diagnostic. Shared
  ledger, reconstruction, Spiker, Fuseball, Tanker, shot, and completion
  systems are reused; Level 14 cargo uses the existing straight `$07` route,
  not Level 13's `$53` route.
- **PROJECT DECISION — PRESENTATION:** Accepted tube Y gain is 1, scale 1.1,
  vertical offset 200 and depth-Y gain 1. The controls remain general
  diagnostics and explicit values are absolute overrides.
- **KNOWN DEFERRED DISCREPANCY — EXITZOOM:** Level 14 has a similar exit
  presentation imperfection to the separately deferred Levels 12 and 13.
  Neal reports no associated new gameplay problem and accepts Level 14 with
  this non-blocking discrepancy. No Level-14-specific correction is requested;
  the generic accepted path remains in use.
- **DEVELOPMENT ONLY — VALIDATION:** The deterministic 1,200-tick production
  soak passed; automated tests supplement, rather than establish, Neal's
  manual acceptance. Validation details are in the paired closeout report.

## Level 15 starting-Spike and terminal-Spiker acceptance — 2026-11-24

- **BASELINE CLARIFICATION:** The existing direct-start Level 15 candidate is
  the candidate Neal manually tested. Neal accepts Level 15 gameplay after
  confirming the corrected starting-Spike length and terminal-Spiker behavior.
  Subsequent production promotion adds this accepted configuration after
  Level 14, without changing its gameplay.
- **ROM-BACKED — STARTING SPIKE:** The `$92C5-$92D4` parameter loader selects
  effective level `curlevel+1`; `$9657` points to the `wave_spikeht` table at
  `$9607_53`, with its range starting at level 1. The Level 15 entry is raw
  `$A0`. `set_enm_and_spikes` copies that value into each ROM `spike_ht` slot.
  The byte is an along-tube coordinate, not a C# height.
- **PROJECT TRANSLATION:** Map the ROM `$10-$F0` coordinate span into the C#
  far-end-to-rim `Level.Depth` domain using
  `(0xF0 - raw) * Level.Depth / (0xF0 - 0x10)`. Level 15 `$A0` yields
  approximately `142.857` C# height. The old direct-start value used Level
  11's `$B0` and `0xB0 * Level.Depth / 224f`, approximately `314.286`; it
  omitted the inversion and selected the wrong level's ROM byte. This was a
  Level 15 configuration defect, not a shared Spike or initialization defect.
  Neal manually retested and accepted the corrected starting-Spike length.
  The coordinate conversion is not a claim that ROM coordinates are literal
  rendered pixels.
- **PRESENTATION — MANUALLY ACCEPTED PROJECT DECISION:** Direct Level 15
  defaults are Y gain `1.15`, tube scale `1`, vertical offset `75`, and
  depth-Y gain `1`. These values are frozen; the Spike correction does not
  alter geometry, rendering, or calibration.
- **TERMINAL SPIKER — PROJECT TRANSLATION / MANUALLY ACCEPTED:** Read-only
  investigation found that direct Level 15 had not been wired into the
  existing terminal-Spiker eligibility, not that an established behavior had
  regressed. While generic pending originals remain, the same Spiker identity
  restarts. At zero generic pending originals, that active identity converts
  in place to a Tanker through the existing ledger conversion path, with
  exactly two owned latent cargo identities. Ordinary Tanker-selection
  capacity and unrelated active enemies do not block conversion. The Tanker
  and cargo obligations remain unresolved and prevent completion until they
  are resolved. Neal manually confirmed that the endless cycling defect is
  fixed. This accepts the C# lifecycle translation for the development
  candidate; it does not assert literal ROM behavior.
- **SCOPE:** Starting-Spike count and lane placement, direct-start behavior,
  and Levels 1-14 are preserved. No Level 16 acceptance or implementation work
  is included.

## Level 15 campaign promotion — 2026-11-24

- **PROJECT DECISION:** Production progression is
  `9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15`; Level 15 is terminal until
  Level 16 is implemented. Both `--level 15` and `--start-level 15` use the
  accepted configuration as a fresh production start.
- **MANUAL CAMPAIGN-INTEGRATION ACCEPTANCE:** Neal reports that Level 15
  production promotion passes manual testing: Level 14 completes naturally
  into Level 15, its accepted presentation and configuration activate, and
  play otherwise matches the previously accepted direct-start version. No
  further promotion work is required. This is not new gameplay-fidelity
  evidence.
- The existing score and lives carry, between-level Super Zapper behavior,
  Approach, active HUD transition, and active Level 15 calibration are
  preserved. Recording/playback identity and the generic ExitZoom remain
  unchanged; the known ExitZoom presentation imperfection is non-blocking.
- Neal's Level 15 gameplay and presentation acceptance preceded this
  promotion. Its calibration remains Y gain `1.15`, scale `1`, vertical
  offset `75`, and depth-Y gain `1`.
- The ROM-backed starting Spike raw `$A0` and project-translated height
  approximately `142.857` at depth 400 remain unchanged. The accepted
  terminal-Spiker project translation still converts the same identity to a
  Tanker with two owned cargo identities when pending originals reach zero.
- This promotion does not add Level 16 or change the prior gameplay evidence
  classifications.

## Level 16 final production and presentation closeout — 2026-11-24

**MANUAL ACCEPTANCE — GAMEPLAY:** Neal reports that Level 16 gameplay passes
manual testing, the runtime shared-center Flipper crash is fixed, the
Atari-presentation Blaster interior-side crash is fixed, and final Level 16
manual play passes with no reported Level 16 gameplay blocker. The
ROM-aligned shared-center Flipper transition correction passed manual play;
the Blaster correction passed final manual play.

**ROM-BACKED — GEOMETRY:** retain the exact closed ROM shape row 11 and its
ordered 16 lanes, repeated center points 0 and 8, and accepted two-lobed,
self-touching geometry. No topology change was made during closeout.

**ROM-BACKED / PROJECT TRANSLATIONS:** preserve the implemented Level 16
production configuration and raw presentation metadata. The zero-area lobe
winding rule, `$24` 2/3 Flipper route and ROM-aligned shared-center projection,
Tanker/cargo identity lifecycle, Spiker terminal conversion, firing policy,
and Blaster local-lobe orientation remain their documented translations.
Presentation stays render-only and does not alter model/gameplay state.

**MANUAL ACCEPTANCE — ATARI PRESENTATION:** Neal previously reported that the
Level 16 tube shape looks good and accepts the final presentation with
automatic defaults of Y gain `1.1`, scale `1`, vertical offset `100`, and
depth-Y gain `1`. Each existing `--tube-*` option remains available as an
explicit runtime override. Do not copy Level 15 settings or workarounds into
Level 16.

**DEVELOPMENT ONLY — BACKGROUND OPACITY:** the global
`--background-opacity` diagnostic remains unchanged, with ordinary opaque
black default `1`; there is no Level-16-specific opacity default.

**MANUAL ACCEPTANCE — LEVEL 17:** Neal reports that Level 17 passes manual
gameplay testing and currently finds no defects or noticeable differences from
the arcade version. This acceptance covers ordinary rail and Shape 1
projection, Flipper climb/rim behavior, Tanker and Egg roles, Pulsar behavior,
cycle-1 presentation, accepted HUD colors, absence of starting Spikes and
Spikers, and preserved Levels 1-16 recorded playback.

**ROM-BACKED / PROJECT TRANSLATION — LEVEL 17:** production uses canonical
Shape 1/row 0 reused from Level 1, cycle palette 1, and the Level 17
medium/default wave policy. Ordinary supply is 20; Flippers are 0-3, Tankers
1-1, Spikers 0-0, Pulsars 2-5, and Fuseballs 0-0. Tanker cargo is exactly two
Flippers. Ordinary and cargo Flippers use ROM `$07` below the rim, with the
Tanker-cargo route removed at rim arrival; shared rim pursuit takes ownership.
The shared Flipper/Tanker climb speed is `2.53125f`. Enemy-shot holdoff is 32
ticks and the medium/default active-shot capacity is 3; medium Pulsar firing
is disabled.

**ROM-BACKED ELIGIBILITY:** `wave_spikeht` cycle positions 1-3 are zero for
displayed Levels 17-19, so no starting Spikes or Spikers are eligible.
Nonzero parameter payload may be translated only after eligibility is
established. Level 17 remains terminal; Levels 18+ are not implemented.

## Level 15 shared Fuseball policy correction final closeout — 2026-11-25

**MANUAL ACCEPTANCE — LEVEL 15 SHARED FUSEBALL POLICY CORRECTION:** Neal
manually tested Level 15 after the shared-policy correction. After generic
supply reached zero, the remaining Fuseball entered the established
terminal-rimward behavior and eventually reached the rim. The previously
concerning indefinite ordinary cycling was not observed. Level 15 otherwise
played acceptably for this correction milestone. This accepts the intended
project behavior; it does not establish independent Level 15 ROM policy or
absolute arcade traversal timing.

**PROJECT TRANSLATION — SHARED POLICY:** Level 11 remains genuine
`UsesLevel11RomWavePolicy`; Level 15 remains
`UsesLevel11ParameterDevelopmentBaseline` and is not relabeled as Level 11
ROM policy. Both use `UsesLevel11DerivedGenericPendingSupplyPolicy` where
the shared Spiker and Fuseball lifecycles need the Level-11-derived generic
pending-supply rule. The correction forwards policy into existing shared
behavior; it adds no Level-specific actor, state, ledger, or lifecycle.

**PROJECT ARCHITECTURE — AUDIT RESULT:** The bounded Levels 11/15/17 audit
found no separate target-level Flipper or Tanker actors, identity ledger,
death/reconstruction engine, completion system, collision engine, or active
rim-pursuit implementation. Below-rim movement strategies converge on the
shared rim lifecycle. The sole active generic-lifecycle gap was Level 15's
Fuseball pending-supply policy wiring, now corrected and manually accepted;
the project does not have three separate Level 11/15/17 actor engines.

**SEMANTIC LIFECYCLE POLICY REQUIREMENT:** When configuration flags express
one shared semantic lifecycle policy, applicable consumers should use a
shared semantic predicate/helper rather than independently rebuilding
equivalent level/policy flag sets. Level 15's Spiker path already consumed
the Level-11-derived pending-supply policy while its Fuseball path did not;
both actors needed to ask the same semantic configuration question. A shared
predicate prevents this specific cross-consumer synchronization omission.

**ROUTE-SEMANTICS CAUTION:** A movement-strategy identifier describes its
actual behavior and initialization, not an assumption that a shared ROM byte
implies identical host lifecycle semantics. Distinct route initialization
may be legitimate; every below-rim strategy still converges on the applicable
shared lifecycle unless authoritative ROM behavior establishes otherwise.
The existing `Straight07` / `Level17Straight07` distinction remains unchanged.

**FUTURE-LEVEL DEVELOPMENT DISCIPLINE:** Establish feature/enemy eligibility
before applying ROM parameters; establish the level's configuration;
select an existing shared strategy when behavior matches; add a reusable
strategy only for genuinely distinct behavior; route it into the shared
actor lifecycle; consume shared policies through semantic predicates; and
add regression coverage protecting applicable earlier levels. This records
the safeguard learned from the Level 11 policy wiring first recurring in
Level 15; it does not authorize Level 18+ work.

**DEFERRED FIDELITY QUESTION — NOT A CURRENT DEFECT:** During the same
manual test, Neal waited at least approximately 20 seconds for the terminal
Fuseball to reach the rim and did not observe an obvious hurry-up or
acceleration mode. The test did not establish absolute terminal-traversal
timing against the arcade. It does not establish that Atari has a hurry-up
mode, that C# is wrong, that traversal is too slow, or that shared terminal
speed is incorrect. Neal explicitly defers this question; do not change
Fuseball speed, timers, movement, or terminal-state behavior for it.

**AUTOMATED VALIDATION:** Permanent regression coverage protects Level 15
eligibility, positive and zero pending supply, shared `TerminalRimward`,
identity continuity, completion blocking, player-shot destruction,
death/reconstruction, the shared policy predicate, neighboring-level policy,
Level 11 behavior, Level 15 Spiker behavior, Level 17 Fuseball ineligibility,
and the Level 15 seed-1982 soak. Fresh VSTest focused validation passed 190
tests; the full suite passed 2,075 tests; the seed-1982 1,200-tick deterministic
soak passed. `lvl1-16.json` completed all 35,350 frames (ending at Level 17
Playing, score 134,039, 9 lives, no active enemies); `lvl-17-test.json`
completed all 2,609 frames at Level 17 Complete (score 5,975, 8 lives, no
active enemies). The Release solution build succeeded with zero warnings and
zero errors. Full telemetry and exact commands are in the paired
2026-11-25 final-closeout report.

No Level 17 accepted behavior was reopened. Level 18+ remains untouched.
DebugMCP was not revisited.

## Level 18 final closeout - 2026-11-26

**MANUAL ACCEPTANCE - LEVEL 18:** Neal reports that medium/default Level 18
passes all manual gameplay and presentation testing. No new problems or
regressions were observed. Acceptance covers Shape 2, cycle-1 palette, HUD,
Flippers, Tankers, cargo, Pulsars, enemy shooting pressure, death/re-entry,
natural Level 17 to 18 progression, direct startup, and terminal behavior.
Easy/hard Level 18 variants were not manually accepted.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY:** Level 18 uses displayed
identity 18, progression index 17, ROM `curlevel=$11`, effective `lev=$12`,
zero-based remap index 1, ROM shape row 1, board index 1, and palette index
1. It reuses canonical closed 16-lane Shape 2/Level 2 geometry and the
accepted Shape 2 production projection/calibration rather than copied
Level 18 coordinates.

**ROM-BACKED / PROJECT DECISION - WAVE:** medium supply is 21 originals in a
seven-slot envelope. Initial active Eggs are 4; ordinary eligibility is
Flippers 0-3, Tanker exactly 1, Pulsars 2-5, Spikers 0, and Fuseballs 0.
Starting/dynamic Spikes are absent. Tankers carry exactly two distinct
Flipper cargo identities outside original supply.

**PROJECT TRANSLATION - SHARED ROUTES AND SPEED:** ordinary and Tanker-cargo
Flippers share `EightAdvanceTurn`: eight advances, a held-depth lane turn,
and repeat, with generic rim handoff. The Level 18 medium raw
Flipper/Tanker speed `$AC` translates to shared host climb speed `2.625f`.
Shot holdoff/capacity is 29/3; medium Pulsar firing remains disabled.

**PROJECT TRANSLATION - PULSAR:** the shared Pulsar uses a nullable threshold.
Level 17 retains no-threshold fixed-1 compatibility. Level 18 maps ROM
threshold `$14` to approximately `392.92035f`, uses fixed 1 away/deep and
rimward speed, and uses `21/11` on the deep-side toward-rim region.
The threshold/gate, pulse-clock, and existing near-rim collision interaction
remain a documented implementation boundary, not exact arcade equivalence.

**PROJECT DECISION - PROGRESSION:** natural Level 17 to 18 progression,
direct `--level 18`/`--start-level 18`, and terminal Level 18 behavior are
shared production paths. Level 19 remains unsupported. The `lvl-17-test.json`
recording remains unchanged and now naturally concludes with Level 18
PlayerDying telemetry after the established boundary 1872 begins Level 18
Approach.

## Level 19 final closeout - 2026-11-26

**MANUAL ACCEPTANCE - LEVEL 19:** Neal reports that medium/default Level 19
passes gameplay and corrected presentation testing, with no remaining Level 19
manual testing required. Level 3 also passes manual regression testing after
the shared Shape 3 projection correction.

**ROM-BACKED / PROJECT TRANSLATION - FINAL IDENTITY:** displayed 19,
progression 18, ROM `curlevel=$12`, effective `lev=$13`, cycle 2,
cycle-local position 3, remap index 2, ROM shape row 2, board 2, palette 1.
The medium configuration reuses canonical Level 3 Shape 3 geometry and cycle-1
palette. It is terminal; easy/hard variants are unaccepted.

**ROM-BACKED / PROJECT TRANSLATION - WAVE:** 22 originals, 7 physical slots,
4 initial active Eggs, 4 maximum active Eggs, 2 maximum approaching Eggs,
50-tick hatch interval. Flippers 0-3, one Tanker, Pulsars 2-3, no Spikers,
Fuseballs, starting Spikes, or dynamic Spikes. Exactly two Flipper cargo
identities are Tanker-owned outside original supply.

**PROJECT TRANSLATION - SHARED BEHAVIOR:** ordinary/cargo Flippers use
`EightAdvanceTurn`, generic rim handoff, and host Flipper/Tanker speed
`2.71875f`. Tanker cargo retains distinct ownership, natural and shot release,
Super Zapper, reconstruction, and completion through shared systems. Medium
enemy shots hold off 29 ticks and allow three active shots; Flippers/Tankers
fire, while medium Pulsars do not.

**PROJECT TRANSLATION - PULSAR:** Level 19 uses threshold `$14` mapped to
`392.92035f`, fixed 1 speed, `87/55` deep-side toward-rim speed, pulse beat
`$04`, and shared identity/reconstruction/pulse/collision behavior.

**PRESENTATION ROOT CORRECTED:** the prior implementation resolved Shape 3
metadata/calibration for Level 19 but keyed the accepted projection composition
by `displayedLevel == 3`. The generic branch was therefore wrong for Level 19.
The corrected dispatch is keyed by `ResolveShapeRow(displayedLevel) == 2`.
No Level 19-specific geometry, vertical offset, or calibration was added.
Level 3 numerical output remains unchanged.

**DURABLE EFFECTIVE-OUTPUT REQUIREMENT:** repeated canonical shapes reuse the
effective production presentation, including projection and entity/lane output,
not only structural geometry/metadata/calibration. Shape-specific dispatch must
use canonical shape identity/ROM row. Permanent coverage now protects Shapes
1/17, 2/18, and 3/19 with numerical tube/entity/lane equivalence. Future
second-cycle additions must add their supported pair to this seam.

**PROGRESSION/BOUNDARY:** natural Level 18 to 19 and direct 19 startup share
the accepted terminal-at-that-stage Level 19 configuration.

## Level 20 final closeout - 2026-11-29

**MANUAL ACCEPTANCE - LEVEL 20 - PASS:** Neal manually tested the freshly rebuilt
Level 20 implementation after automated validation and reports no regressions
and no new bugs. Gameplay and presentation are accepted as part of the tested
candidate. This does not reopen or infer behavior for Level 21.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND WAVE:** Level 20 is displayed
level 20, progression index 19, effective gameplay parameter level 20,
canonical Shape 4, ROM shape row 3, Board 4, and cycle-1 palette index 1.
Medium/default ordinary supply is 23 identities with a maximum seven physical
enemy slots. Ordinary original Flippers are not selectable. Tankers are
1-1, Spikers 1-2, Pulsars exactly 2, and Fuseballs 0-0/absent. Exactly one
Tanker carries two Flipper identities outside ordinary supply. The live final
identity tuple remains dynamically selected within these active constraints;
the project does not require a fixed 23-identity tuple.

**PROJECT TRANSLATION - MOVEMENT AND CARGO:** the accepted fresh
implementation reuses the existing Tanker/cargo architecture. Tanker/Flipper
medium host movement uses 2.59375, raw Flipper/Tanker speed `$A6`, and the
Straight `$07` cargo route. Cargo Flippers use cargo identity ownership and
shared release/reconstruction behavior rather than raw player-shot-slot
coupling. Raw starting Spike lane state `$E0` maps to 28.571428 C# height.

**SPIKER - ACCEPTED FUNDAMENTALS:** eligible Spikers 1-2 use positive ascent,
functional persistent Spike growth, and an applicable-lifecycle retreat back
down the tube. The Spike remains below/disconnected from the rim, the Spiker
head remains below the rim, ordinary destruction works, and an undestroyed
Spiker remains lifecycle-completable. Raw Spiker speed `$D0` resolves through
the accepted active resolver to 1.5 C# host speed; firing is enabled.

**PULSAR / FIRING:** exactly two Pulsars use the verified threshold mapping
from raw `$14` and accepted existing Pulsar movement behavior. Medium Pulsar
firing is disabled. Medium/default firing has 23-tick holdoff and three
simultaneous enemy-shot slots, with accepted enemy-shot host movement +3
depth units/tick. Cargo Flipper, Tanker, and Spiker firing are enabled;
Pulsar firing is disabled and Fuseballs are ineligible.

**PRESENTATION:** canonical Shape 4 effective presentation is reused through
the Level 4 canonical definition. Shape 4/Level 20 numerical effective-output
and repeated-presentation coverage remain separate from cycle palette
selection.

**PROGRESSION/BOUNDARY:** accepted progression is Level 19 -> ExitZoom ->
Level 20 Approach/Playing. Level 20 is terminal; direct startup accepts
Level 20; Level 21 and later are unsupported and unreachable.

## Level 21 final closeout - 2026-11-29

**LEVEL 21 MANUAL ACCEPTANCE — PASS:** Neal manually tested Level 21 after
correction of the production repeated-shape presentation regression and
accepts its gameplay and corrected tube presentation for production closeout.
No remaining Level 21 blocker was reported.

**IDENTITY AND WAVE:** Level 21 is displayed/effective level 21, canonical
Shape 5/Level 5 geometry, Board 4, and cycle-1 palette. Medium ordinary supply
is 24 identities in a seven-slot physical envelope. Initial active Eggs are 4,
maximum active Eggs 4, maximum approaching Eggs 2, and reserve/hatch
configuration uses 50 ticks. Eligibility is Flippers 0-4, one Tanker, Spikers
1-2, Pulsars 2-3, and no Fuseballs. The Tanker carries two Flipper identities
outside ordinary supply.

**PROJECT TRANSLATION - MOVEMENT AND FIRING:** starting Spikes use raw `$D8`;
the Flipper movement program is `$53`, raw Flipper/Tanker speed `$94` resolves
through the accepted C# 3.375 host movement translation, and raw Spiker speed
`$D0` resolves through accepted shared Spiker behavior. The Pulsar threshold,
pulse beat `$04`, flip rate `$14`, and fixed/deep-side movement values use the
accepted Level 21 project translations. Medium firing uses the existing
holdoff/capacity configuration and enemy-shot movement; medium Pulsar firing
is disabled.

**PRESENTATION AND SAFEGUARD:** Level 21 reuses canonical Shape 5 presentation
through the Level 5 owner. The generic production safeguard resolves repeated
shapes by canonical ownership for projection dispatch and local offsets,
captures actual renderer/camera tube output, compares supported repeated pairs
dynamically, and allows only cycle palette differences. All supported repeated
shape pairs are enrolled without per-level presentation exceptions.

**PROGRESSION/BOUNDARY:** natural progression is Level 21 -> ExitZoom ->
Level 22 Approach -> Level 22 Playing. Level 22 is the terminal supported
production level; direct startup accepts Level 22, and Level 23+ remains
unsupported and unreachable.

## Level 22 final closeout - 2026-11-30

**PROJECT DECISION - MANUAL ACCEPTANCE:** **LEVEL 22 MANUAL ACCEPTANCE — PASS.**
Neal manually play-tested and accepts Level 22 gameplay and presentation.
Enemy composition, Tanker cargo, Spikers, Pulsars, Fuseballs, and wave
completion/playability are accepted. No Level 22 blocker is reported.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND WAVE:** displayed/effective
Level 22 uses canonical Shape 6 / Level 6, ROM shape row 5, Board 5, and
cycle-1 palette. Its 25 ordinary identities use a seven-record physical
envelope. Selector bounds are Flippers 0-4, Tankers 1-2, Spikers 1-2, Pulsars
1-3, and Fuseballs 1-1; the composition is mixed fixed/variable, not a fixed
whole-wave tuple.

**ROM-BACKED - TANKER CARGO:** at effective `$16`,
`tanker_load = [$01,$01,$01,$01]`; Level 22 Tankers carry two Flippers.
Reusable cargo-group semantics are `$01` = two Flippers, `$02` = two Pulsars,
and `$03` = two Fuseballs. A single Tanker produces a homogeneous pair. This
semantic mapping does not claim that any later level selects `$02` or `$03`.
Level 22 ordinary Fuseballs are separate from Tanker cargo.

**PROJECT TRANSLATIONS / SHARED ACTORS:** starting Spikes use raw `$D4`,
translated to approximately 28.571428 host units. The Flipper program is `$0B`
(`EightAdvanceTurn`); raw Flipper/Tanker speed `$94` uses the accepted 3.375
host translation. Spikers are 1-2 with raw speed `$D8` and the accepted
shared lifecycle. Pulsars are 1-3 with threshold `$A0`, pulse beat `$04`, and
flip rate `$14`; medium/default Pulsar firing is disabled. Fuseballs are 1-1
with movement flag `$40` and probability `$C0`, using the shared Fuseball
lifecycle. Medium/default firing uses raw holdoff `$14` translated to 20 ticks,
three active shots from last-slot raw `$02`, and the stable high-level shared
`+5` host enemy-shot project translation. Host-space values are project
translations, not literal ROM numeric equivalence.

**PRESENTATION AND BOUNDARY:** Shape 6 production presentation is shared by
all levels using Shape 6; Level 22 has no specific presentation calibration.
Natural progression is Level 21 -> ExitZoom -> Level 22 Approach -> Level 22
Playing. Level 22 is terminal production; direct startup accepts Level 22 and
Level 23+ remains unsupported.

## Level 23 final closeout - 2026-11-30

**PROJECT DECISION - MANUAL ACCEPTANCE:** **LEVEL 23 MANUAL ACCEPTANCE — PASS.**
Neal reports that Level 23 passes all manual tests. Gameplay and presentation,
Level 22 -> 23 progression, enemy composition, Tanker/two-Flipper cargo,
Spikers/Spikes, Pulsars, Fuseball behavior, firing, playability, and completion
pass. No remaining Level 23 blocker is reported.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND PRESENTATION:** displayed
Level 23 uses effective parameter level `$17`, canonical Shape 7 / Level 7,
ROM shape row 6, Board 6, and cycle-1 palette. Shape 7 presentation remains
canonical and shared with every level using Shape 7; Level 23 has no
level-specific tube calibration.

**ROM-BACKED - WAVE AND TANKER CARGO:** ordinary original supply is 26 with a
seven-record physical envelope. Bounds are Flippers 0-4, Tankers 1-1,
Spikers 1-2, Pulsars 2-2, and Fuseballs 1-1. Ordinary Flippers are excluded
because their minimum is zero; the `$24` Flipper table value does not admit
ordinary Flippers. Composition remains mixed fixed/variable under the accepted
selector semantics. `tanker_load = [$01,$01,$01,$01]`; `$01` is two Flippers.
Level 23 Tankers carry exactly that homogeneous pair, not Pulsars, Fuseballs,
or mixed cargo. Cargo Flippers use accepted Tanker cargo behavior, not dormant
ordinary-Flipper admission.

**PROJECT TRANSLATIONS / SHARED ACTORS:** starting Spike raw `$D0` maps to
57.142857 host units. The Level 23 Flipper/Tanker raw speed `$9D` has ROM
magnitude 3.09375 and uses the accepted 3.09375 host-speed translation.
Spikers are 1-2 with raw speed `$D0` and the accepted 1.5 host translation,
using the shared Spiker lifecycle. Pulsars are 2-2 with threshold `$A0`,
pulse beat `$04`, and flip rate `$14`; medium/default firing is disabled and
the accepted shared Pulsar policy applies. The ordinary Fuseball is 1-1 with
movement flag `$00` and probability `$C0`; it uses the accepted shared
Fuseball lifecycle. The raw flag's exact semantics remain unresolved and are
not a new Level-23-specific behavior claim.

Medium/default firing uses raw holdoff `$14` as a 20-tick translation, raw
capacity `$02` as three active enemy-shot slots, and the stable high-level
shared `+5` host enemy-shot project translation. Other eligible actors use the accepted
shared firing policy. These host values are project translations, not literal
ROM numeric equivalence.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** the Level 23 closeout
recorded natural progression from Level 22 and a Level 23 terminal boundary at
that time. The later accepted Level 24 boundary is recorded below.

## Accepted production Level 24

**PROJECT DECISION - MANUAL ACCEPTANCE:** **LEVEL 24 MANUAL ACCEPTANCE — PASS.**
Neal reports Level 24 gameplay and presentation pass manual testing, including
Level 23 -> 24 progression, enemy composition, Tanker/two-Flipper cargo,
Spiker, Pulsar, Fuseball, firing, playability, and completion. No regressions
or new bugs were observed, and no remaining Level 24 blocker is reported.
Visible playback of `lvl1-16.json` works as expected. This acceptance does not
include Level 25.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND PRESENTATION:** displayed
Level 24 uses effective parameter level `$18`, canonical Shape 8 / Level 8,
ROM shape row 7, Board 7, and palette cycle 1. No Level-24-specific tube
calibration exists. Canonical Shape 8 geometry and presentation remain shared
by every displayed level using Shape 8.

**ROM-BACKED - WAVE AND TANKER CARGO:** ordinary original supply is 27 with a
seven-record physical envelope. Bounds are Flippers 0-5, Tankers 1-1,
Spikers 1-2, Pulsars 2-2, and Fuseballs 1-1. Ordinary Flippers are excluded
while their minimum is zero; composition remains mixed fixed/variable under
the accepted selector semantics. `tanker_load = [$01,$01,$01,$01]`; `$01`
means a homogeneous pair of two Flippers. There is no Pulsar, Fuseball, or
mixed cargo. Cargo Flippers use accepted Tanker cargo behavior.

**PROJECT TRANSLATIONS / SHARED ACTORS:** starting Spike raw `$C8` maps to
approximately 71.42857 host units. The ordinary Flipper movement selector is
`$19`, but ordinary Flippers remain excluded; raw Flipper/Tanker speed `$9A`
has ROM magnitude 3.1875 and uses the accepted 3.1875 host-speed translation.
Spikers are 1-2 with raw speed `$D0`, accepted 1.5 host speed, and the shared
fundamental lifecycle; no Level-24-specific Spiker behavior is introduced.
Pulsars are 2-2 with threshold `$A0`, pulse beat `$04`, flip rate `$28`, and
medium/default firing disabled. Their accepted project movement mapping uses
1.375 fixed speed and the shared deep-side Flipper/Tanker speed. Fuseballs are
1-1 with movement flag `$40` and probability `$C0`, using shared Fuseball
behavior. The exact observable mapping of those raw Fuseball values remains a
non-blocking PROJECT-TRANSLATION uncertainty and is not a new behavior claim.

Medium/default firing uses raw holdoff `$14` as a 20-tick project translation,
capacity raw `$02` as three simultaneous enemy-shot slots, and the stable
high-level shared `+5` host enemy-shot project translation. Pulsar firing is disabled; other
eligible actors retain the accepted shared firing policy. These host values
are project translations, not literal ROM/host numeric equivalence.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** natural progression is
Level 23 -> ExitZoom -> Level 24 Approach -> Level 24 Playing. Level 24 is
terminal accepted production; the established terminal-boundary advancement
rule remains in force. Direct startup accepts Level 24; Level 25+ remains
unsupported.

## Accepted production Level 25

**LEVEL 25 MANUAL ACCEPTANCE — PASS:** Neal reports Level 25 gameplay and
presentation pass manual testing. Level 24 -> 25 progression, enemy behavior,
Tanker cargo, Flippers, Spikers, Pulsars, Fuseballs, firing/playability,
completion, and recorded playback work without error. No remaining Level 25
blocker is reported. The broader deferred Pulsar observation issue remains
dormant and was not reopened.

**PROJECT DECISION / ROM-BACKED CONFIGURATION:** displayed/effective Level 25
uses canonical presentation owner Level 9, canonical Shape 14 / ROM shape row
13, Board 13, and palette cycle 1. There is no Level-25-specific calibration;
Level 25 reuses the accepted Level 9 presentation geometry and calibration.
The ordinary enemy supply is 28 in a seven-slot physical envelope. Dynamic
selector bounds are Flippers 0-4 with ordinary selection disabled, Tankers
1-1, Spikers 1-2, Pulsars 2-2, and Fuseballs 1-1.

Raw starting Spike `$C0` translates to accepted host height 85.714.
Flipper/Tanker host speed is 3.28125, Spiker host speed 1.5, and fixed Pulsar
host speed 1.375. These host values are accepted project translations of the
raw ROM values, not claimed as ROM numeric identity.

**PROJECT TRANSLATION — ORDINARY FLIPPERS:** ordinary Level 25 Flippers use
ROM selector `$53` mapped to the existing `Level9SpikeSensitive` C# semantic
strategy. The route advances, inspects the current-lane Spike, flips using
existing direction state when the gate is met, continues/ends the flip,
resumes movement, and hands off to the shared rim lifecycle. This does not
change frozen Levels 5, 9, 13, or 21 mappings.

**PROJECT TRANSLATION — TANKER CARGO:** Level 25 Tanker cargo remains separate
from ordinary `$53` behavior. The accepted cargo group is the straight `$07`
route carrying one pair of two Flippers; there is no inferred mixed cargo.

Pulsar threshold `$A0`, pulse beat `$04`, and flip rate `$14` use the existing
Pulsar configuration; medium/default Pulsar firing remains disabled. Fuseballs
use the Level 25 accepted `$00/$C0` movement/probability configuration and
shared actor behavior. Medium/default firing uses 20-tick holdoff, three active
enemy-shot slots, and the stable high-level shared +5 host enemy-shot project
translation.

**PROGRESSION AND TERMINATION:** `Level 24 -> ExitZoom -> Level 25 Approach ->
Level 25 Playing`, followed by `Level 25 -> ExitZoom -> Level 26 Approach ->
Level 26 Playing`. Level 26 is the terminal accepted production level.
Direct startup accepts Levels 1-26. Level 27+ remains unsupported.

**LEVEL 26 MANUAL ACCEPTANCE:** Level 26 composition and presentation,
Tanker-cargo Flippers, cargo movement, post-death reconstruction, and
playability/completion are **MANUAL ACCEPTANCE - PASS**. Ordinary original
Flippers are disabled. Visible Level 26 Flippers arise from Tanker cargo or
the accepted lifecycle representation of those obligations. This is distinct
from visual Eggs: all Eggs remain visually identical tiny red dots, and Neal's
arcade/MAME observation found no independent bottom-entry Flipper or Egg that
materializes an individual Flipper.

**LEVEL 26 TANKER CARGO:** the ordinary supply is 29; the accepted Tanker
cargo is two Flipper identities. ROM movement program `$87` maps to the
reusable C# semantic strategy `PlayerRelativeFlipAwayFourAdvance`: released
cargo repeatedly flips while climbing, executes four post-flip advances,
recalculates relative to the current player lane, and repeats until
rim/destruction where depth permits. This is not a permanent `Straight07`
route and not a `Level26Special` strategy.

**LEVEL 26 RECONSTRUCTION:** Level 26 uses the existing accepted generic
`UsesGenericRomDeathReconstruction` policy. After an accepted post-Blaster-death
reconstruction, unresolved cargo obligations return as generic obligations;
no individual Flipper enters from the bottom and no cargo Egg materializes an
individual Flipper. Later visible Flippers arise through Tanker release. The
generic identity model is a **PROJECT TRANSLATION / PROJECT DECISION**, not
literal Atari cargo identity bookkeeping.

**LEVEL 26 PRESENTATION:** Displayed Level 26 reuses canonical presentation
owner Level 10. There is no Level-26-specific presentation calibration.
Shape, tube/entity/lane effective presentation, and cycle-one presentation
reuse the canonical Level 10 owner through the shared architecture.

**TANKER-SHOT STABLE TRANSLATION:** Level 20 and Level 21 MAME runtime
measurements establish that Tanker/projectile lead remains practically stable
at approximately 2 rimward units/update in the high-level region. The accepted
project translation retains existing Tanker movement and changes only shared
enemy-projectile movement: effective Levels 1-20 continue at 3 host
units/update, while effective Levels 21-32 use 5 host units/update. This is a
**PROJECT TRANSLATION**, not a claim that `5` is literal ROM speed. It is
routed through the shared enemy-projectile path for representative Tanker,
Spiker, and Flipper firing behavior. Spiker projectiles remain faster than
their firing Spikers. The Levels 21-26 Tanker-shot lead manual acceptance is
**MANUAL ACCEPTANCE - PASS**.

**CANONICAL PRESENTATION CONSOLIDATION:** all 16 first-cycle canonical
presentation owners resolve through one shared owner lookup. Presentation
lookup is separate from campaign support, and repeated levels inherit existing
owner metadata/model-frame/calibration without per-level presentation copies.
The accepted Levels 1-26 presentation endpoints remain exact.

**GLOBAL DEVELOPMENT-ONLY INVINCIBILITY:** the global `--invincible` diagnostic
is manually accepted and preserves enemy behavior while suppressing Blaster
destruction and life decrement. It applies to every supported level
automatically, has no level-specific restriction, and does not extend the
supported boundary or classify invincibility as arcade behavior. Unsupported
levels remain unsupported.

## Accepted production Level 27

**MANUAL ACCEPTANCE - PASS:** Neal manually accepted Level 27 gameplay,
playability/completion, Flipper behavior, presentation/tube alignment, and
overall playability. Record `LEVEL 27 MANUAL ACCEPTANCE — PASS`. Accepted
production advances to Levels 1-27, Level 27 is terminal, and Level 28+
remains unsupported.

**CONFIGURATION:** displayed/effective Level 27 uses progression index 26,
Board 10, canonical presentation owner Level 11, and no Level-27-specific
presentation calibration or entity compensation. Ordinary original supply is
27 in seven physical enemy-record slots. Ordinary Flippers are excluded.
Tanker, Spiker, Pulsar, and Fuseball bounds are 1/1, 1/2, 2/2, and 1/1.
Tanker cargo is two Flipper identities.

Flipper/Tanker host speed is 3.09375, Spiker host speed is 1.5, starting Spike
host height is approximately 114.286, enemy-shot holdoff is 20 ticks, and
maximum active enemy shots is 3. The accepted shared enemy-projectile
translation for effective Levels 21-32 remains 5 host units/update; it is not
redefined for Level 27.

**FLIPPER AND PRESENTATION REUSE:** Level 27 reuses accepted Level 11
`BelowRimFlipperProgram.Level11Repeating24` semantics and Level 11 canonical
tube presentation. No Level-27-specific Flipper strategy or rendering
correction was added.

**WORKING ASSUMPTION:** fundamental enemy behavior is treated as stable through
the game unless Neal manually observes a concrete discrepancy. Levels 27-32
reuse accepted fundamentals and repeat corresponding Levels 11-16 Flipper
patterns. This remains a project working assumption/manual-validation strategy,
not a ROM-proven whole-game invariant.

**DEFERRED PRESENTATION:** the shared rim-entity issue in Levels 11 and 27
affects rim Flippers and Level 27 Pulsars, which can appear vertically
stretched/taller and narrower than MAME. The apparent issue is more visible
during Pulsar pulse, but the tube alignment itself passed. It is
`SHARED LEVEL 11/27 RIM-ENTITY RENDERING DISCREPANCY — DEFERRED /
NON-BLOCKING`. Future work, if authorized, compares shared entity rendering
with Incitti's implementation only; it must not alter tube geometry or reopen
Level 27 behavior.

**DEFERRED PULSAR:** broader Pulsar gameplay behavior remains deferred until
after Level 32 unless Neal opens it earlier. Level 27 Pulsar mechanics are
accepted for this milestone, and visual distortion is not conflated with
Pulsar gameplay behavior.

## Accepted production Level 28

**MANUAL ACCEPTANCE - PASS:** Neal manually accepted overall Level 28
gameplay. Record `LEVEL 28 MANUAL ACCEPTANCE — PASS`. Accepted production
advances to Levels 1-28, Level 28 is terminal, and Level 29+ remains
unsupported.

**FUSEBALL MAXIMUM CORRECTION:** the earlier candidate
`MinimumFuseballs = 1`, `MaximumFuseballs = 3` was superseded by Neal's manual
MAME verification and play-testing. The corrected accepted configuration is
`MinimumFuseballs = 1`, `MaximumFuseballs = 1`. Evidence:
`NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE CORRECTION`. Record
`LEVEL 28 FUSEBALL MAXIMUM CORRECTION: MANUAL ACCEPTANCE — PASS`. No additional
Fuseball test is pending.

**CONFIGURATION:** displayed/effective Level 28 uses progression index 27,
Board 11, canonical presentation owner Level 12, and no Level-28-specific
presentation calibration or entity compensation. Ordinary original supply is
29 in seven physical enemy-record slots. Flipper bounds are 0-5 with ordinary
selection disabled, and Tanker, Spiker, Pulsar, and Fuseball bounds are 1-2,
1-1, 1-3, and 1-1. Tanker cargo types are raw $03 and $01.

Flipper/Tanker host speed is 3.5, Spiker host speed is 1.5625, starting Spike
raw is $A8, Pulsar threshold is $A0 and flip rate is $14, enemy-shot holdoff is
20 ticks, active enemy-shot capacity is 3, and the shared high-level enemy-
projectile translation is 5 host units/update.

**FLIPPER AND PRESENTATION REUSE:** Level 28 reuses
`BelowRimFlipperProgram.Level12ConstantFlip` and canonical Level 12
presentation. No Level-28-specific Flipper strategy, geometry, projection,
calibration, placement, or ExitZoom correction was added.

**WORKING ASSUMPTION:** the project continues to treat fundamental enemy
behavior as stable for Levels 27-32 until Neal identifies a concrete gameplay
discrepancy. Levels 27-32 reuse corresponding Levels 11-16 Flipper patterns.

**DEFERRED:** broader Pulsar gameplay and the shared Level 11/27 rim-entity
rendering discrepancy remain outside the Level 28 acceptance scope.

## Accepted production Level 29

**MANUAL ACCEPTANCE - PASS:** Neal manually accepted Level 29 gameplay.
Accepted production advances to Levels 1-29; Level 29 is terminal and Level
30+ remains unsupported.

**CONFIGURATION:** displayed/effective Level 29 uses progression index 28,
Board 12, canonical presentation owner Level 13, and second-cycle palette 1.
Ordinary original supply is 27 in seven physical enemy-record slots. Flipper
bounds are 0-5 with ordinary selection disabled; Tanker, Spiker, Pulsar, and
Fuseball bounds are 1-1, 1-2, 2-2, and 1-1. Tanker cargo types are raw `$01`
and `$01`.

Flipper/Tanker host speed is 3.375, Spiker speed is 1.5, starting Spike raw is
`$A0` (approximately 142.857 host units), Pulsar threshold is `$A0`, pulse
beat `$04`, and flip rate `$14`; Pulsar firing is disabled. Fuseball movement
inputs are `$00` / `$C0`. Shot holdoff is 20 ticks, enemy-shot capacity is 3,
and the shared Levels 21-32 enemy-projectile translation is 5 host
units/update.

**PULSAR BOUNDS:** accepted Level 29 bounds are 2-2, following the explicit
Level 29 table bytes. The older prose summary says 17-32 maximum 3 and the
accepted Level 28 translation remains 1-3. This evidence conflict is not
reopened by Level 29 acceptance; Level 28 remains frozen. The candidate
shared-behavior promotion for Levels 17-32 does not alter or resolve this
per-level bounds conflict; Levels 33+ remain unchanged/deferred.

**FLIPPER AND PRESENTATION REUSE:** Level 29 reuses accepted Level 13
`BelowRimFlipperProgram.Level9SpikeSensitive` semantics and canonical Level 13
presentation. No Level-29-specific geometry, projection, calibration,
placement, or ExitZoom correction was added.

**PROJECTILE TRANSLATION:** Level 29 uses the shared 5 host units/update
enemy-projectile translation for effective Levels 21-32. This remains a
PROJECT TRANSLATION, not a claim of exact fractional ROM equivalence.

**WORKING ASSUMPTION:** fundamental enemy behavior remains stable for Levels
27-32 unless Neal's manual gameplay identifies a concrete discrepancy.
Corresponding Levels 11-16 Flipper patterns are reused. Manual gameplay is the
acceptance authority; investigate only concrete discrepancies.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 28 -> ExitZoom -> Level 29 Approach -> Level 29 Playing`. Level 29 is
terminal; Level 30+ remains unsupported. Global `--invincible` remains
DEVELOPMENT-ONLY and works through shared supported-level handling.

**PULSAR BEHAVIOR STATUS:** the earlier deferral is superseded for Levels
17-32 by the manually accepted shared-policy promotion documented above.
Levels 33+ remain unchanged/deferred. The shared Level 11/27 rim-entity
rendering discrepancy remains deferred/non-blocking.

## Accepted production Level 30

**MANUAL ACCEPTANCE — PASS:** Neal reported `LEVEL 30 MANUAL ACCEPTANCE —
PASS`. Accepted production is Levels 1-30; Level 30 is terminal and Level 31+
is unsupported. No additional Level 30 gameplay correction was requested.

**CONFIGURATION:** displayed/effective Level 30 uses progression index 29,
canonical presentation owner Level 14, Board 13, and second-cycle palette 1.
Ordinary original supply is 29 in seven physical enemy slots. Flipper bounds
are 0-5 with ordinary selection disabled; Tanker, Spiker, Pulsar, and Fuseball
bounds are 1-2, 1-1, 1-3, and 1-1. Tanker cargo types are raw `$02` and `$03`.
Starting Spike raw is `$A0` (host translation approximately 142.857).
Flipper/Tanker host speed is 3.09375 and Spiker speed is 1.5625. Pulsar
threshold is `$A0`, pulse beat `$04`, flip rate `$14`, and firing is disabled.
Fuseball movement inputs are `$40` / `$C0`. Shot holdoff is 20 ticks,
enemy-shot capacity is 3, and enemy projectile movement uses the accepted
5-host-units/update translation for effective Levels 21-32.

**MANUAL CONFIGURATION AUTHORITY:** Level 30 `MaximumPulsars = 3` and
`MaximumFuseballs = 1` are `NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE
INPUT`. These accepted values are not reopened as investigation questions.

**FLIPPER AND PRESENTATION REUSE:** Level 30 reuses accepted Level 14 Flipper
behavior and the canonical Level 14 presentation. No Level-30-specific
movement or presentation adjustment was added.

**LEVELS 27-32 REUSE STRATEGY:** fundamental enemy behavior is assumed stable
unless Neal's manual gameplay identifies a concrete discrepancy. Corresponding
Levels 11-16 Flipper behavior is reused; manual gameplay remains the
acceptance authority, and investigation is limited to concrete observed
discrepancies.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 29 -> ExitZoom -> Level 30 Approach -> Level 30 Playing`. Level 30 is
terminal; direct startup and progression to Level 31+ remain unsupported.
Global `--invincible` remains DEVELOPMENT-ONLY and uses the shared
supported-level path.

**PULSAR BEHAVIOR STATUS:** the earlier deferral is superseded for Levels
17-32 by the manually accepted shared-policy promotion documented above.
Levels 33+ remain unchanged/deferred. The shared Level 11/27 rim-entity
rendering discrepancy remains deferred/non-blocking.

## Accepted production Level 31 (2026-12-03)

**MANUAL ACCEPTANCE — PASS:** Neal reported `LEVEL 31 MANUAL ACCEPTANCE —
PASS` after retesting the selector-dispatch and Flipper/Tanker speed
corrections. Accepted production is Levels 1-31; Level 31 is terminal and
Level 32+ is unsupported. No further Level 31 gameplay investigation or
retuning is requested.

**PROJECT DECISION / CONFIGURATION:** displayed/effective Level 31 uses
progression index 30, Board 14, canonical presentation owner Level 15, and
second-cycle palette 1. Ordinary original supply is 31 within seven physical
enemy slots. Flippers are 0-5 with ordinary selection disabled; Tankers are
1-3, Spikers 1-1, Pulsars 1-4, and Fuseballs 1-1. Tanker cargo consists of
two Flipper identities. `MaximumPulsars = 4`, `MaximumFuseballs = 1`, and
`MaximumSpikers = 1` are `NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE
INPUT`. Starting Spike raw is `$A0` (host translation approximately 142.857).
Spiker host speed is 1.5625. Pulsar threshold is `$A0`, pulse beat `$06`, flip
rate `$14`, fixed movement speed 1.375, deep-side movement speed 5.0, and
firing is disabled. Fuseball movement inputs are `$C0` / `$C0`. Shot holdoff
is 20 ticks and active enemy-shot capacity is 3.

**PROJECT TRANSLATION — FLIPPER/TANKER SPEED:** raw Flipper speed remains
`$60`; the accepted practical C# host-speed translation is 3.09375. This is
not a claim that raw `$60` literally equals 3.09375. The Level 31 Pulsar
deep-side speed remains explicitly 5.0 and is not aliased to the corrected
Flipper/Tanker constant.

**PROJECT TRANSLATION — PROJECTILES:** effective Levels 21-32 retain the
accepted 5 host units/update enemy-projectile translation. At Level 31 the
Tanker/Flipper host speed is 3.09375, leaving positive configured relative
projectile movement of 1.90625 host units/update. Production regression
coverage protects sustained projectile lead; this is not literal ROM-speed
equivalence.

**SELECTOR CORRECTION:** the candidate enabled both
`UsesLevel11ParameterDevelopmentBaseline` and
`UsesLevel31RomWavePolicy`, but the production mixed-enemy factory checked the
Level 11 baseline first. This dispatched Level 31 through
`Level11WaveSelection`, causing serial one-Spiker admission instead of
allowing a Spiker to coexist with a required non-Spiker. Accepted production
dispatch gives `Level31WaveSelection` precedence while retaining the Level 11
parameter baseline for its other shared consumers. Permanent production-path
coverage protects Level 31 coexistence and selector ownership for Levels 11,
15, and 30.

**FLIPPER AND PRESENTATION REUSE — PROJECT DECISION:** Level 31 reuses
accepted Level 15 Flipper behavior and canonical Level 15 presentation, as
manually verified within the Levels 27-32 repeated-tube pattern. No
Level-31-specific movement strategy, geometry, projection, calibration, or
placement was introduced.

**LEVELS 27-32 WORKING ASSUMPTION:** fundamental enemy behavior is assumed
stable unless Neal observes a concrete discrepancy during manual gameplay.
For Level 32, the intended Flipper relationship is accepted Level 16 behavior;
Level 32 itself remains unsupported and is not implemented here.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 30 -> ExitZoom -> Level 31 Approach -> Level 31 Playing`. Level 31 is
terminal; direct startup and progression to Level 32+ remain unsupported.
Global `--invincible` remains DEVELOPMENT-ONLY and uses shared
supported-level handling.

**DEFERRED:** broader Pulsar gameplay investigation remains deferred until
after Level 32. The shared Level 11/27 rim-entity rendering discrepancy
remains deferred/non-blocking.

## Accepted production Level 32 (2026-12-03)

**MANUAL ACCEPTANCE — PASS:** Neal manually retested the corrected Level 32
candidate and reported `LEVEL 32 MANUAL ACCEPTANCE — PASS`. Accepted
production is Levels 1-32; Level 32 is terminal and Level 33+ is unsupported.

**PROJECT DECISION / ROM-BACKED CONFIGURATION:** displayed/effective Level 32
uses progression index 31, Board 15, canonical presentation owner Level 16,
and second-cycle palette 1. Ordinary original supply is 27 in seven physical
enemy slots. Ordinary Flipper selection is disabled with bounds 0-5. Tanker,
Spiker, Pulsar, and Fuseball bounds are 1-1, 1-2, 2-2, and 1-1. Tanker cargo
contains two Flipper identities from raw `$01`/`$01`.

Raw Flipper/Tanker speed remains `$8B`; the accepted practical C# host
translation is 3.09375. This is a project translation, not literal raw-byte
equality. Spiker host speed is 1.5, starting Spike raw is `$A8`, Pulsar
threshold/pulse beat/flip rate are `$A0`/`$04`/`$28`, fixed Pulsar movement
is 1.375, and deep-side Pulsar speed remains independently 5.0. Fuseball
movement inputs are `$40`/`$C0`. Shot holdoff is 20 ticks, active enemy-shot
capacity is 3, and enemy projectile movement is 5 host units/update with
positive Tanker projectile lead.

**SELECTOR AND MIXED ADMISSION:** Level 32 uses a distinct
`Level32WaveSelection` in real production `CreateLevel3MixedEnemy` dispatch,
ahead of shared baseline behavior. Its production tests protect required
Pulsar/Tanker/Spiker/Fuseball minima, species maxima, the seven-record
physical envelope, variable remaining selection, and natural production
mixed admission. The composition is variable and no exact whole-wave species
sequence is claimed.

**SHARED-CENTER RUNTIME REGRESSION:** the initial Level 32 candidate reused
Level 16 geometry, pivot mode, and below-rim/cargo policy but omitted
`RomFlipperLaneAngles`. It could enter generic polygon-boundary endpoint
clamping and throw on shared-center projection. Accepted production restores
`RomFlipperLaneAngles = Level16Production.RomFlipperLaneAngles`; the generic
exception and polygon-clamping fallback remain invalid and unchanged.
Dynamic Level 16 shared-center contracts now cover every supported canonical
repetition, including Level 32, Tanker-cargo projection, and production draw
callbacks.

**FLIPPER AND PRESENTATION REUSE:** Level 32 reuses accepted Level 16
Flipper/cargo movement and canonical Level 16 presentation. No
Level-32-specific tube geometry, presentation calibration, or movement
strategy was added.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 31 -> ExitZoom -> Level 32 Approach -> Level 32 Playing`. Level 32 is
terminal; direct startup and progression to Level 33+ are unsupported.

**ARCHITECTURAL FOLLOW-UP AND DEFERMENTS:** closeout records a future
architecture concern: separately assignable geometry, lane-angle metadata,
movement, and policy fields can form incomplete configuration reuse. This
task does not refactor it. Broader Pulsar gameplay and the shared Level 11/27
rim-entity rendering discrepancy remain deferred.

## Accepted production Level 33 (2026-12-04)

**LEVEL 33 MANUAL GAMEPLAY ACCEPTANCE — PASS:** Neal accepted normal Level 33 play,
composition and caps, homogeneous Flipper/Fuseball Tanker cargo, the Fuseball
Tanker marker, both cargo release paths and placement, Straight07 death/re-entry,
practical enemy speed, positive Tanker projectile lead, presentation, wave
completion, and terminal behavior. This acceptance follows the reported
Straight07 re-entry, Fuseball release, release-placement, and Fuseball-cap
corrections. No further manual run is required solely for closeout.

**PRODUCTION IDENTITY AND BOUNDARY:** Level 33 uses progression index 32,
effective gameplay parameter 33 (`$21`), ordinary supply 33, canonical Level 1
tube/presentation, and palette cycle 2. Level 32 progresses through ExitZoom
to Level 33 Approach and Playing. Level 33 is terminal; Level 34+ remains
unsupported.

**COMPOSITION AND CARGO:** Level 33 has no Spikers or starting Spikes. Ordinary
Flipper bounds are 0-5 with direct admission disabled; Tankers are 1-2,
Pulsars 1-3, and Fuseballs 1-5. Tankers own two typed cargo identities, each
retaining its owner, child ordinal, species, and lifecycle. The only cargo
pairs are Flipper+Flipper or Fuseball+Fuseball; Pulsar and mixed cargo are
excluded. Latent Fuseball cargo counts toward `MaximumFuseballs = 5`; release
changes representation of existing identities.

**CARGO RELEASE AND RE-ENTRY:** `Tanker.ReleaseCargo` supplies adjacent
`SourceLane` values and the Tanker's current release `Height` to either cargo
factory. Fuseball cargo therefore uses the same accepted release placement as
Flipper cargo for Blaster destruction and natural rim/top release. Fresh
Straight07 and Level17Straight07 Flipper cargo re-entry begins on the straight
climb leg without requiring a Tanker-release transition; newly released
children retain their real release transition.

**TUNING AND PRESENTATION:** Flipper/Tanker practical host speed is 3.09375
and enemy projectile speed is 5, both accepted project translations; positive
Tanker projectile lead is preserved. The cycle-2 host palette and its
Fuseball-carrying Tanker center marker are project translations based on
Neal's MAME visual evidence, not recovered palette bytes. The shared player
shot geometry resolves colors through the 16-level cycle owner. Cycles 0, 1,
and 2 intentionally retain equal existing shot colors for now; per-cycle
arcade Blaster-shot color fidelity remains deferred.

**ARCHITECTURE EFFECTIVENESS:** Extension-safety guidance helped separate
presentation, gameplay, cargo, and tuning responsibilities; capability
inventory reduced some rediscovery. Typed cargo required coordinated shared
lifecycle changes. Automated validation did not prevent every manual defect:
gameplay testing exposed Straight07 re-entry and Fuseball release-placement
defects, after which capability-oriented regressions were added. This
milestone does not establish that the architecture eliminated regressions.

## Accepted production Level 34 (2026-12-05)

**LEVEL 34 MANUAL GAMEPLAY ACCEPTANCE — PASS:** Neal accepted the complete
Level 34 candidate. No additional manual gameplay run is required solely for
this closeout.

**PRODUCTION IDENTITY AND BOUNDARY:** Level 34 uses progression index 33,
effective gameplay parameter 34 (`$22`), Board 1, canonical Level 2 tube
presentation, shape row 1, palette cycle 2, and terminal displayed level 34.
Level 33 progresses through ExitZoom to Level 34 Approach and Playing. Direct
startup supports `--start-level 34` and `--level 34`; Level 35+ is unsupported.

**SUPPLY AND COMPOSITION:** Ordinary original medium/default supply is 27.
The effective `$22` parameter falls in the ROM hexadecimal `$1B-$27` constant
range returning `$1B` (27). The previous Level 33 range interpretation was
incorrect; accepted production Level 33 supply 33 remains frozen and is not
changed. The physical/project envelope is seven. There are no starting Spikes
or Spikers. Flippers are 0-5, Tankers 1-2, Pulsars 1-3, and Fuseballs 1-5.
Ordinary Flipper admission remains disabled.

**CARGO AND MOVEMENT:** Tankers own exactly two homogeneous typed cargo
identities: Flipper+Flipper or Fuseball+Fuseball. Pulsar cargo and mixed cargo
are excluded. The existing cargo ledger and lifecycle are reused. Level 34
Flippers use the shared `EightAdvanceTurn` / `$0B` program and rim handoff.

**TUNING AND PRESENTATION:** Practical Flipper/Tanker host speed is 3.09375,
enemy projectile host speed is 5, and positive Tanker projectile lead is
preserved. The enemy-shot holdoff is 20 ticks from raw `$14`, with three active
enemy-shot slots. Cycle-2 palette ownership is reused through the existing
shared presentation/cycle resolver. These tuning and presentation mappings
remain project translations where no stronger arcade/ROM host mapping exists.

## Accepted production Level 35 (2026-12-05)

**LEVEL 35 MANUAL GAMEPLAY ACCEPTANCE — PASS:** Neal accepted normal Level 35
play and reports no new bugs or regressions. No additional manual gameplay run
is required solely for this closeout.

**PRODUCTION IDENTITY AND BOUNDARY:** Level 35 uses progression index 34,
effective gameplay parameter 35 (`$23`), Board 2, canonical Level 3 tube
presentation, shape row 2, and palette cycle 2. Level 34 progresses through
ExitZoom to Level 35 Approach and Playing. Direct startup supports
`--start-level 35` and `--level 35`; Level 35 progresses naturally to Level 36.

**SUPPLY AND COMPOSITION:** Ordinary original medium/default supply is 27.
The physical/project envelope is seven. There are no starting Spikes or
Spikers. Flippers are 0-5, Tankers 1-2, Pulsars 1-3, and Fuseballs 1-5.
Ordinary Flipper admission remains disabled. Variable availability-based
admission is retained rather than a fixed whole-wave species sequence.

**CARGO AND MOVEMENT:** Tankers own exactly two homogeneous typed cargo
identities: Flipper+Flipper or Fuseball+Fuseball. Pulsar cargo and mixed cargo
are excluded. The existing cargo ledger and lifecycle are reused. Level 35
Flippers use the shared `EightAdvanceTurn` / `$0B` program and rim handoff.

**TUNING AND PRESENTATION:** Practical Flipper/Tanker host speed is 3.09375,
enemy projectile host speed is 5, and positive Tanker projectile lead is
preserved. The enemy-shot holdoff is 20 ticks from raw `$14`, with three active
enemy-shot slots. Cycle-2 palette ownership and canonical repeated Shape 3
presentation are reused independently of tube shape.

## Accepted production Levels 36-38 (2026-12-05)

**MANUAL ACCEPTANCE — PASS:** Neal reports normal gameplay acceptance for
Levels 36, 37, and 38. Levels 1-38 are accepted production. Level 35 progresses
through ExitZoom to Level 36, Level 36 progresses to Level 37, and Level 37
progresses to Level 38. Level 38 is terminal and Level 39+ remains unsupported.

**PRODUCTION IDENTITY:** Levels 36, 37, and 38 use progression/effective
identities 35/36, 36/37, and 37/38 (`$24`, `$25`, `$26`). Canonical
presentation owners are Levels 4, 5, and 6 with shape rows 3, 4, and 5 and
Boards 3, 4, and 5. All three remain in cycle-2 palette ownership.

**SUPPLY AND COMPOSITION:** Ordinary original supply is 31 for each level, with
a physical/project envelope of seven. Maximum Flippers, Tankers, Spikers,
Pulsars, and Fuseballs are 3, 2, 0, 3, and 5. Spikers are ineligible. Each
applicable lane begins with a short Spike of host height 20, representing 5%
of the 400-unit maximum depth/Spike height. The existing no-Spiker lifecycle
means normal play has no Spiker-driven Spike growth.

**TYPED TANKER CARGO:** The shared typed cargo model supports homogeneous
Flipper, Pulsar, and Fuseball pairs. Each Tanker owns exactly two cargo
identities of one species. Owner, child ordinal, species, release, pending
activation, active representation, destruction, death/re-entry,
Super-Zapper/stillborn handling, all-rim completion, and terminal resolution
remain identity-preserving. Pulsar cargo uses existing Tanker release geometry
and existing Pulsar actors, counts unresolved cargo toward the Pulsar maximum,
and does not allocate a new ordinary Pulsar identity.

**EVIDENCE AND UNRESOLVED QUESTIONS:** Starting Spikes and no-Spiker behavior
are ARCADE-OBSERVED / SUPPLIED BY NEAL. ROM-backed data establishes effective
levels, supply and parameter rows, and the `[0x01, 0x01, 0x02, 0x03]` cargo
vector including Pulsar cargo. Repeated tube owners and Flipper movement
families are ACCEPTED REPEATED BEHAVIOR; seven-slot envelope, 3.09375 practical
Flipper/Tanker speed, enemy-projectile speed 5, positive Tanker lead, cycle-2
palette reuse, typed lifecycle, and host-height translation are PROJECT
TRANSLATIONS. Pulsar-cargo rarity remains UNKNOWN; no rarity, occupancy
hypothesis, or weighting rule is implemented. Exact final ROM species totals
and exact ROM minimum/maximum consumption remain non-blocking unresolved
fidelity questions.

## Accepted production Levels 39-43 (2026-12-06)

**MANUAL ACCEPTANCE — PASS:** Neal reports final Level 43 gameplay acceptance
after both Spiker corrections. Levels 39-42 and the rest of Level 43 had
already passed manual gameplay testing. Levels 1-43 are accepted production;
Level 43 is terminal and Level 44+ remains unsupported.

**CONFIGURATION:** Levels 39-43 use displayed/progression/effective identities
39/38/39 through 43/42/43, canonical presentation owners 7-11, and palette
cycle 2. Ordinary supply is 31 for Levels 39-40 and 35 for Levels 41-43.
Each uses the seven-slot physical/project envelope and the default 20-unit
starting Spikes. Maximum Tankers are 2 throughout; maximum Spikers are zero
for Levels 39-42 and one for Level 43. Maximum Pulsars are 3 on Level 39 and
5 on Levels 40-43; maximum Fuseballs are 5 on Level 39 and 3 on Levels 40-43.
Level 43's accepted configuration is MaximumTankers = 2, default Spikes,
MaximumSpikers = 1, MaximumPulsars = 5, and MaximumFuseballs = 3.

**ROM DATA AND TRANSLATIONS:** ROM-backed ordinary-supply and cargo-vector
data remain distinct from host mappings. Level 39's cargo vector is
`[0x01, 0x01, 0x03, 0x03]`; Levels 40-43 use
`[0x01, 0x01, 0x02, 0x03]`. Cargo identities are typed homogeneous pairs;
Pulsar-cargo rarity and exact final variable whole-wave species totals remain
UNKNOWN. The repeated canonical presentation, seven-slot envelope, default
Spike-height mapping, and practical host speeds remain project translations
or accepted repeated behavior, not literal ROM storage requirements.

**LEVEL 43 SPIKER — ARCADE-OBSERVED / SUPPLIED BY NEAL:** At most one Spiker
is present at a time. Once growth begins, it continues toward maximum height
unless a Blaster shot destroys the Spiker first; it does not voluntarily make
shorter growth attempts. After a surviving Spiker returns to the bottom, it
selects a new lane for its next climb rather than repeatedly cycling in the
same lane. The accepted C# translation tracks selected lanes for that Spiker
identity, avoids reusing a lane until all playable lanes have been selected,
then begins a new cycle. Spinner control is accepted as correct; the earlier
suspected reversal was withdrawn.

## Accepted production Levels 44-48 (2026-12-07)

**MANUAL ACCEPTANCE - PASS:** Neal reports final gameplay acceptance for
Levels 44, 45, 46, 47, and 48, with no new bugs and no regressions. Levels
1-48 are accepted production; Level 48 is terminal and Level 49+ remains
unsupported.

**CONFIGURATION:** Medium/default ordinary supply is 33, 34, 35, 36, and 37
for Levels 44-48; hard supply is 37, 38, 39, 41, and 42. Maximum Tankers are
2 on Level 44 and 3 on Levels 45-48. Maximum Flippers is 5, Maximum Pulsars
is 3, Maximum Fuseballs is 3, and Maximum Spikers is 1 on all five levels.

**EVIDENCE:** The ROM-backed supplies and species maxima establish the
configuration. MaximumPulsars = 3 and the faster Spiker host speed are settled
Neal decisions for this milestone. The `$D8 -> 1.5625f` mapping is a PROJECT
TRANSLATION. Level 43 retains its accepted `$D0 -> 1.5f` speed/path.

**SPIKER POLICY:** Levels 44-48 reuse the accepted Level 43 continuous-growth
and new-lane re-entry behavior while preserving Level 43's distinct existing
speed/path.

## Accepted production Levels 49-64 (2026-12-07)

**MANUAL ACCEPTANCE - PASS:** Neal manually tested all 16 Levels 49-64 and
reported no new bugs and no regressions. The combined milestone is accepted
production; Level 64 is terminal and Level 65+ is unsupported. The cycle-four
color scheme was manually accepted as matching perfectly. This acceptance does
not claim exhaustive per-level MAME comparison.

**CONFIGURATION - ROM-BACKED:** Medium/default ordinary supply is 31 through
46, increasing by one per displayed level from Level 49 through Level 64.
Hard supply is 35, 36, 37, 38, 39, 41, 42, 43, 44, 45, 46, 47, 48, 50, 51,
and 52 respectively. For every level, the investigated species maxima are
Tankers 3, Flippers 5, Pulsars 3, Fuseballs 3, and Spikers 1; minimum/admission
parameters are Tankers 1, Flippers 0, Pulsars 1, Fuseballs 1, and Spikers 1.
These minima are not fixed whole-wave totals, and the maxima do not imply that
all species caps coexist.

**COMPOSITION QUALIFICATION:** The investigation established the requested
supply and species parameters but did not prove fixed whole-wave composition
or every exceptional cargo/identity path. Production retains the typed cargo
selector, identity accounting, species caps, aggregate admission, and existing
safeguards. Exact whole-wave ROM composition equivalence is not claimed.

**SPIKER POLICY AND SPEED:** Levels 49-64 use raw speed `$D0` with the existing
`1.5f` C# PROJECT TRANSLATION. They reuse the accepted continuous-growth,
Blaster-destruction interruption, surviving return/new-lane, and lane-cycle
policies. Levels 44-48 retain `$D8 -> 1.5625f`; Level 43 remains unchanged.

**REPEATING SHAPES AND PRESENTATION:** Levels 49-64 reuse the complete
established 16-shape cycle, including corresponding first-cycle definitions,
shape identities, lane/player setup, spawn lanes, Flipper pivot metadata, and
below-rim Flipper programs. The accepted cycle-four roles are cyan tube, blue
lane highlight, green Flippers, magenta Pulsars, red Tankers, red score, cyan
level HUD, blue reserve lives, yellow Eggs, and white Pulsars while pulsing.
These colors are Neal-supplied screenshot evidence / PROJECT TRANSLATION, not
ROM-backed palette findings. Existing player/Blaster-shot and enemy-shot
colors are preserved.

**DEFERRED NON-BLOCKING FIDELITY FINE-TUNING:** Neal has not performed
exhaustive level-by-level MAME comparisons for Levels 49-64. Later detailed
comparison may identify minor per-level configuration tuning. This is
deferred work, not a current bug, regression, acceptance failure, or blocker.
Do not describe every individual parameter as manually arcade-verified.

## Starting-level selection and score presentation final closeout (2026-12-20)

**MANUAL ACCEPTANCE - PASS:** Neal completed manual testing of starting-level
selection, then-global F9/F10 controls, gameplay score presentation, leaderboard
alignment, and the `--StartingScore` diagnostic. No additional gameplay
acceptance is pending for this milestone.

**ROM-BACKED / PROJECT DECISION:** the ordinary Start path offers the exact
28 ROM-defined displayed levels `1, 3, 5, 7, 9, 11, 13, 15, 17, 20, 22, 24,
26, 28, 31, 33, 36, 40, 44, 47, 49, 52, 56, 60, 63, 65, 73, 81` with their
exact completion-bonus values. Four complete choices are visible at once.
Spinner navigation is clamped and scrolls the window; Fire confirms and starts
the selected production level. A selected-level bonus is added exactly once
after that starting level is successfully completed. These points increase the
score but do not award score-threshold bonus lives. They are not awarded for
death, Game Over, or direct-level startup.

**PROJECT DECISION / TEMPORARILY DISABLED:** the selector retains its
ten-second, fixed-update countdown implementation, but production countdown and
timeout presentation are hidden and disabled. Fire confirmation remains
required.

**ACCEPTED APPLICATION CONTROL:** The original acceptance used F9 pause/resume
and F10 screenshot capture. The 2026-12-27 accepted remapping supersedes those
keys with F5 and F6, respectively. Those controls
apply throughout all visible attract, selection, gameplay, Game Over, and
leaderboard presentations without changing their existing destinations or
capture behavior.

**PROJECT TRANSLATION / ACCEPTED PRESENTATION:** active gameplay score text is
right-anchored from actual rendered glyph bounds. The production `--ScoreSize`
multiplier default is `0.75`; the supported development diagnostic remains
available over `0.5` through `1.5`, and explicit values continue to override
the default. Leaderboard score rows use a common geometry-derived right edge
with enough separation for six digits.

**DEVELOPMENT-ONLY:** `--StartingScore` remains supported for direct diagnostic
startup from `0` through `999999` and composes with existing direct-level,
speed, invincibility, and score-size options. Normal startup is unchanged when
the option is omitted.

**ACCEPTED SCORE SEMANTICS:** normal gameplay score addition is not rolled over
or clamped at one million. The HUD renders scores above `999999`; the existing
leaderboard remains limited to `0` through `999999`, so a larger score does
not qualify. Configurable score-threshold bonus lives are documented in the
accepted closeout below.

## Bonus-life scoring, sound, and animation final closeout (2026-12-21)

**ARCADE-OBSERVED / ACCEPTED TIMING RELATIONSHIP:** Neal observed that earning a
score-threshold extra life must take effect before subsequent death processing,
so a player can earn a life and lose the Blaster on the following simulation
tick without entering Game Over.

**PROJECT DECISION / ACCEPTED CONFIGURATION:** `--BonusLives` supports `0`, `5000`,
`10000`, `15000`, and `20000`; the production default is `20000`. Zero disables
score-based extra lives. Every supported configuration remains eligible for the
leaderboard. These values and the default are project-selected configuration,
not claims about literal ROM table behavior.

**ACCEPTED SCORE SEMANTICS:** normal score additions synchronously award one life
for every newly crossed configured threshold, including multiple thresholds
crossed by one addition, and exact equality qualifies. Starting-level completion
bonus points increase the score without awarding threshold lives or
retroactively applying skipped thresholds; the threshold baseline advances to
the resulting score, so ordinary scoring resumes at the next strictly higher
threshold.

**PROJECT DECISION / ACCEPTED COMPLETION LIFE:** successful completion of a
selected starting level above Level 1 separately awards one life immediately
after the Blaster exits, exactly once. Selected Level 1 awards none. This reward
is independent of score thresholds and remains available with `--BonusLives 0`.

**DEVELOPMENT-ONLY / ACCEPTED STARTING DIAGNOSTIC:** `--StartingScore` initializes
the historical score baseline without retroactively awarding lives. Later
ordinary additions award only newly crossed thresholds.

**PROJECT TRANSLATION / ACCEPTED PRESENTATION AND RECORDING:** the leaderboard
uses the effective gameplay interval to display `NO BONUS LIVES` or `BONUS EVERY
<interval>` in the established cyan, size, centered position, and layout.
New recordings store the interval; older recordings without bonus-life metadata
load with score-based bonus lives disabled, while accepted attract demonstrations
remain on that legacy-compatible path. The existing HUD still draws at most 25
reserve-life symbols, but earned lives remain retained in the logical life count.

**ROM-BACKED / PROJECT TRANSLATION / ACCEPTED AUDIO:** qualifying threshold
awards emit one deterministic managed-POKEY bonus-life sound per scoring event,
even when one event crosses multiple thresholds. The separate completion life
emits the same event once. The ROM-informed register program, PCM output,
duration, and gain are preserved; the runtime has no dependency on
`sfx/bonus.wav`.

**ARCADE-OBSERVED / PROJECT TRANSLATION — ACCEPTED PRESENTATION:** a qualifying
threshold award runs a deterministic 68-tick, seven-color, per-lane tube
animation with approximately two-tick state holds. Tube geometry, player-lane
highlighting, gameplay, Super Zapper precedence, and ordinary progression
continue unchanged, and normal colors are restored at expiry. The separate
completion life does not trigger this animation.

**NEAL MANUAL ACCEPTANCE — PASS (2026-12-21):** Neal confirmed ordinary and
special life awards, the completion-bonus exclusion, synthesized sound,
tube-color presentation, expected gameplay, and no new bugs or regressions.

**DEFERRED AUDIO-FIDELITY WORK:** the bounded managed-POKEY implementation
remains preserved for bonus life and development experimentation. Further
Pulsar synthesis fidelity is deferred; normal Pulsar production playback is
the separately accepted MAME recording documented below.

## MAME Pulsar WAV and Blaster lane-change tick final closeout (2026-12-21)

**PROJECT DECISION / ACCEPTED PRODUCTION AUDIO:** normal Pulsar playback uses
the protected `sfx/MAME-Pulse.wav` recording. One global sound starts on each
legitimate safe-phase audio event while at least one Pulsar exists; multiple
Pulsars do not create additional voices or restart it. The recording plays
once, at its natural rate, without looping, time stretching, resynthesis,
or preparation. Existing cancellation stops it on destructive-phase entry,
loss of the final Pulsar, death, exit, wave replacement, and Game Over.

**PROJECT TRANSLATION / ACCEPTED ASSET LOADING:** `AudioAssetLoader` preserves
the MP3-compressed `data` payload inside the source RIFF/WAVE container and
submits that payload to Raylib's MP3 decoder. Ordinary PCM WAV assets retain
the normal Raylib loading path; the protected recording itself is unchanged.

**PROJECT TRANSLATION / ACCEPTED LANE AUDIO:** player-controlled movement now
emits `tick.wav` once for every actual Blaster lane transition, including
keyboard, spinner/controller, continuous movement, closed-tube wrap, exit,
approach, and visible recorded-input playback. The tick pool is bounded to
four Raylib voices and recycles safely under rapid movement. Input without
movement, blocked open-tube endpoints, placement, reconstruction, and internal
lane normalization remain silent.

**ROM-BACKED / ACCEPTED PRESERVATION:** the manually accepted deterministic
POKEY-informed bonus-life program remains unchanged. Retained Pulsar synthesis
and the `--modulation` and `--sound-duration` diagnostics are
development-only fallback/experimentation paths; they do not modify normal
MAME WAV playback. The Pulsar gameplay oscillator and all gameplay behavior
remain unchanged.

**VALIDATION:** the focused run passed 66 tests. The broader affected regression
run, which includes those 66, passed 322 tests with zero failed or skipped. The
fresh non-incremental Release build passed with zero warnings and errors, and
`git diff --check` passed.

**NEAL MANUAL ACCEPTANCE — PASS (2026-12-21):** Neal confirmed the MAME Pulsar
recording, Blaster lane-change ticks, expected gameplay, no new bugs, and no
regressions. The accepted recording's documented ending artifact is not a
closeout blocker.

## Production Pulsar timing correction final closeout (2026-12-20)

**ROM-BACKED:** the original Pulsar timing path for production Levels 33-99
combined a phase with an unrelated independent destructive countdown. That
translation was especially excessive at Levels 65-99. The corrected centralized
oscillator preserves the signed accumulator, initialization at `-1`, reversal
at positive `$0F` and negative `$C1`, and ROM destructive-state sign rule.

**PROJECT TRANSLATION:** the oscillator uses pulse beat `$04` for Levels 33-48,
`$06` for Levels 49-64, and `$08` for Levels 65-99. A fixed-point 175/384
ROM-pass increment translates the nominal 27.34375 Hz state-update cadence to
the deterministic 60 Hz C# simulation without cumulative drift. For Levels
65-99, nominal full-cycle, destructive, and safe durations are approximately
731.429 ms, 109.714 ms, and 621.714 ms, with a 15% destructive duty cycle.

**ACCEPTED / MANUALLY ACCEPTED:** Neal reports significantly improved Pulsar
timing and playable higher levels, including Levels 65+. The prior excess
difficulty is removed. Levels 17-32 retain their configured 120-update cycle
and 16-update destructive phase. Diagnostic Level 200 retains its 120/16
timing, audio preparation, overrides, synchronization, and death/reconstruction
behavior.

**UNMEASURED:** the elapsed-time conversion is nominal ROM-derived translation,
not a direct MAME or arcade measurement. Exact elapsed equivalence remains
unestablished because the original higher-level game is extremely difficult to
compare subjectively.

Focused correction validation passed 537 tests with no failures. The fresh
non-incremental Release build passed with zero warnings and errors, and
`git diff --check` passed. No unrelated gameplay was changed.

## Gameplay observation controls final closeout (2026-12-26)

**PROJECT DECISION / ACCEPTED DEVELOPMENT AND DIAGNOSTIC CONTROLS:** Up Arrow
increases and Down Arrow decreases interactive presentation speed by one
percentage point. Holding either key starts immediately, repeats after a
400 ms initial delay, and then repeats at 80 ms intervals. Runtime speed is
clamped to 25%-400% and the same controls apply to normal gameplay, the visible
adaptive Test Player, and recorded playback.

**PROJECT TRANSLATION / FIXED-STEP PRESERVATION:** speed changes only Raylib
presentation pacing. They do not change the fixed simulation tick, RNG
consumption, enemy behavior, adaptive decisions, recording format, or
deterministic simulation outcome.

**ACCEPTED DEVELOPMENT DIAGNOSTICS:** the far-left vector diagnostic area shows
the live `Lives: N` value above `Speed: N%`. Lives is read from the active game
state, including deaths, bonus lives, and configured starting lives. Complete
mixed-case text, colon, and percent glyphs are rendered by the shared vector
font. The existing in-game reserve-life presentation is unchanged.

**ACCEPTED PAUSED OBSERVATION:** F5 now pauses normal live gameplay and the visible
adaptive Test Player. Right Arrow advances one ordinary simulation tick and
leaves pause latched; holding Right repeats individual ticks. A live step does
not become normal Right movement, and each adaptive step executes the ordinary
controller decision. Recorded playback retains its existing pause, forward
step, grouped forward navigation, reverse step, Shift+Left five-frame reverse
navigation, completion, and reconstruction behavior. Live reverse stepping
remains intentionally deferred.

**MANUAL ACCEPTANCE: PASSED BY NEAL (2026-12-26).** The accepted milestone
requires no further gameplay or control changes. Three separately recorded
attract-mode post-game transition test failures remain unresolved and
non-blocking for this closeout; they are historical validation findings, not
passes and not part of this accepted control milestone.

## C# Fuseball rim-retreat collision-lifecycle correction final closeout (2026-12-30)

**ROOT CAUSE / PROJECT TRANSLATION:** A Fuseball rim/lane contact entered the
enemy's `KillingPlayer` lifecycle before the shared `KillPlayerFrom` path
decided whether the Blaster death was accepted. With the development-only
invincibility diagnostic enabled, the death was rejected after the Fuseball
had already committed to `KillingPlayer`, so it could no longer perform its
ordinary rim movement or retreat.

**ACCEPTED CORRECTION:** `BeginPlayerKill` now occurs only after
`KillPlayerFrom` accepts the fatal collision. Normal fatal contact retains the
existing death and reconstruction behavior. Invincible contact no longer traps
the Fuseball; the actor remains eligible for ordinary rim movement and retreat.
Existing Fuseball movement timing, Flipper rotation, geometry, presentation,
level data, scoring, identity, and reconstruction behavior were not changed.
This is a lifecycle-order correction, not new arcade behavior or timing
calibration.

**MANUAL ACCEPTANCE:** "I have manually verified that this has been fixed. It
now retreats with invincibility on and there is a collision with the blaster."
Neal's statement accepts the demonstrated correction. It does not claim manual
testing of every level.

**HISTORICAL AUTOMATED VALIDATION:** before correction, the focused
reproduction failed with `KillingPlayer` under invincibility. After correction,
24/24 focused Fuseball tests and 85/85 related regression tests passed; Debug
and fresh non-incremental Release solution builds passed; and `git diff --check`
passed. The bounded full Debug test run was **CANCELED / NOT A FULL-SUITE PASS**
after seven unrelated `BonusLifeTests`, `Level4CandidateTests`, and
`SimulationTests` failures followed by no progress for the self-stop window.

**FORMAL CLOSEOUT:** the C# correction and focused regression coverage are
accepted and frozen. No gameplay tuning, new investigation, or deferred
milestone work is included.

## C# Spiker projectile and lane-reentry correction final closeout (2026-12-30)

**SOURCE-DERIVED DEFECTS:** Spiker projectiles could move slower than or equal
to the firing Spiker because they inherited the shared configured projectile
rate. Eligible lower-level Spikers also restarted pending supply in their old
lane without making a fresh lane-selection call.

**ACCEPTED PROJECT TRANSLATION:** Spiker projectile speed preserves an already-
faster configured rate; otherwise it uses the firing Spiker's speed plus one
host unit per update. The numeric one-unit lead is a project translation, not
a measured arcade value or an exact timing claim. Both production firing and
the existing growth-retreat shot path use the rule. Projectile origin,
ownership, and legitimate persistence after the Spiker disappears are
preserved.

**ACCEPTED REENTRY CORRECTION:** affected lower-level Spiker reentry performs
one fresh random lane draw. The same lane remains a valid outcome. Existing
higher-level behavior, including the accepted lane-cycle policy, remains
unchanged. Spike growth and destruction, firing cadence, and unrelated
gameplay systems are preserved.

**MANUAL ACCEPTANCE:** "I am going to pass this. The core problem has been
resolved. Now all spiker shots travel faster than the spiker." Neal accepted
the correction overall. The lane-reentry correction passed automated
validation and is included in that acceptance; this does not claim Neal
manually verified every lane-reentry scenario.

**HISTORICAL AUTOMATED VALIDATION:** the defects were reproduced before
correction. Final focused correction tests passed 49/49, direct firing/reentry
tests passed 43/43, shared regressions passed 434/434, and Levels 30-38
comparisons passed 51/51. A fresh Debug solution build and `git diff --check`
passed. The complete solution suite was not run; two unrelated Level 4
Spike-exit floating-point failures from an earlier broader probe were
excluded and are not reported as passed.

**ACCEPTED NON-BLOCKING LIMITATION:** Neal still occasionally observes a
projectile near the bottom of a lane without a visibly firing actor. The
observation is rare, not materially disruptive, and not conclusively
explained. Existing projectiles can legitimately outlive their firing Spiker,
but that fact does not resolve every observed instance. No spawning or
ownership behavior is changed during closeout. Any future unattended
invincible recording investigation is optional and unscheduled.

**FORMAL CLOSEOUT:** the C# Spiker correction and focused regression coverage
are accepted and frozen. No rare-origin investigation or deferred gameplay
work is included.

## C# Game Time and Level Time combined closeout (2026-12-30)

**PROJECT FUNCTIONALITY — MANUAL ACCEPTANCE:** Neal manually accepted the C#
Game Time and Level Time diagnostics as perfect and authorized the combined
closeout. These timers are project instrumentation, not original Atari arcade
gameplay behavior.

Both values use deterministic 60 Hz simulation updates and invariant
completed-second `HH:MM:SS` formatting with non-wrapping hours. Game Time starts
at zero for a new game, continues across levels, deaths, reconstruction, and
transitions, stops at Game Over, and resets only for a new game. Level Time
starts at zero for each level, continues through ordinary play, death,
reconstruction, exit delay, and Blaster exit movement, counts the update that
completes exit, and stops at `CompleteSuccessfulExit`. It remains frozen during
the next-level approach and resets at the `UpdateLevelApproach` transition to
`Playing`.

Pause advances neither timer; `--speed` changes executed updates per
real-world second without changing their simulated-time interpretation.
Game Time is entirely green, Level Time is entirely blue, and both share a
measured time-value column in the far-left diagnostic area immediately below
Lives. Speed follows below both timer rows. The existing vector font is used,
and the main Atari gameplay HUD is unchanged.

Historical validation is recorded in the two 2026-12-30 implementation
reports. Game Time's full solution run timed out in unrelated adaptive
telemetry after 911 passing tests and is not a completed PASS. The focused and
regression runs recorded for both milestones passed. No production code was
changed during final closeout, and no further gameplay testing was requested.

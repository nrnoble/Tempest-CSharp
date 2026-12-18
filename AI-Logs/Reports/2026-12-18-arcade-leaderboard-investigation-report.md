# Arcade Leaderboard Investigation Report

## Executive summary

**Disposition:** READY FOR A BOUNDED CANDIDATE IMPLEMENTATION, with minor
presentation and partial-timeout details retained for manual acceptance.

The local Atari disassembly establishes one descending list of eight scores.
Qualification is evaluated after all players are dead, equal scores remain
behind existing entries, and a qualifying result is entered as three initials
using spinner motion and a button press. The score and initials are shifted
into the RAM list before entry finishes. The first three entries are stored in
EAROM with checksums; the lower five are initialized again from ROM defaults
when necessary. Invalid persistent blocks are zeroed and marked for
initialization.

The C# game already has reusable fixed-step Game Over phases, a vector font/HUD
glyph path, spinner/fire input, JSON persistence patterns, and
`ApplicationPaths`. A leaderboard milestone can remain outside the combat
simulation by loading one ranking service at the composition root, observing
the final Game Over transition, and rendering a separate screen model. No
gameplay, level, actor or firing timing changes are required.

The accepted C# celebration currently runs after every final one-player death.
That is a **PROJECT DECISION**, unlike the arcade qualification-only route.
The recommended first implementation preserves this accepted sequence unchanged
and lets qualification control initials entry and persistence after the
animation. Any later change to run the celebration only for qualifying scores
is a separate authorized Game Over behavior change.

## Starting state and authority

- Repository: `nrnoble/Tempest-CSharp`.
- Branch/upstream: `master` / `origin/master`.
- HEAD: `f782218a14170f94109bd0953c74c1834263960c`.
- Worktree before investigation: materially dirty, with tracked gameplay,
  documentation and test changes plus many pre-existing untracked files.
- Index: no staged changes observed.
- This investigation changed only the paired prompt/report records below.
- Accepted production checkpoint for this task: Levels 1-99; Level 99 terminal;
  Level 100+ unsupported.
- The task is read-only investigation. No commit or push was authorized.
- Primary evidence:
  `Reference/arcade/Tempest Rom Source code.md`.
- Existing accepted behavior:
  `TEMPEST-BEHAVIOR-SPEC.md` and
  `TEMPEST-DEVELOPMENT-NOTES.md`.

Incitti's local implementation was checked only for relevance and contains a
generic current-high-score update; it does not provide an authoritative
leaderboard flow. It is therefore **REFERENCE-DERIVED but not used to establish
this design**.

## A. Arcade leaderboard specification

### Ranking and representation

- **ROM-BACKED:** The list has eight entries. RAM defines
  `hs_score_8` through `hs_score_1` and `hs_initials_8` through
  `hs_initials_1`; each score and initials record has three bytes
  (`Tempest Rom Source code.md:413-429`).
- **ROM-BACKED:** The display reads eight records, three score bytes and three
  initials bytes per row, and emits the row in rank 1-to-8 order
  (`ae4e`/`ae64`-`aec7`; ROM source lines 6000-6046).
- **ROM-BACKED:** Three score bytes are rendered through the multi-digit
  decimal path, corresponding to a six-position BCD score presentation
  (`aeba`/`aebe`; ROM source lines 6031-6035). The existing C# HUD already
  uses six positions modulo 1,000,000.
- **ROM-BACKED:** Initials occupy three entries indexed through the A-to-space
  letter table (`aef8`-`af20`, ROM source lines 6078-6101).
- **ROM-BACKED:** There is one high-score list, not separate player, difficulty
  or level categories. The strings `RATE YOURSELF`, `NOVICE` and `EXPERT`
  belong to starting-level/rating selection, not alternate leaderboard tables
  (`selfrate_msgs`, ROM source lines 6276-6281).

### Qualification and insertion

- **ROM-BACKED:** The final-life path decrements lives in state `$06`. Once both
  players have no lives, it calls state `$08`; the game then enters the
  qualification path at state `$10` when the relevant game-mode flag is set,
  otherwise it skips to state `$14` (`c9b3`-`ca2e`, ROM source lines
  9196-9257).
- **ROM-BACKED:** State `$10` evaluates each completed player score and inserts
  it into the descending list before initials entry. The insertion routine
  carries displaced score and initials records downward until the list ends
  (`ac5e`-`ace8`, ROM source lines 5748-5821).
- **ROM-BACKED:** Equal scores do not displace the existing equal entry. The
  comparison explicitly takes the "already greater or equal" path. A new
  equal-to-rank-N score can only enter below that existing score if it beats a
  lower rank. A score at or below rank 8 does not qualify (`ac80`-`ac9b`).
- **ROM-BACKED:** Qualification rank is derived as a value from zero through
  eight for each player; values zero through seven select ranks 1 through 8,
  while eight does not enter initials (`ad37`-`ad6b`, ROM source lines
  5847-5883).
- **C# integration fact:** the project is currently one-player, so the
  two-player iteration needs only one candidate path in this milestone.

### Initials entry

- **ROM-BACKED:** Entry is three characters. State `$12` starts a 3-position
  counter and enters state `$24` (the high-score explosion) before initials
  entry is processed after the effect (`ad4a`-`ad67`, ROM source lines
  5869-5880).
- **ROM-BACKED:** Character values are constrained to 0-26, described by the
  disassembly as A through space. Spinner direction increments or decrements,
  with wrap at both ends (`ad82`-`ad9c`, `track_spinner`; ROM source lines
  5885-5945).
- **ROM-BACKED:** The display instructs `SPIN KNOB TO CHANGE` and
  `PRESS FIRE TO SELECT`. The control mask uses bits `$18`, corresponding to
  fire/zap input; implementation should confirm on the project's existing
  fire-button edge and leave a zap-button alias only if desired as an explicit
  compatibility mapping (`ad9f`-`adad`, ROM source lines 5914-5919; bit
  definitions around ROM source lines 2159-2168).
- **ROM-BACKED:** Each accepted button press advances to the next character.
  There is no backspace, previous-character, or correction state
  (`adad`-`adca`, ROM source lines 5920-5938).
- **ROM-BACKED:** `hs_timer` starts at `$60`. It decrements whenever
  `timectr & $1f == 0`, so the nominal timeout is 96 x 32 update events
  (about 51.2 seconds at 60 Hz). Timeout changes directly to state `$14`
  (`ad72`-`ad81`, ROM source lines 5888-5894).
- **ROM-BACKED:** The score/initials record has already been shifted into the
  live RAM table before entry starts. Timeout does not roll it back and does
  not invoke the completion write at `ddf7`; the exact visible initials left
  in a partial entry remain a **materially narrow UNCERTAINTY**. C# should not
  claim permanent persistence on timeout.
- **ROM-BACKED:** After the third confirmation, top-three entries request an
  EAROM write for initials and scores; lower ranks are only RAM updates
  (`adb5`-`adbe`, ROM source lines 5924-5928; `ddf7`, ROM source lines
  11523-11531).

### Persistence and defaults

- **ROM-BACKED:** EAROM stores three blocks: top-three initials at offsets
  `0-9`, top-three scores at `10-21`, and switched-on-time data at `22-34`
  (`dddd`-`dde7`, ROM source lines 11505-11513).
- **ROM-BACKED:** Only ranks 1-3 are persistent. RAM ranks 4-8 are initialized
  from the default initials and score data; the initializer can initialize the
  lower five alone or all eight according to `hs_initflag`
  (`aba3`-`abff`, ROM source lines 5674-5717).
- **ROM-BACKED:** The factory initials table contains eight three-byte records,
  annotated from `BEH` through `EJD` in RAM order, and comments that the bytes
  are reversed compared with display order (`ac08`-`ac1d`, ROM source lines
  5719-5728). Exact intended display strings should be verified in a small
  focused translation test rather than assumed from annotation order.
- **ROM-BACKED:** Factory score initialization writes `$01` into every byte of
  the selected score records (`abe1`-`abe7`, ROM source lines 5703-5708).
  The exact human-readable factory list is not stated in the comments and is
  an implementation translation detail to verify.
- **ROM-BACKED:** EAROM operations read/write one byte at a time and append a
  checksum. A final mismatch zeros the affected RAM block and raises the
  corresponding initialization flag (`de79`-`dee3`, ROM source lines
  11581-11636).
- **ROM-BACKED:** Changes to initial-lives/points-per-life or difficulty
  settings mark the list for initialization (`check_settings`, ROM source
  lines 5729-5741). A modern C# recreation should preserve the visible
  reset/default behavior without inventing EAROM hardware.

### Presentation and transitions

- **ROM-BACKED:** Titles and prompts include `HIGH SCORES`,
  `ENTER YOUR INITIALS`, `SPIN KNOB TO CHANGE`, `PRESS FIRE TO SELECT`,
  `PLAYER`, and `RANKING FROM 1 TO` (`d030`-`d045`, ROM source lines
  10135-10143).
- **ROM-BACKED:** The high-score renderer draws a title, then rank, three
  initials and score for eight rows. The active qualification row changes from
  palette index 7 to index 0; ordinary rows use 7 (`ae4e`-`aec7`, ROM source
  lines 6000-6046).
- **ROM-BACKED:** Message metadata supplies signed Y coordinates and palette
  indices. Examples: `HIGH SCORES` uses index 3 and Y +56; initials prompt uses
  index 3 and Y -80; spinner prompt uses index 4 and Y 0; fire prompt uses index
  1 and Y -10 (`d121`-`d132`, ROM source lines 10262-10277). These are ROM
  coordinate/palette facts, not accepted modern RGB or spacing choices.
- **ROM-BACKED:** State `$24` drains its active records, then hands off to
  initials state `$12` (`a643`-`a658`, ROM source lines 4973-5001). The
  completion path later goes to state `$14`, followed by a delayed return to
  state `$1a`.
- **PROJECT DECISION / ARCADE OBSERVATION:** Existing C# Game Over acceptance
  deliberately uses a 120-tick `GAME OVER`, then the isolated vector
  celebration, then terminal Game Over. The project has already accepted the
  visuals as `GOOD ENOUGH FOR NOW`; do not reopen their geometry, duration or
  density in this milestone.

## B. Current C# integration points

### Score and final-life lifecycle

- `src/Tempest.Game/Systems/ScoreSystem.cs`: integer score, addition and reset.
- `src/Tempest.Game/TempestGame.cs:BeginGameOverPresentation`,
  `UpdateGameOverPresentation` and `UpdateGameOverAnimation`: accepted final
  death to terminal Game Over sequence.
- `LevelState.GameOverPresentation`, `GameOverAnimation` and `GameOver` in
  `src/Tempest.Game/Levels/LevelState.cs` are existing gates. Combat, score and
  wave progression are frozen in these states.
- Restart remains accepted only in terminal `GameOver` or `Complete`.

### Input and process control

- `src/Tempest.Game/Systems/InputSystem.cs:ReadPlayer` already acquires mouse
  spinner delta, left/right controls, controller axis, fire-down and zap press.
- `InputSystem.ReadQuitReason` and `RestartPressed` are existing process-level
  edges.
- Initials entry needs a fire **press edge**, not the held-fire state consumed
  by `PlayerInput`. Add a small leaderboard input record and a focused read
  method rather than overloading gameplay recordings.

### Rendering

- `src/Tempest.Game/Rendering/AtariHudVector.cs` already owns Atari score digit
  geometry and supports three-position text, but the HUD's high score and
  initials are currently fixed to `38930` and `AAA`.
- `VectorFont` supports the uppercase labels used by the Game Over path but has
  a limited glyph subset. A leaderboard renderer can use `AtariHudVector`
  glyph output for digits/letters supported by the HUD and only extend the
  alphabet needed by initials/labels.
- `src/Tempest.Game/Rendering/VectorRenderer.cs` already switches to an
  isolated black screen for `GameOverAnimation`; leaderboard rendering should
  use a separate screen branch, not be inserted into combat draw passes.

### Persistence

- `src/Tempest.Game/ApplicationPaths.cs` already defines the development
  `UserData` root and path resolution.
- `GameplayRecordingFile` demonstrates versioned JSON, strict deserialization,
  schema validation and flushed temporary-file atomic replacement.
- There is no settings or leaderboard repository to extend. A dedicated
  versioned `LeaderboardStore` is clearer than coupling leaderboard data to
  gameplay recordings.

## C. Recommended bounded implementation design

### Domain model

Add a small `Leaderboard` subsystem under `src/Tempest.Game/Leaderboard/`:

- `LeaderboardEntry(int Score, string Initials)` with validated six-digit
  score domain and exactly three A-Z/space initials.
- `Leaderboard` containing exactly eight immutable entries and:
  - `GetQualificationRank(score)`;
  - stable insertion below equal existing scores;
  - top-entry lookup;
  - factory/default construction.
- `InitialsEntrySession` containing a working list, insertion rank, current
  character index, three characters, timeout, and explicit completion state.

Keep the ranking algorithm pure and independent of `TempestGame`, Raylib and
filesystem I/O.

### Persistence

- Add `ApplicationPaths.LeaderboardFilePath`, under
  `UserData\\Leaderboard\\leaderboard.json` or a single
  `UserData\\leaderboard.json` (choose one path and make it test-injectable).
- Add `JsonLeaderboardStore` with:
  - versioned document;
  - exactly eight ordered entries;
  - score/initials validation;
  - atomic temporary-file + move replacement;
  - no silent broad exception handling.
- Missing file means ROM-like factory initialization and a logged notice.
- Malformed or invalid file means factory fallback plus an explicit warning;
  do not overwrite it silently during load. The next successful completed
  entry may replace it atomically.
- Save only after all three initials are confirmed and only when the resulting
  top-three block changed. Persist those three records and rebuild ranks 4-8
  from factory defaults on load. This reproduces the user-visible EAROM
  boundary with maintainable JSON rather than the original hardware.

### Post-game controller and Game Over compatibility

Use a composition-root coordinator, not persistence code inside the simulation:

1. Detect the first entry into `GameOverPresentation` and snapshot the score
   plus qualification rank.
2. Continue the accepted 120-tick text and unconditional celebration unchanged.
3. When `TempestGame` reaches terminal `GameOver`, hand input to the
   `LeaderboardPostGameController`.
4. If qualified, show initials entry; on confirmation, save and show the high
   score screen. If timed out, retain only the provisional volatile rule chosen
   by the implementation and do not claim a durable save.
5. If not qualified, show the leaderboard without initials entry.
6. Preserve the existing explicit restart only after the leaderboard step is
   complete.

This is the key compatibility decision: qualification does **not** remove or
change the currently accepted unconditional celebration in the first
milestone. It only controls initials entry and persistence.

### Initials input

Introduce `LeaderboardInput` with:

- finite spinner delta;
- a confirm press edge;
- optional explicit restart/advance edge for post-entry navigation.

Acquire spinner movement from the existing mouse/controller path and confirm
from a new press-edge helper for the existing fire control. Do not add
backtracking, alphabet shortcuts, alphanumeric chars or an unsupported
text-entry mode. Record/playback may ignore leaderboard controls unless the
milestone explicitly extends recording.

### Rendering

Add `LeaderboardVectorRenderer` with callback-based methods so it can be
headlessly tested:

- `DrawLeaderboard(entries, highlightedRank)`;
- `DrawInitialsEntry(player, rank, score, initials, cursor)`.

Reuse `AtariHudVector` glyph geometry, palette-role resolution and the
screen camera/viewport, but do not require a `TempestGame` or `CurrentLevel`.
The first milestone may use the modern accepted white/red/green palette
mapping; ROM color indices establish roles, not final RGB.

The in-game HUD should read the top entry through an injected read-only
leaderboard snapshot rather than its current fixed `38930`/`AAA`.

### Future attract mode

The minimal required seam is that leaderboard entries and rendering are
independent of an active `TempestGame`. `Program` should choose between a
gameplay presentation and a `LeaderboardScreen`/front-end presentation. A later
attract scheduler can display the same renderer with a leaderboard snapshot
without constructing or advancing combat. No title screen, demo player,
scheduler or adaptive behavior belongs in this milestone.

## D. Validation required for the next milestone

Focused tests should cover:

- stable descending insertion and equal-score ordering;
- qualification at ranks 1-8 and rejection below rank 8;
- all eight rows rendered, including initials and six-position score;
- three-character spinner wrap and no backtracking;
- fire press edge consumed once per update;
- 3072-update nominal timeout and explicit partial-entry behavior;
- top rank used by the gameplay HUD;
- missing, malformed, wrong-version, invalid score and invalid-character JSON;
- atomic save and process-restart round trip;
- persistence after completed initials and no persistence on timeout;
- accepted Game Over text/effect sequence unchanged for qualifying and
  non-qualifying scores;
- restart/recording behavior preserved outside the new post-game step.

Then run the applicable focused contracts, broader regression tests, fresh
non-incremental Release build and `git diff --check`. This investigation does
not itself establish automated PASS results.

Manual acceptance must separately compare:

- title, row order, spacing and score/initials legibility;
- qualifying-row color;
- spinner responsiveness;
- cursor/selected-character clarity;
- timeout feel and accepted partial-entry policy;
- transition from the accepted celebration into initials/leaderboard display;
- restart behavior after the leaderboard screen.

## E. Material unresolved questions

1. **Factory display strings:** the raw/default initials table is established,
   but the exact displayed decoding order should be pinned by a focused ROM
   translation test.
2. **Partial timeout initials:** ROM RAM mutation is established, but the
   user-visible partial/default characters at timeout should be confirmed or
   made an explicit PROJECT DECISION before candidate acceptance.
3. **Exact visual calibration:** row spacing, selected-letter indicator,
   screen timing, real RGB colors and geometry remain presentation details for
   Neal's direct arcade comparison.
4. **Persistence translation:** JSON should preserve only the ROM-backed top
   three, while ranks 4-8 return to factory defaults on process restart.
   Neal should accept this JSON/EAROM mapping as a PROJECT TRANSLATION during
   the implementation milestone.
5. **Input alias:** the disassembly masks both fire/zap bits, while screen text
   says fire. The first implementation should use fire as canonical and defer
   any zap alias to explicit acceptance.

No MAME, screenshot, or video work is required to begin implementation.

## F. Recommended next milestone

Implement the leaderboard as one bounded candidate milestone:

- Add the pure ranking/default model and JSON store.
- Add initials-entry state and input edge mapping.
- Add an independent vector leaderboard renderer.
- Add a post-game coordinator that observes the existing final-death sequence
  and preserves its accepted celebration unchanged.
- Replace the fixed HUD `38930`/`AAA` with the top stored entry.
- Add focused model, storage, rendering, input and Game Over integration tests.

Explicit exclusions: no title screen, no attract scheduler, no automated demo,
no Test Player work, no change to the accepted celebration, no gameplay/enemy/
firing timing changes, no MAME investigation, and no recording-format
expansion.

Stop the candidate at automated validation and provide Neal a task-appropriate
manual command. Do not update durable accepted-behavior documentation until Neal
accepts the leaderboard.

## Validation and Git disposition

- Automated validation: **not run**; not required for this read-only scope.
- Interactive/MAME/playback validation: **not performed**, per task restriction.
- Production and test files changed: none.
- AI log files created:
  - `AI-Logs/Prompts/2026-12-18-arcade-leaderboard-investigation-prompt.md`
  - `AI-Logs/Reports/2026-12-18-arcade-leaderboard-investigation-report.md`
- Staging/commit/push: none.
- Manual leaderboard acceptance: **PENDING**.

TEMPEST-END-ARCADE-LEADERBOARD-INVESTIGATION

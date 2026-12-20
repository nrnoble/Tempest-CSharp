# Tempest C#: Atari Starting-Level Selection and Completion Bonus Investigation

## Executive Summary

**ROM investigation: COMPLETE, with one hardware-clock detail inferred rather
than conclusively timed from the disassembly.**

- The ROM defines 28 predefined choices, displayed as Levels
  1, 3, 5, 7, 9, 11, 13, 15, 17, 20, 22, 24, 26, 28, 31, 33, 36, 40, 44, 47,
  49, 52, 56, 60, 63, 65, 73, and 81.
- The choice values and bonuses are table-driven; the bonuses are not
  recalculated from a formula.
- The original availability cap is conditional on prior progress, the Rating
  setting/high score, and coinage. A Free Play-compatible configuration exposes
  all 28 choices. The required C# policy is a **PROJECT DECISION**:
  always expose all 28, with no unlock or prior-progress test.
- Selection uses a clamped index, no wrap. Five choices are shown at once. The
  window scrolls one choice when selection moves beyond either end; the
  highlight moves inside the window and remains on the boundary while that
  end scrolls.
- Selection begins at Level 1 and a BCD `10` countdown. Spinner movement does
  not reset the timer. Fire (or timeout) commits the selected table index.
- A nonzero pending choice is retained through deaths and re-entry. Successful
  exit from that starting level loads its BCD bonus into the normal `inc_score`
  path. The pending choice is cleared during the next-level zoom-in, preventing
  a repeat award. A Game Over before successful completion never enters the
  bonus-award path.
- The smallest future C# design is a front-end `StartingLevelSelection` phase
  in `AttractFlowCoordinator`, plus a one-shot completion-bonus option carried
  by the newly created `TempestGame`.

## Starting State and Scope

- Task class: focused, read-only ROM investigation.
- Current checkpoint: Levels 1-99 accepted; Level 99 terminal; Level 100+
  unsupported.
- Branch: `master`; HEAD `3f2ba8f2121339bc0fd12c3ddf0f234a35e8e4e0`,
  `Record attract closeout verification`.
- Upstream: `origin/master`.
- The repository was already materially dirty in production, tests, durable
  documents, and many untracked AI/MAME investigation files. No pre-existing
  work was changed.
- No production/test edit, MAME use, gameplay launch, validation run, recording
  access, commit, or push occurred.
- The task's single completion token was valid and complete.

## A. Complete Starting-Level Table

The ROM stores internal zero-based level numbers at `startlevtbl` and indexes
the matching BCD bonus table by the same selection index. Displayed level is
the internal level plus one.

Bonus bytes are two BCD bytes in `$2A/$2B`, with the omitted low BCD byte
stored as zero by `ld_startbonus`. Thus table word `0060` represents 6,000.

| Choice | Internal raw | Displayed level | BCD bonus | Decimal bonus |
|---:|---:|---:|---:|---:|
| 0 | 00 | 1 | 0000 | 0 |
| 1 | 02 | 3 | 0060 | 6,000 |
| 2 | 04 | 5 | 0160 | 16,000 |
| 3 | 06 | 7 | 0320 | 32,000 |
| 4 | 08 | 9 | 0540 | 54,000 |
| 5 | 0A | 11 | 0740 | 74,000 |
| 6 | 0C | 13 | 0940 | 94,000 |
| 7 | 0E | 15 | 1140 | 114,000 |
| 8 | 10 | 17 | 1340 | 134,000 |
| 9 | 13 | 20 | 1520 | 152,000 |
| 10 | 15 | 22 | 1700 | 170,000 |
| 11 | 17 | 24 | 1880 | 188,000 |
| 12 | 19 | 26 | 2080 | 208,000 |
| 13 | 1B | 28 | 2260 | 226,000 |
| 14 | 1E | 31 | 2480 | 248,000 |
| 15 | 20 | 33 | 2660 | 266,000 |
| 16 | 23 | 36 | 3000 | 300,000 |
| 17 | 27 | 40 | 3400 | 340,000 |
| 18 | 2B | 44 | 3820 | 382,000 |
| 19 | 2E | 47 | 4150 | 415,000 |
| 20 | 30 | 49 | 4390 | 439,000 |
| 21 | 33 | 52 | 4720 | 472,000 |
| 22 | 37 | 56 | 5310 | 531,000 |
| 23 | 3B | 60 | 5810 | 581,000 |
| 24 | 3E | 63 | 6240 | 624,000 |
| 25 | 40 | 65 | 6560 | 656,000 |
| 26 | 48 | 73 | 7660 | 766,000 |
| 27 | 50 | 81 | 8980 | 898,000 |

ROM evidence:

- `Reference/arcade/Tempest Rom Source code.md`
- `ld_startbonus`: `$91B5-$91C5`
- `start_bonus`: `$91C6-$91FC`
- `startlevtbl`: `$91FE-$921A`
- screen consumers: `$B002-$B03F`

**ROM-BACKED:** all values are table-defined. No calculation formula is present.
The sparse level schedule and bonus schedule should be represented as a typed
immutable pair table, not invented from the first five screenshot values.

### Original availability policy

At `$90C4-$90FC`, the ROM determines the cap:

1. It finds the largest predefined level no greater than `$0126`, described
   in the disassembly as the prior game's maximum completed level.
2. With the Rating bit clear, the cap starts at choice 4, giving Levels 1, 3, 5,
   7, and 9.
3. With Rating tied to high score, the cap starts at choice 4 and rises once
   for each top-score threshold at BCD `$30`, `$50`, and `$70`.
4. The resulting choice is capped against the prior-progress choice.
5. The coinage/bonus-coin combination producing `$40` forces the cap to choice
   27, exposing all choices. The disassembly identifies this as the Free
   Play-compatible configuration.

**Conflict handled:** original ROM availability is conditional.
The future C# requirement intentionally does not reproduce unlocking:
all 28 choices are always available (**PROJECT DECISION**).

## B. Selection-Screen Behavior

### Entry, initial state, and countdown

New-game initialization at `$9125-$9146`:

- clears `player_seg` (the selection index) to zero;
- initializes the left and right window variables to 0 and 4;
- sets `hs_timer` to `$14`;
- sets game state `$16`;
- sets `$04` to BCD `$10`, displayed as 10.

`state_16` (`$9149-$91B3`):

- decrements `hs_timer`;
- when it underflows, subtracts one in decimal mode from the BCD countdown;
- reloads `hs_timer` with `$14` (20 decimal state invocations);
- at countdown 3, calls a sound routine;
- detects the negative result after zero and synthesizes the Fire edge bit;
- calls the screen's spinner routine every state update;
- confirms on either a new Fire/Zap-class edge during the normal portion or
  the synthesized timeout edge.

Spinner movement never resets `$04` or `hs_timer`.

**ROM-BACKED:** the logical display sequence is `10, 9, ..., 1, 0`, followed by
automatic confirmation. The ROM uses 20 state invocations per displayed-second
decrement. The external NMI/IRQ-to-wall-clock rate is not fully established by
the local disassembly alone; the intended ten-second behavior is independently
confirmed by the task.

### Fire edge

The NMI handler creates debounced `zap_fire_new` edges (`$D73B-$D761`).
Selection checks these new-edge bits and clears them at `$916E-$91B2`.
This is not held-state polling.

### Spinner and boundaries

`$B0AB-$B0C5` calls `track_spinner`, then clamps the result:

- below zero becomes 0;
- at/above `$0127` becomes the current maximum;
- the selected index is stored in `player_seg`.

The ROM is therefore **clamped, without wrap**. The shared `track_spinner`
routine (`$ADCE-$ADE9`) consumes and clears accumulated spinner movement and
returns the prior selection unchanged or shifted one choice in the direction
of the sign.

### Five-choice scroll and highlight

The screen routine beginning at `$AF81`:

- draws eight fixed messages from `selfrate_msgs`, including RATE YOURSELF,
  SPIN KNOB TO CHANGE, PRESS FIRE TO SELECT, NOVICE, EXPERT, LEVEL, HOLE,
  and BONUS;
- uses five fixed X offsets at `$B096-$B09A`;
- renders five entries indexed by the inclusive window variables `$7B..$7C`;
- uses `$B004/$B00D` to display level and `$B025-$B027` for bonus;
- calls `$C4E1` for each tube illustration;
- draws the rectangular highlight from the four relative vector moves at
  `$B0A3-$B0A9`;
- positions that outline according to the selected index minus the left
  window edge at `$B060-$B075`.

When selection exceeds the right end, both window indices increment. When
selection precedes the left end, both decrement. The five choices therefore
scroll one at a time. The selected item moves across the window until it
reaches an edge, after which it stays on that edge while the contents shift.
NOVICE and EXPERT are fixed messages; they do not travel with the window.

### Tube illustrations

Each displayed row passes its internal level into `$C4E1`. That routine calls
`get_tube_no` (`$C2E8-$C30C`), selects the current tube record through
`lev_remap`, uses the normal `lev_x`/`lev_y` geometry at reduced scale, and
applies the tube's current color.

**ROM-BACKED:** the choice illustration is the normal shape selected for that
displayed level, rendered as a screen object rather than a separately stored
thumbnail. A future C# renderer should reuse canonical `LevelDefinition`
geometry and the established tube/palette mapping, not add sprite assets.

### Confirmation and gameplay transition

At `$917E-$91AB`, confirmation:

1. reads `player_seg`;
2. stores that choice in `p1_startchoice`/`p2_startchoice`;
3. maps it through `startlevtbl` into `p1_level`;
4. sets the gameplay palette/current level;
5. initializes enemies and Spikes;
6. resets the score's SuperZapper-related state;
7. changes to new-level-entry state `$02`;
8. clears the accumulated spinner delta.

The selected level is committed before the gameplay state begins.

## C. Completion Bonus Lifecycle

### Award trigger

Level completion first enters zoom/exiting behavior (`$A5CB-$A617`).
After successful exit travel reaches the threshold at `$97F8-$9833`, the ROM
sets state `$0E`. `state_0e` (`$C98E-$C9AC`) then:

1. increments the player's internal level (unless already at the terminal
   maximum);
2. sets new-level zoom-in state `$18`;
3. reads `p1_startchoice`;
4. if nonzero, loads that selection's BCD start bonus;
5. calls `inc_score` with `X=$FF`, which takes the loaded `$29/$2A/$2B`
   three-byte path and adds it to the existing player score;
6. triggers the normal associated bonus sound/event path.

Thus the award occurs only after successful exit travel has completed, not on
wave-clear detection and not at initial level startup.

**ROM-BACKED:** bonus is additive and uses the normal score increment routine.
For the task example, 1,000 + 54,000 remains 55,000.

### Duplicate prevention

The next-level entry zoom (`state_18`, `$904D-$90BC`) clears
`p1_startchoice` when the zoom reaches its endpoint. Later level completions
see zero and skip the bonus path. A session-local one-shot latch in C# should
represent the same semantic result.

### Death and Game Over

The player-death path (`state_06`, `$C9B0-$C9F0`) decrements a life, switches
players if necessary, and re-enters play. It does not clear the pending start
choice.

Final Game Over goes through `state_08` (`$C9F1-$CA17`) to update prior
completion/progression information. It does not call `state_0e`'s bonus path,
so a player who exhausts lives before successful exit receives no selected-level
bonus.

Initial life allocation remains governed by the normal `init_lives` DIP
configuration (`$C91D-$C92E`). There is no separate selection-screen life
allocation. The disassembly includes a special random/one-life branch at
`$9187-$9197` for the non-player `$05` case, but the normal selected-start path
retains configured lives.

### Extra-life interaction

`inc_score` (`$CA6C-$CAEF`) checks configured `bonus_life_each` thresholds and
can add a life after the addition, capped by the ROM's life limit and using the
normal bonus-life sound/event path.

Current C# has `ScoreSystem.Add` plus a dormant `AudioEvent.BonusLife`, but no
score-threshold extra-life policy. A bonus-specific life award must not be
added. A future implementation should:

- route the completion bonus through the same C# score-add path as ordinary
  score awards;
- preserve current C# life behavior unless the implementation milestone is
  explicitly expanded to introduce the existing missing global score-life
  policy.

**Material compatibility boundary:** ROM bonus addition can grant an extra
life, while current C# score awards do not. This is a broader, frozen gameplay
policy question, not a reason to invent a completion-bonus-only exception.

## D. Current C# Integration

The existing accepted flow is:

`AttractDemo/Leaderboard/Title -> Start -> PlayerGame`.

Relevant C# components:

- `AttractFlowCoordinator`
  - Start interrupts every attract presentation.
  - It calls a `Func<TempestGame>` and enters `PlayerGame`.
  - Post-game restart creates another fresh player game through that factory.
- `ApplicationFlowPhase` / `ApplicationPresentation`
  - currently Black, AttractDemo, AttractLeaderboard, AttractTitle,
    PlayerGame, and PlayerPostGame.
- `InputSystem`
  - `ReadPlayer` supplies continuous mouse spinner delta, keys, controller,
    and held Fire.
  - `ReadLeaderboard` already converts spinner movement to a signed direction
    and uses the reusable press-edge `PressEdge`.
  - Fire's edge helper requires release/reset protection, appropriate for
    selector confirmation.
- `Program`
  - already centralizes `CreateConfiguredPlayerGame`.
  - `ApplicationStartupPolicy` keeps specialized/headless/playback/recording
    modes outside attract mode.
  - an ordinary `--level N` launch currently enters attract mode, then applies
    that configured direct-start level after Start.
- `TempestGame`
  - starts directly at the selected production `LevelConfiguration`;
  - preserves natural progression;
  - `CompleteSuccessfulExit` is the correct production lifecycle seam for
    the one-shot bonus;
  - death reconstruction retains session state;
  - Game Over never calls successful-exit completion.
- `ScoreSystem`
  - existing `Add` is the correct additive score primitive.
  - `CalculateLevelBonus` is unrelated ordinary level/cycle logic and should
    not be repurposed for this ROM selection table.
- Rendering
  - `VectorFont`, `AtariHudVector`, and attract vector renderers provide the
    existing host-coordinate line-rendering path.
  - production `LevelDefinition` and `RomTubeMappingCatalog` provide canonical
    geometry for tube illustrations.

## E. Recommended Bounded C# Implementation Milestone

### 1. Selection data and controller

Add:

- immutable `StartingLevelChoice` records containing `DisplayedLevel` and
  `CompletionBonus`;
- `StartingLevelCatalog` with all 28 ROM pairs;
- `StartingLevelSelectionSession` containing selected index, visible start
  index, 10-second fixed tick count, and `IsConfirmed`.

Behavior:

- selection starts at choice 0;
- direction clamps at 0 and 27, without wrap;
- visible window is exactly five;
- when selection crosses an end, shift the window one entry;
- spinner movement does not reset the countdown;
- Fire edge or timeout confirms;
- selection survives confirmation into game construction.

Keep the timer in the simulation/controller, not the renderer.

### 2. Attract front-end phase

Add `StartingLevelSelection` to `ApplicationFlowPhase` and
`ApplicationPresentation`.

New normal flow:

`Attract -> Start -> StartingLevelSelection -> PlayerGame`

Start logic:

- no explicit `--level`: enter the selection phase;
- explicit `--level N`: bypass the selection phase and preserve the currently
  configured level after the existing Start interruption;
- specialized, headless, recording, playback, and diagnostic execution remain
  outside this feature.

On Fire/timeout, construct a fresh `TempestGame` with:

- the selected production level;
- the existing requested lives/random/rim-speed and normal settings;
- a one-shot start-level bonus option derived only from that selection.

Do not modify the attract demonstration, leaderboard, title, or post-game
flows.

### 3. Input

Add or reuse a selector input record:

`SpinnerDirection`, `ConfirmPressed`.

`ReadLeaderboard` has the exact basic input shape needed, but the selector
should expose a dedicated `ReadStartingLevelSelection` path or a shared named
menu-input helper so leaderboard behavior is not coupled to the new phase.
Use `PressEdge` and reset it when entering/leaving the phase.

### 4. Rendering

Add a `StartingLevelSelectionVectorRenderer` with:

- fixed PLAYER 1, RATE YOURSELF, NOVICE, EXPERT, instructions, column labels,
  and copyright text;
- five vector tube thumbnails from production level geometry;
- displayed level and formatted bonus;
- one selection rectangle;
- TIME/countdown text.

Rendering should consume a pure screen model/session. Reuse existing line,
font, host viewport, and canonical tube geometry paths. Do not pixel-reconstruct
the ROM during the first milestone; manual placement acceptance remains a
separate perceptual criterion.

### 5. Score integration

Introduce an optional one-shot `StartingLevelBonus` state in `TempestGame`:

- selected displayed level;
- bonus value;
- awarded latch.

At `CompleteSuccessfulExit`, before the next production level is installed,
test:

- current displayed level equals the selected starting level;
- bonus not already awarded;
- bonus option still exists.

Then call the existing `Score.Add`, set the latch, and continue normal
progression. Clear/discard pending bonus on new Game Over/session replacement,
or make the new game session own it so no persisted state is possible.

Deaths do not touch it. Direct `--level`, playback, recording, diagnostics,
and ordinary default sessions are unaffected unless they were created by the
selector and deliberately receive the option.

Do not add bonus points at startup, wave-clear entry, ordinary death, or next
level initialization.

### 6. Focused future validation

Automated:

1. all 28 table entries, ordering, bonuses, uniqueness, and valid production
   levels;
2. initial selection, clamping, no wrap, five-entry window movement, and fixed
   highlight offsets;
3. ten-second tick constant, spinner-independent countdown, Fire edge, timeout,
   and preserved selected choice;
4. Start enters selection only for non-explicit ordinary starts;
5. explicit `--level N` continues to bypass selection;
6. successful exit adds the bonus to an existing score exactly once;
7. ordinary death does not consume or award it;
8. Game Over before successful exit awards nothing;
9. later levels do not award again;
10. direct-level, recording, playback, headless, and diagnostic paths remain
    unchanged.

Manual:

- Compare the five-choice layout, tube thumbnails, fixed labels, scrolling,
  and outline motion.
- Verify spinner feel, Fire edge, and full ten-second timeout.
- Complete a selected starting level and verify score continuity.
- Fail the selected level and verify no bonus.

## F. Material Uncertainties

1. **ROM hardware timebase.** The disassembly proves a 20-invocation BCD
   divider but does not, by itself, prove its wall-clock rate. The C# project
   requirement is a fixed ten-second countdown; the ROM structure and Neal's
   confirmation agree on that semantic.

2. **Score-threshold extra lives.** The ROM uses normal `inc_score`, so the
   bonus participates in extra-life thresholds. Current C# has no score-based
   extra-life system. Introducing that globally is outside this bounded
   milestone and could change frozen levels; it requires explicit acceptance
   or a separate authorized policy decision.

3. **Zap confirmation.** The ROM's normal confirm mask includes both Zap
   (`$08`) and Fire (`$10`). Neal's C# requirement explicitly names Fire.
   Future C# behavior should use Fire unless additional arcade input fidelity
   is separately requested.

## Disposition

**READY FOR CANDIDATE IMPLEMENTATION.**

All required ROM behaviors are established sufficiently for a bounded
implementation. No production behavior is accepted by this investigation.
Manual acceptance remains pending for a future candidate.

No tests were run because the task was read-only.

Suggested future manual launch, once candidate implementation is separately
authorized:

`dotnet run --project src/Tempest.Game/TempestGame.csproj`

That command is for normal no-explicit-level selection validation only. Use
the established `--level N` launch in addition to verify bypass compatibility.
Do not launch interactively during this investigation.

No Git stage, commit, or push occurred.

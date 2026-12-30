# Tempest Behavior Specification

## 1. Purpose and evidence model

This document records observable gameplay behavior and the strength of the
evidence behind each statement. It is intended to remain useful independently
of the current C# design. It does not prescribe classes, update methods,
collections, or renderer architecture.

Use these classifications literally:

- **ARCADE VERIFIED** — Neal has directly observed or validated this behavior
  against Atari Tempest. This is the strongest evidence and takes priority over
  a disagreement with the reference source or recreation.
- **REFERENCE VERIFIED** — the behavior is explicit in Mark Incitti's
  `Reference/incitti` source. This describes that reference, not necessarily
  Atari Tempest.
- **PROJECT DECISION** — an intentional recreation rule where arcade/reference
  evidence is incomplete, or where the recreation deliberately differs.
- **DEVELOPMENT ONLY** — a scenario, override, deterministic seam, artificial
  wave, or instrumentation used only to develop or test the recreation. It is
  not evidence of authentic arcade wave composition.

Direct arcade observations outrank the Incitti reference. Reference source
establishes only what that source does. Current C# behavior and passing tests
establish what the recreation does, not what the arcade does. Historical AI
reports help locate decisions and corrections but are not independent arcade
evidence. When evidence is incomplete or conflicting, use the weaker label and
record the uncertainty rather than guessing.

Atari ROM statements in this document refer to the local master disassembly
under `Reference/arcade`, including `Tempest Rom Source code.md`. Other Tempest
disassemblies, especially console versions such as Atari 2600, are not
interchangeable evidence for the arcade ROM. Do not consult alternate online
disassemblies as evidence for arcade behavior.

The objective is to reproduce meaningful observable arcade gameplay,
presentation, state transitions, timing relationships, enemy behavior, and
level behavior to Neal's accepted fidelity standard. The local Atari ROM/
disassembly is primary engineering evidence when direct arcade observation does
not establish otherwise. It establishes semantics, not a requirement to
preserve 6502 storage or control-flow structure in C#.

ROM tables are evidence rather than C# schemas. Establish feature eligibility
before parameters, distinguish active from dormant entries, trace ROM
consumers, and translate only meaningful behavior into maintainable C#.

Enemy species share fundamental actions, while individual levels may select
different quantities, speeds, firing, timing, routes, and movement envelopes.
Reuse of ROM code or C# actor classes does not prove identical effective
behavior across levels.

Enemy composition is determined by active ROM selection semantics and consumer
control flow, not by raw parameter tables alone. For a new level, ordinary
original supply, simultaneous/physical actor envelopes, Egg/reserve state,
Tanker cargo identities, ordinary reconstruction, species conversion, and
terminal conversion are distinct identity/accounting sources. A visible enemy
does not establish how its identity originated.

Manually accepted earlier behavior is frozen compatibility behavior unless the
current task explicitly reopens it. For Level N work, Levels 1 through N-1 are
the frozen zone. A proposed shared change that alters observable or
deterministic behavior in that zone is a compatibility conflict requiring
STOP and explicit authorization; an earlier accepted test or recording must
not be rewritten merely to accommodate the candidate.

ROM, C# implementation, accepted manual behavior, tests, and recordings have
different authority roles. Contradictions must be classified and investigated
rather than silently cleaned up. Historical AI reports are provenance:
identify their milestone and disposition, seek later corrections, and classify
findings as CURRENT, SUPERSEDED, REJECTED, DORMANT, DEFERRED, HISTORICAL ONLY,
or UNRESOLVED.

## 2. Global gameplay behavior

### Player, firing, and score

- **PROJECT DECISION** — Normal no-flag startup begins on the closed,
  16-lane Level 1 tube. After successful Level 1 completion, normal play
  progresses automatically into the square, Flipper/canflip Level 2. The
  direct `--level2-test` path remains **DEVELOPMENT ONLY** and is distinct
  from natural Level 2. The Blaster travels around the rim; relative spinner
  movement is the primary input, with left/right keyboard movement as a
  fallback. The input mapping and current movement rates have not been
  established here as arcade-verified tuning.
- **ARCADE VERIFIED** — Neal manually confirmed the broad visible normal
  Level 1-to-Level 2 sequence: the Level 1 tube exit leads automatically to
  square Level 2, with no terminal Level Complete/R pause between levels; the
  displayed identity changes to Level 2 and no stale Level 1 tube frame was
  observed. Score and remaining lives carry across the transition. This
  records observable behavior only, not implementation internals or timing.
  In one manual run, 10 starting lives became 8 after two Level 1 deaths and
  Level 2 began with 8; this is an example, not a fixed life-count rule.
- **PROJECT DECISION (C4; visible behavior manually accepted)** — After
  successful Level 2 exit travel, normal play installs the existing
  `Level3Mixed` configuration as a fresh Level 3 wave, carrying score and
  current lives. Neal manually accepted the visible natural Level 1 -> Level 2
  -> Level 3 sequence and Level 3 entry/gameplay. This accepts the current C#
  implementation; it does not establish
  arcade-observed Level 2-to-Level 3 behavior or hidden implementation details.
- **PROJECT DECISION (D1; listed visible behavior manually accepted)** — The
  isolated `--level4-test` diagnostic loads a source-derived Level 4 production
  configuration. Neal accepted the late-wave Spiker behavior and overall
  Level 4 feel. Neal manually confirmed that shortened persistent Spikes remain
  shootable after ordinary death/reconstruction. He also accepted the
  corrected long-Spike exit behavior: continuous fire still damages the Spike,
  but the Blaster reaches the remaining Spike and is destroyed. These are
  visible-behavior observations, not claims about hidden Atari identity
  accounting or general arcade fidelity.
- **PROJECT DECISION (D2; visible behavior manually accepted)** — Natural Level 3
  completion now proceeds through the existing approach into the same Level 4
  production configuration used by `--level4-test`. A successful Level 4
  Avoid Spikes exit enters production Level 5. At that earlier milestone,
  Level 5 was temporarily terminal; the later Level 6 implementation below
  supersedes that boundary. Neal manually accepted the visible natural
  Level 1 -> 2 -> 3 -> 4 campaign; this does not establish hidden implementation
  details or general arcade fidelity.
- **REFERENCE VERIFIED (Level 5 source findings)** — The Original Arcade
  campaign's displayed Level 5 is the closed cross on board 4, palette 0,
  with 16 lanes, center Y 415, offset -90, 20 original obligations, four
  initial Eggs, and 16 height-60 Spikes. It uses Flippers, Tankers, and
  Spikers; Pulsars and Fuseballs are excluded. This is the fifth row of
  `Reference/incitti/levelsets/levelset1.txt`; the separate custom
  `levelset5.txt` is not the Original Arcade campaign. The ROM type-minimum
  table further qualifies the Flipper composition: its Level 5 minimum is zero,
  which blocks ordinary bottom Flipper selection while Tanker cargo remains
  possible.
- **PROJECT DECISION (Level 5 implementation; visible behavior manually accepted)** —
  Natural Level 4 installs this configuration only after the successful
  Avoid Spikes exit; score/lives carry and fresh-level state follow the
  existing setup path. The transition remains blue because star colors use
  the exited level. Level 5 was terminal at this earlier implementation
  checkpoint; the Level 6 milestone below supersedes that boundary.
  Automated tests protect the configuration, ledger reconstruction, handoff,
  fresh Super Zapper, and terminal boundary. Neal completed manual acceptance
  through natural production progression:
  - **Level 4 -> 5:** Level 4 completed normally, with normal avoid/shoot
    Spikes exit behavior. The blue-star transition, upcoming cross-shaped
    Level 5 tube, `SUPERZAPPER RECHARGE` message, and spinner-controlled
    Blaster during approach appeared normal; arrival was seamless.
  - **Level 5 startup/gameplay:** The HUD, cross-shaped board, carried score
    and remaining lives, and starting Spikes were correct. Flippers, Tankers
    and released cargo, and Spikers behaved normally. Pulsars and Fuseballs
    did not appear. Two fresh Super Zapper charges were available at startup,
    and Super Zapper behavior appeared normal.
  - **Level 5 completion:** Neal finished the wave normally and reached the
    existing terminal behavior without Level 6 beginning. No crash, bad
    transition, observed accounting problem, malformed board, or other
    obvious regression occurred.
  Together with the previously reconciled manual validation, this completes
  manual acceptance of the implemented production campaign through Level 5
  in the recreation at that checkpoint. These observations do
  not establish arcade equivalence, hidden accounting, or exact timing.
- **REFERENCE VERIFIED (Level 6 source findings)** — The Original Arcade
  campaign's displayed Level 6 is the closed triangle on board 5, palette 0,
  with 16 lanes, center Y 360, offset -40, 22 original obligations, four
  initial Eggs, 18 reserve obligations, and 16 height-60 Spikes. Its ordered
  points are `(-116,145), (-171,145), (-137,72), (-102,0), (-68,-72),
  (-34,-145), (0,-218), (34,-145), (68,-72), (102,0), (137,72), (171,145),
  (116,145), (54,145), (0,145), (-54,145)`. Flippers, Tankers, and Spikers
  are eligible; Fuseballs and Pulsars are excluded. The source-derived Flipper
  turn/lane-pause/rim-pause values are 9/20/23; the ROM-backed production
  firing values are 65 updates and three enemy-shot slots. Avoid Spikes uses
  71 updates at Level 6; the accepted C# 151-update behavior remains for
  Levels 4 and 5. These are reference findings, not new arcade observations.
- **PROJECT DECISION (Level 6 implementation; visible C# gameplay manually accepted)** —
  Natural Level 5 progresses to a fresh Level 6 only after successful Avoid
  Spikes travel, reusing the accepted ledger, exit, initialization, and
  approach paths. The implementation preserves the accepted C# mixed picker,
  including candidate 3 as Tanker; it does not claim literal Incitti picker
  equivalence. The Level 6 avoid threshold is configured as 70 for exactly 71
  updates; Level 4 and 5 retain their 151-update waits. `--level6-test` is
  DEVELOPMENT ONLY, uses the exact production configuration and Flipper
  firing phase, and remains isolated/replayable. At that implementation
  checkpoint, successful Level 6 completion was temporarily terminal, with
  natural restart returning to a fresh Level 1 campaign. The Level 7
  implementation below supersedes that boundary. Focused validation passed 86 tests; `dotnet test
  TempestCSharp.slnx` passed all 719 tests, and `dotnet build
  TempestCSharp.slnx` succeeded with zero warnings/errors. These tests are
  evidence of C# behavior only and do not upgrade these findings to ARCADE
  VERIFIED.
- **MANUALLY ACCEPTED (Level 6; 2026-11-04)** — Neal played Level 6 multiple
  times with no gameplay issues observed and accepted it as the next production
  campaign milestone. **LEVEL 6 MANUAL ACCEPTANCE: PASS.** Levels 1-6 are the
  manually accepted production foundation; Level 7 acceptance is recorded below.
  This acceptance does not establish exact arcade timing, random composition,
  Spiker speed, firing constants, internal accounting, or other hidden
  mechanics as ARCADE VERIFIED. Existing evidence classifications remain.
- **REFERENCE VERIFIED (Level 7 Incitti board findings)** — The Original Arcade
  campaign's displayed Level 7 is the closed clover on board 6, palette 0,
  with 16 vertices/lanes, center Y 310, offset -10, depth 400, ready position
  50, and player reference lane 7. The source-ordered coordinates are
  `(-160,160), (-179,44), (-89,0), (-179,-44), (-160,-160), (-44,-179),
  (0,-89), (44,-179), (160,-160), (179,-44), (89,0), (179,44), (160,160),
  (44,179), (0,89), (-44,179)`.
- **ROM-BACKED (Level 7 source tables)** — The ROM table has 20 base wave
  obligations before difficulty adjustment and selects Flippers, Tankers, and
  Spikers; Pulsars and Fuseballs are excluded. The C# production choice uses
  the table value 20 (four initial Eggs, 16 reserve), rather than Incitti's
  conflicting 25-original formula. The ROM movement program is `$24`, which
  traces as two completed adjacent flips, reverse, three, reverse, repeat,
  with a lead-in at cycle start and no generic 20-tick lane pause. The ROM
  firing values are holdoff 62 and three shot slots. Avoid Spikes threshold 30
  means 31 updates, then the separate 21-update pretravel. These are source
  findings, not new arcade observations; see
  `Reference/arcade/Tempest Rom Source code.md` and the Original Arcade level set.
- **ARCADE VERIFIED (scoped direct observation)** — Neal observed deep
  player-shot Level 7 Tanker cargo siblings moving away in opposite
  directions for two lane changes, reversing, then traveling at least three
  more lane changes before another apparent reversal or rim arrival. This
  records only the described cargo behavior; it does not establish exact
  timing, height threshold, ordinary-Flipper initial handedness, or numeric
  cadence.
- **ARCADE VERIFIED (Level 7 corrections)** — Neal directly observed that
  ordinary individual Flippers do not enter displayed Level 7 from the
  bottom, Tankers enter and release Flippers, and the visible below-rim lane
  changes follow `2-3-2-2-2`. The movement sequence supersedes the earlier
  interpretation of a repeating two/three route for visible Level 7 behavior.
  It does not revise accepted Levels 1-6 or establish numeric movement timing.
- **ROM-BACKED (Level 7 supply and re-entry)** — The ROM table has Flipper
  minimum/maximum 0/5, Tanker 1/2, Spiker 2/4, and seven physical enemy
  places (indices 0-6; 6 is the highest slot index).
  The normal Level 7 picker cannot select an ordinary Flipper because its
  selection paths require a nonzero species minimum. A Tanker consumes one
  generic pending unit; its two Flipper children are allocated separately.
  Death combines unresolved active-below-rim, at-rim, and already-pending
  quantities into generic pending supply and does not restore prior species,
  cargo association, or movement program. A literal one-unit reconstruction
  selects a Spiker; when the no-pending condition is reached, the ROM can
  convert that same Spiker slot into a Flipper-carrying Tanker at the bottom.
  These are ROM traces, not observations of hidden arcade counters.
- **PROJECT DECISION (Level 7 implementation)** —
  Natural Level 6 progression commits to fresh Level 7 only after safe Spike
  exit travel. It carries score/lives, starts a new 20-original ledger and
  16 height-60 Spikes, restores two Zapper charges, clears stale state, and
  uses the accepted mixed-color approach. Level 7 is terminal; natural
  restart starts a fresh Level 1 campaign, while `--level7-test` remains an
  isolated, production-configured diagnostic that replays Level 7 and
  composes with `--lives`. The Level 7 route implements the arcade-observed
  repeating `2-3-2-2-2` blocks with per-Flipper counters and a reversal at
  each block boundary. Its repeat boundary, fixed initial direction `+1`,
  9-degree turn/2-height cadence and zero below-rim lane pause are C# project
  approximations, not arcade-verified timing or handedness. Ordinary bottom
  Flippers are excluded by the Level 7 picker; Tanker cargo Flippers remain.
  Existing 1-6 movement and selection remain on their accepted paths.
  Tankers remain straight-lane climbers. Only deep player-shot Level 7 cargo
  opts into the scoped route with opposite initial directions;
  near-rim/natural cargo retains the accepted path. C# height `<=370` is a
  named approximation for the ROM's along-coordinate threshold, not an exact
  conversion. On Level 7 death, unresolved original selection is cleared and
  released cargo is transferred to generic re-entry records; the C# identity
  ledger remains for accounting. The final-pending Spiker conversion preserves
  its identity and adds only latent Tanker cargo. Using the existing Spiker
  return-to-height-zero boundary as the ROM `$f2`/`$f0` conversion point is a
  project approximation. Fresh Eggs recreate route state rather than restoring
  runtime phase. At this 2026-11-04 Level 7 checkpoint, Level 8 was outside
  scope at that checkpoint; the later ROM-derived Level 8 implementation and
  final manual acceptance are documented below. Automated tests are C#
  behavior evidence only: 37 focused Level 7/firing tests, 190 focused Level
  1-7/shared-seam regression tests, and all 743 solution tests passed. The
  solution build succeeded with zero warnings/errors and `git diff --check`
  passed. Neal's manual acceptance is recorded separately below.
- **MANUALLY ACCEPTED (Level 7; 2026-11-04)** — Neal's final gameplay
  comparison passed. He manually verified that individual Flippers do not
  enter from the bottom, Tankers enter and release Flippers normally, and
  below-rim Flippers follow the visible `2-3-2-2-2` lane-change pattern.
  As a highly experienced original Tempest arcade player, Neal judged the
  corrected Level 7 gameplay extremely difficult to distinguish from the
  original arcade. This is a perceptual/manual acceptance judgment, not a
  claim of cycle-exact or mathematically identical emulation. The specific
  one-enemy death/re-entry visual case was **NOT MANUALLY REPRODUCED**; Neal
  considers it non-blocking, not an observable gameplay problem, and may try
  again later. Its underlying one-unit reconstruction and final-pending
  behavior retain separate ROM-backed and automated-test evidence. Level 7
  is accepted despite this unobserved visual corner case. Cadence, handedness,
  repeat-boundary and coordinate mappings remain documented C# approximations.
- **ARCADE OBSERVED / MANUALLY ACCEPTED (Level 7 speed and firing; 2026-11-11)**
  — Neal compared the completed Level 7 behavior with the original arcade game
  and MAME and accepted that Tankers and Spikers move at the same visible
  rate, their shots share the same visible rate, and both kinds of shot travel
  visibly faster than their firing enemies. Spikers continue firing during
  later ascent cycles. Neal judges the overall speeds extremely close to
  arcade play, appearing effectively identical. This is perceptual acceptance,
  not a numeric arcade measurement; Level 7 speed fidelity is closed and no
  further speed tuning is wanted.
- **PROJECT DECISION (Level 7 movement implementation)** — Normal Level 7
  Spikers use the existing `Tanker.DevelopmentClimbSpeed` authority. Its
  current C# value is 1.75 depth units per simulation step and is
  Incitti-derived, not ROM-measured. The numeric `--level7-spiker-speed`
  override remains **DEVELOPMENT ONLY**. The redundant
  `--level7-spiker-match-tanker-speed` command-line option was removed;
  optional version-2 recording metadata with that flag remains loadable for
  compatibility. Tanker and Spiker shots share the C# `EnemyBullet` movement
  path; the code value is not a ROM-derived numeric claim.
- **MAME OBSERVED (rare Level 7 Tanker surge; 2026-11-11)** — Neal reproduced
  the end-of-wave surge in MAME after the Blaster died with approximately
  seven or fewer enemies remaining at a narrow point in their lifecycle. He
  no longer considers it a C# discrepancy or gameplay issue; it is rare in
  ordinary play. No Tanker cap or change to admission, reconstruction,
  concurrency, enemy supply, or Tanker creation follows from this behavior.
  The earlier Spiker-to-Tanker explanation is a discarded, unproven
  hypothesis.
- **C# MEASURED (Level 7 recording playback; 2026-11-11)** — The real
  `Temp\GameplayRecordings\lvl7-SpikerTankerMatch.json` recording completed
  all 2,808 input frames through the headless playback CLI and advanced from
  Level 7 Playing into Level 8 Approach. This verifies bounded recording
  playback and startup restoration, not per-tick population or lifecycle
  telemetry. The telemetry harness was blocked by Windows Application
  Control (`0x800711C7`) on
  `tests\Tempest.Game.Tests\bin\Debug\net9.0\Tempest.Game.Tests.dll`;
  security was not weakened and no telemetry success was claimed.
  Fine-grained playback telemetry is an optional future diagnostic direction,
  not an acceptance requirement.
- **PROJECT DECISION (Level 7 candidate closure; 2026-11-11)** — The
  accumulated accepted concurrency, admission, reconstruction, cargo
  allocation, movement, repeated-cycle firing, and recording compatibility
  work is closed. No Level 8 work was begun as part of this closeout.
- **REFERENCE VERIFIED (D1 source findings)** — Displayed Level 4 is internal
  source index 3, board 3 ("binoculars"), palette group 0, with a closed
  16-lane board, center Y 380, offset -65, 17 original enemy obligations,
  four initial Eggs, and 16 starting height-60 Spikes. Flippers, Tankers, and
  Spikers are eligible; Tankers carry two Flippers. Fuseballs and Pulsars are
  not eligible. The Level 4-7 exit uses spike avoidance. These describe the
  Incitti reference, not arcade-verified C# behavior.
- **PROJECT DECISION — exit policy and warning:** Spike presence is configured
  independently from exit policy. The Level 4 candidate uses the explicit
  `AvoidSpikes` policy; Levels 1-3 use `Standard`. The prominent “Avoid
  Spikes” warning stays visible through the controllable AvoidSpikes and
  pretravel ExitDelay states; it hides when ExitZoom begins, and during death,
  retry, and terminal states.
  **AVOID SPIKES VECTOR TEXT: MANUALLY ACCEPTED.** The previous Raylib default
  font/title-case warning is now uppercase `AVOID SPIKES`, rendered by the
  shared C# `VectorFont` pathway used by GAME OVER. Neal visually tested the
  presentation on all currently implemented Spike levels and reports,
  "Looks perfect." Its approximately 56-logical-pixel height, center at
  `(400,288)`, white color, warning timing, and tube-exit presentation are
  preserved. GAME OVER remains visually unchanged. The original arcade
  presentation's uppercase in-game lettering is **ARCADE OBSERVED**; using the
  shared C# vector font for future arcade-style messages is a **PROJECT
  PRESENTATION DECISION**. This rule does not globally convert the HUD,
  score/lives, diagnostics, development labels, approach/recharge text, or
  other accepted presentation.
  The verified current natural progression has no Spikes on Levels 1-3; Level
  4 is its first normal Spike level, and many later levels also contain them.
  Neal recalls recycled Levels 17 and 18 without Spikes. At this earlier
  checkpoint the Level 8 production candidate used the standard exit on an
  open tube; its later accepted behavior is documented below. Other
  later-level configurations remain unknown. Spike presence must be configured
  per level,
  not inferred from a permanent `displayedLevel >= 4` threshold. Neal's
  earlier recollection of Level 8 as open and V-shaped is separate from the
  later ROM-derived geometry and is not its evidence.
- **ARCADE VERIFIED (visible behavior only; Neal's direct observation)** —
  During the Avoid Spikes warning/pretravel interval, rim movement remains
  available but firing is disabled. Firing becomes available once down-tube
  exit travel begins. During travel, shots damage Spikes, successful hits score
  1, and Spike collision/reverse/retry remains functional. A short Spike may
  be destroyed before contact, but a sufficiently long Spike is lethal if the
  Blaster reaches its remaining tip. Neal's final Level 4 manual revalidation
  passed both post-death shooting and the sustained-fire long-Spike exit
  behavior. A shot already in flight when the enemy wave completes
  is not arbitrarily erased as Avoid Spikes begins. These visible observations
  supersede Incitti's conflicting firing behavior; they do not establish
  hidden implementation details.
- **PROJECT DECISION (Level 4 implementation)** — The configured AvoidSpikes
  path suppresses new shots throughout AvoidSpikes and ExitDelay, enabling
  them only on an update that begins in ExitZoom. Shots already traveling at
  the transition into AvoidSpikes are retained and continue updating and
  colliding with Spikes. Exit travel uses a four-update shot cooldown (the
  ordinary C# cooldown is three) so sustained firing cannot outpace the
  descending Blaster indefinitely. The exit update checks swept player
  contact against the Spike height at update start before advancing shots;
  contact wins over same-update shot damage. This ordering and cooldown are
  C# project decisions, not claims about Atari's hidden mechanism. Neal
  hypothesized that close-range shot-slot recycling caused the failure. The
  C# trace found the 10-shot capacity is not the close-range bottleneck: the
  three-update cooldown permits 10-point damage every three updates, slightly
  faster than 3/3.2-unit travel, and the old collision test used the
  post-shot tip without swept crossing. This cadence/collision explanation is
  a C# implementation finding; the four-update cooldown and swept contact are
  **PROJECT DECISIONS**, not measured Atari constants or verified internal
  ordering. Levels 1-3 standard-exit behavior is unchanged. Neal manually
  accepted post-death Spike shooting and the observable long-Spike collision.
- **PROJECT DECISION** — Natural Level 1-to-2 and Level 2-to-3 progression
  enters a separate interactive approach state. The fresh incoming wave is
  frozen until arrival; movement uses the existing spinner/keyboard path and
  the left gamepad stick (with a project 0.15 normalized dead zone), while
  fire and Super Zapper are suppressed. Neal manually accepted the current
  approach presentation in normal campaign play: no ExitZoom handoff
  discontinuity, projection flash, wrong board, Blaster jump or new problem
  was observed. He found it impressive and close to remembered Atari behavior.
  The ROM-backed replacement is now implemented with eight deterministic
  depth slots, 54 logical approach updates, ordinary incoming geometry,
  transition-specific projection and existing destination palette selection.
  Its 157-tick host timebase and projection constants are project translations.
  Neal subsequently gave the replacement **MANUAL VISUAL ACCEPTANCE: PASSED**
  with "It looks good. No further changes are needed." This qualitative
  acceptance does not establish exact host projection or RGB equivalence.
- **PROJECT DECISION** — Player shots travel from the Blaster at the near rim
  toward the far end of the currently occupied lane. The current recreation
  limits simultaneous player shots and gives them a fixed travel rate. Those
  limits/rates describe this build, not a claim about measured arcade timing.
- **ROM-LISTING-BACKED** — Player shots use the static sparkling vector picture
  at `$1594`: nine point positions in ROM color index 8 and eight in index 1,
  with blank movement and no visible connecting segments. The picture stays
  screen-oriented and does not rotate with lane or shot age; the Mathbox
  supplies depth-dependent external scale through `graphic_at_mid`.
- **ARCADE/MAME-OBSERVED** — Supplied frames show small warm-colored lane marks;
  the bright white target-destruction burst is a separate effect. The captures
  do not establish exact point locations or literal palette RGB values.
- **PROJECT TRANSLATION** — C# maps the decoded
  relative point program to compact pixel marks, converts ROM Y-up to screen
  Y-down, and retains the prior 4.5 scale as the maximum point radius
  `sqrt(11^2+11^2)` under the existing depth projection. The project color
  translations are amber `#FFB000` for index 8 and red-orange `#FF4000` for
  index 1; these are not verified Atari RGB values.
- **PROJECT DECISION (2026-12-04)** — Player-shot point geometry stays shared,
  while its two project-translated colors are owned by the 16-level
  presentation cycle. Cycles 0 (Levels 1-16), 1 (17-32), and 2 (33-48)
  currently resolve to the existing index-8 amber and index-1 red-orange
  values. This equality is temporary and does not establish identical arcade
  colors across cycles. Per-cycle arcade color research is deferred; later
  corrections must use the shared cycle resolver rather than displayed-level
  overrides.
- **ROM-LISTING-BACKED / COORDINATE QUALIFICATION** — The last four relative
  moves decode from raw words at `$3600`, `$3608`, `$3610`, and `$3618` as
  `(0,-11)`, `(0,-11)`, `(+11,0)`, `(+11,0)`, yielding final points
  `(-11,0)`, `(-11,-11)`, `(0,-11)`, `(11,-11)`. Conflicting inline guesses
  are not used to invent a symmetric outer pattern.
- **PREVIOUSLY ACCEPTED PROJECT BEHAVIOR PRESERVED** — The rendering change
  does not alter firing, capacity, cooldown, movement, collision, scoring,
  Spike behavior, recording format, playback, or shot lifecycle.
- **MANUAL ARCADE-FIDELITY ACCEPTANCE** — Neal has manually accepted the
  resulting shot shape, appearance, size, colors, scaling, and overall
  presentation as perfectly recreated. No further Blaster-shot visual tuning
  is currently required. The white type-0 enemy-destruction effect remains a
  separate rendering pass. This acceptance does not turn project RGB values or
  the 4.5 scale conversion into literal Atari hardware constants.
- **UNKNOWN / UNRESOLVED** — Literal ROM RGB values and exact hardware
  sparkle/flicker behavior are not established by the local listing.
- **ARCADE VERIFIED** — Neal observes that the Blaster's occupied lane is
  identified by recoloring its two side boundaries along the full tube depth;
  the highlight follows rim movement, and early implemented levels use yellow.
  This is a gameplay-readable cue that restores the remembered deep-tube
  lane-awareness benefit. Neal manually reproduced and accepted the visible
  behavior across the implemented boards and assessed the feature as identical
  to Atari.
- **REFERENCE VERIFIED** — Incitti selects one indexed player edge and colors
  its two longitudinal rails with `COL_CLAW`; palette 0 maps that color to
  yellow. Pulsar pulse coloring takes precedence over the player color, and
  the player color takes precedence over ordinary/Super Zapper tube coloring.
  These details describe Incitti, not necessarily every Atari palette/effect.
- **PROJECT DECISION** — C# uses `Player.EdgeIndex` as the single highlighted
  lane and colors the longitudinal rails at that vertex and
  `Level.NextEdge(EdgeIndex)`. Fractional `EdgePosition` does not select or
  interpolate lanes; the selected pair changes when the indexed lane changes.
  Palette 0 (current Levels 1-3) resolves to yellow; later palette colors and
  16-level cycling are deferred. Pulsar overlays draw over the player color;
  the player color wins over normal/Super Zapper tube coloring. Neal manually
  accepted the full-depth rails, spinner tracking, lane-change behavior,
  square/corner and plus-board behavior, both level approaches, and the
  Super Zapper/Pulsar interaction, with no wrong adjacent lane, flicker,
  rendering artifact or crash. This accepts the current C# rendering, not
  unimplemented palette behavior.
- **PROJECT DECISION** — Show the lane cue during Playing, Approach,
  PlayerDying and active development AvoidSpikes; hide it during ExitDelay,
  ExitZoom, GameOver and Complete. Approach uses the current player lane and
  existing projected tube geometry. Atari state-by-state visibility beyond
  the observed lane-following behavior has not been established; the visibility
  policy remains a project decision.
- **REFERENCE VERIFIED** — Scoring is awarded when a target is destroyed or
  damaged, with values varying by enemy and target type. The enemy sections
  below record the currently implemented/reference-backed values where known.
- **PROJECT DECISION** — Score survives an ordinary life loss. A full restart
  resets score.

### Lives, death, and reconstruction

- **PROJECT DECISION** — A new game starts with three lives unless a
  development override is supplied. A lethal event starts the recreation's
  60-update death interval; one life is deducted when that interval ends.
  Losing the final life now enters the accepted Game Over presentation
  below before the existing terminal Game Over state.
- **PROJECT DECISION** — During ordinary life reconstruction, active unresolved
  enemies are discarded and re-enter as fresh Eggs. Previously destroyed
  enemies remain destroyed, score is retained, and old enemy positions/state
  are not restored. Level 4 and the Spiker development scenario retain each
  Spike's object and height; production reconstruction also restores surviving
  Spikes to the player-shot collision order. Neal manually confirmed that
  shortened Spikes remain shootable after ordinary Level 4 death.
- **PROJECT DECISION** — The C# simulation freezes enemies and the shared
  Pulsar clock during the full death interval. Incitti advances Pulsars/global
  pulse state during much of its death presentation; the recreation keeps its
  established freeze policy rather than claiming equivalence.
- **ARCADE VERIFIED** — Neal observed active enemies retract backward/down
  the tube during player death and remain inactive while doing so. Existing
  Spikes stay fixed on the web. The complete visible retraction takes no more
  than approximately two seconds; this is a qualitative upper bound, not an
  exact measurement, frame count or interpolation curve.
- **PROJECT DECISION** — The recreation applies a deterministic, linear,
  render-only depth displacement over 60 updates (one second at the fixed
  60 Hz simulation rate), within that observed approximate upper bound. Logical
  enemy height/lane/state and identity/accounting remain unchanged. This
  tuning is not an arcade-exact duration or curve. Eggs and other projectile/
  hazard visibility retain their established C# policy pending footage.
- **REFERENCE VERIFIED** — Incitti uses a shared projection/depth shift during
  its death/vortex presentation; the inspected source has no dedicated
  enemy-specific retreat routine. The Atari observation, not Incitti, is the
  behavioral authority for visible enemy retraction.
- **ARCADE VERIFIED** — The supplied sequential Atari frames 0041-0065 show
  the Blaster-location death effect developing as a compact, angular,
  layered multicolor presentation; expanding substantially; contracting to a
  smaller remnant; and diminishing until it disappears. The tube remains
  visible behind it. Exact geometry, outline count, color schedule, and timing
  have not been measured.
- **PROJECT DECISION** — The C# renderer approximates that observed progression
  with deterministic, layered vector outlines sampled from the existing
  60-update death countdown. Its accepted presentation uses 150% of the
  original implementation's visual radius. The chosen geometry, layer
  scales/orientations, 150% multiplier, and interpolation envelope are project
  implementation values, not arcade-verified measurements. The effect remains
  render-only and does not change ordinary death or Spike reverse-zoom gameplay
  semantics.
- **MANUALLY ACCEPTED** — Neal judged the 150%-scale Blaster death effect
  nearly perfect and accepted its fidelity; no further visual adjustments are
  needed. The project aims to reproduce the arcade experience to an acceptably
  faithful level with reasonable compromises, not to make a frame-perfect or
  identical clone. This acceptance does not upgrade the implementation's
  geometry, timing, or scale constants to arcade-verified facts.
- **MANUALLY ACCEPTED** — Neal accepted the visible C# enemy retraction on
  Levels 1-3, including fixed Spike persistence and final-life Game
  Over terminal/restart behavior at that earlier checkpoint. The accepted
  presentation below is recorded separately; neither acceptance makes the C#
  one-second duration or linear interpolation arcade-verified.

### Game Over presentation (manual acceptance: good enough for now)

- **ROM-BACKED** — The local master disassembly's shared presentation selects
  centered vector text `GAME OVER`, scale 1, palette index 5; selection depends
  on play-state condition and `timectr & $20`. It defines no independent
  Game-Over-only duration. State `$24` is a high-score explosion reached only
  on the qualifying score route, not an unconditional post-Game-Over state.
  It iterates 16 indexed records, seeds each from `$80` coordinates, assigns
  POKEY-derived movement values in the signed 0-7 range. Its bounded
  coordinates use `$10`/`$F0` limits, and it stops spawning
  when `$010E` counts down from `$20` on alternating `timectr` values (32
  decrements over 64 ticks). Existing records continue moving until the
  active-record marker drains to zero, then the state hands off to `$12`.
  The pending-vector renderer uses palette index `$0C`; graphic ID `$1F`
  selects a 16-entry template with two nonzero subrecord values, `$47` and
  `$4A`. This supports multiple vector elements per parent record, but these
  values do not establish the literal displayed geometry.
- **ARCADE OBSERVED (99 sequential frames)** — The ordered filenames
  `Fireworks_frame_0001.png` through `Fireworks_frame_0099.png` show a bright
  central point developing into an asymmetric, changing cloud of many
  point-like marks. The cluster spreads into uneven rays/fans and small
  groupings; multiple groups coexist while new marks appear and older ones
  disperse. The broad extent grows and redistributes through the middle frames,
  then thins to sparse colored remnants in the final frames. White/blue,
  cyan, green, yellow, red/orange and magenta/violet hues visibly coexist.
  These are visual categories, not measured Atari RGB values. People, phone,
  hands, clothing, room, bezel, glass reflections, glare and photographic
  artifacts were excluded from the interpretation.
- **ARCADE OBSERVED (clean MAME sample and direct arcade comparison)** — A
  chronological sample of the 103 files under `Videos/Fireworks-MAME`
  (including frames 0003, 0012, 0020, 0025, 0050, 0075, 0090 and 0103) shows
  the tiny multicolor marks against an otherwise empty black display while
  active. It materially supports, and does not contradict, the prior 99-frame
  structure analysis. Neal directly observes that the tube and GAME OVER
  presentation disappear immediately before this effect and remain absent
  during it. The clean sample also supports the assessment that the marks
  should remain tiny but be more prominent in the C# rendering.
- **ARCADE OBSERVED / MANUAL COMPARISON** — The celebration is associated with
  qualifying for the leaderboard/high-score path.
- **MANUAL ACCEPTANCE: GOOD ENOUGH FOR NOW** — Neal considers the GAME OVER
  text excellent and Tempest-like; no glyph or font tuning is wanted. Tube
  suppression before the celebration is correct, and during the celebration
  only the isolated effect appears against black. The accepted sequence is
  final one-player death, GAME OVER over the tube, isolated celebration on
  black, all burst records draining, terminal Game Over, then R starting a
  fresh Level 1 game. The earlier single-burst result was too sparse. The
  current presentation is sufficiently close for this project stage; further
  visual tuning is deferred.
- **CURRENT C# BEHAVIOR** — After the existing 60-update final-life death
  presentation, the simulation enters `GameOverPresentation`, then
  `GameOverAnimation`, and finally the existing terminal `GameOver` state.
  Gameplay objects are cleared/returned to reserve before the sequence;
  presentation updates do not advance combat, score, lives or wave progression.
  `GameOverPresentation` retains the existing tube and accepted GAME OVER text.
  `GameOverAnimation` clears to the normal black background and emits only the
  vector effect; the tube, web, player, entities, projectiles, explosions, HUD
  and gameplay messages are not rendered. The existing R restart remains
  enabled only in the terminal state. Each active ROM-informed record renders
  as a compact cluster of short vector specks instead of a four-edge diamond.
- **PROJECT DECISION / APPROXIMATION** — The C# sequence is deliberately
  unconditional after every final one-player death despite the ROM's
  qualification-specific high-score route. The accepted leaderboard/front end
  follows the effect; qualification controls initials entry and saving rather
  than the celebration itself. The text holds for 120 simulation ticks and
  preserves a `$20`-bit blink cycle using a local phase. Temporary records
  retain the 16-slot capacity, `$80` initial coordinates, graphic ID `$1F`,
  signed movement range, alternating spawn-counter countdown, bounds and
  drain-before-completion structure. ROM coordinates are projected through
  the existing renderer. Each record is translated to a deterministic compact
  two-dimensional cluster of tiny vector specks; child positions do not follow
  the parent's velocity. The renderer-side `--game-over-density` multiplier
  changes child-speck count only: 1 is the nominal two-speck baseline and 0.5
  emits one speck per parent. The accepted default 2 emits four specks per
  parent; fractional values distribute integer counts deterministically across
  parent spawn ordinals. Child offsets use a
  stable parent rotation and golden-angle sequence, with a 3-logical-pixel
  maximum radius. Existing 2.0-logical-pixel line length and deterministic
  cycle through white, yellow, green, red, cyan, magenta and blue vector colors
  are unchanged. Density 2 is **MANUALLY CALIBRATED / PROJECT DECISION**, not
  ROM-derived. The `--game-over-density <positive finite multiplier>` option
  remains a development-only diagnostic; it is not shown in gameplay or
  persisted. Explicit 2 matches the default, and values such as 0.5, 1, and 4
  remain available for future investigation. Shape and color cycle are
  **ARCADE-OBSERVED / PROJECT TRANSLATIONS**, not decoded `$47/$4A` geometry or
  ROM palette assignments; additional cluster children represent unresolved
  visible structure, not extra ROM simulation records. Exact Atari RGB values
  remain unknown. The rare case where both bounded velocities are zero is
  given a one-unit motion so the presentation cannot hang. The frame sequence
  has no established frame rate, so C# duration remains a tick-based
  approximation; the ROM's alternating spawn counter is preserved.
- **ARCADE OBSERVED / MANUAL COMPARISON** — Neal identifies approximately four
  distinct burst patterns in rapid succession. Each later pattern appears to
  begin around halfway through the preceding pattern's evolution; the patterns
  overlap, differ rather than simply repeat, and their overlap contributes
  substantially to perceived richness. With this presentation, density 2
  gives the best overall brightness/richness; 0.5 was preferred for individual
  specks before the overlapping bursts were introduced.
- **ROM-BACKED LIMIT** — State `$24` has one 16-slot record loop, a 64-tick
  spawn window from `$010E`, and reuses empty slots as records leave bounds.
  Each parent selects graphic `$1F`, whose template has two nonzero values
  (`$47` and `$4A`). The inspected code does not establish four record groups,
  four staggered onsets, a records-per-burst count, or four origins.
  Randomized record initialization and later slot reuse can produce
  successive activity, but do not prove Neal's observed four-event grouping.
- **ARCADE OBSERVED (targeted clean MAME sample)** — Frames 0001, 0003-0008,
  0012, 0020, 0025, 0032, 0050, 0075, 0090 and 0103 were sampled
  chronologically, with adjacent early frames used to distinguish onset. The
  sampled marks develop from a central region and spread asymmetrically; they
  do not confidently establish four separate screen origins or a four-group
  mapping. No exhaustive frame-by-frame analysis was repeated.
- **ARCADE OBSERVED / PROJECT TRANSLATION (four-burst model)** — The C# effect runs
  four independent instances of the ROM-informed 16-parent animation. Their
  start offsets are 0, 32, 64 and 96 simulation ticks. The ROM-inspired
  alternating counter gives each instance a 64-tick spawn window, so a new
  instance starts halfway through the preceding instance's spawn phase while
  its records continue moving and draining. Each instance retains its own
  16-slot capacity, movement bounds, randomized signed velocities, spawn/drain
  lifecycle and deterministic seeded behavior. All use the same central
  `$80` starting coordinates; no unsupported per-burst origin offsets are
  added. The seeded random stream and a stable burst-index variation in the
  compact speck arrangement produce distinct procedural patterns without
  preset pictures or fixed per-burst colors. Density remains a per-burst
  child-speck multiplier, and the 2.0-logical-pixel mark geometry is unchanged.
  The observed grouping is translated into a project schedule; the four
  instances, exact timing and pattern variation are project choices, not ROM
  findings. Neal manually accepts the current presentation as good enough for
  now; exact fidelity may be revisited later.
- **UNKNOWN / PENDING** — Exact vector paths behind `$47/$4A`, literal RGB
  values and color assignment, whether apparent short trails are geometry or
  display/camera persistence, and timing in real seconds remain unresolved.
  The final supplied frame still contains sparse marks, so it does not prove
  the complete arcade end state. The accepted C# presentation is not a claim of
  exact vector, color, or real-time fidelity.

### Post-game leaderboard and initials entry (manually accepted 2026-12-18)

- **ROM-BACKED MECHANICS** — The Atari table has eight ranked entries in
  descending score order. Equal scores remain behind existing equal entries;
  a new score must beat a lower-ranked entry to qualify. Entry uses exactly
  three initials selected by spinner movement and confirmed by Fire.
- **PROJECT DECISION — PERSISTENCE:** C# persists all eight entries between
  launches rather than reproducing the arcade's partial EAROM persistence.
  A missing store initializes the corrected display-order factory initials
  `EJD`, `DES`, `RRR`, `MPH`, `DFT`, `SDL`, `MJP`, and `BEH`. Existing valid
  saved records are preserved without unsafe automatic reversal or migration.
- **PROJECT DECISION — TIMEOUT:** Initials entry retains its ROM-shaped
  fixed-step timeout. Confirmed characters are preserved, and unfinished
  positions become spaces; the completed eight-entry table is saved even when
  entry times out.
- **ACCEPTED C# FLOW:** The accepted Game Over celebration is unchanged. After
  it completes, the project displays the independent eight-row vector
  leaderboard. A qualifying score enters initials first; a nonqualifying score
  goes directly to the completed leaderboard. The current qualifying row is
  intentionally white, the ordinary rows are blue, and restart is available
  only from the completed display.
- **MANUAL ACCEPTANCE — PASS (2026-12-18):** Neal confirmed the post-game
  appearance, top-eight qualification, initials entry, cross-launch
  persistence, accepted second-pass visual presentation, and intentional
  white highlighting. No functional leaderboard problems remain. Optional
  dates beside entries remain deferred.
- **PRESENTATION DECISIONS / MANUAL ACCEPTANCE — PASS (2026-12-20):** The
  current green leaderboard score matches the accepted gameplay score's
  vector geometry, scale, and placement. `SUPERZAPPER RECHARGE` uses Tempest
  vector lettering. Development-only left-side diagnostics also use that
  lettering without changing their values or positions. The blue gameplay
  viewport border is disabled by default; explicit diagnostic construction
  may enable it. Gameplay, simulation timing, and scoring were unchanged.

### Leaderboard initials, capacity, ranking, and dates (manually accepted 2026-12-26)

- **ROM-BACKED HISTORICAL DEFAULTS:** The eight Atari-derived default records
  and their descending-score/equal-score ordering policy remain the historical
  factory starting table.
- **PROJECT-SPECIFIC EXTENSIONS / MANUAL ACCEPTANCE — PASS:** C# now supports
  15 leaderboard entries. A qualifying score is inserted at its ranked
  position, lower records shift without losing associated data, and a full
  table displaces only the lowest-ranked record. Existing equal-score ordering
  remains unchanged.
- **INITIALS / MANUAL ACCEPTANCE — PASS:** Every new initials-entry session
  begins with three blanks. A-Z keyboard input selects case-insensitively
  without advancing; Enter confirms the selected letter and Fire retains its
  confirmation behavior. Spinner and keyboard selection share the same state,
  may be mixed, and Enter confirms the selected initial. Enter has no
  application-exit action elsewhere.
- **SUBMISSION DATES / MANUAL ACCEPTANCE — PASS:** A completed new submission
  stores the local calendar date as uppercase `MMM-DD-YYYY`. Dates persist
  across launches and travel with their records when rankings change.
  Historical records without a recorded date leave the date column blank.
  Legacy persisted records without dates remain backward compatible.
- **PRESENTATION / MANUAL ACCEPTANCE — PASS:** All 15 ranking positions are
  presented with aligned initials, score, and optional date columns. The
  original eight ROM-backed defaults remain preserved; additional displayed
  ranks may be blank.

### Automated test-suite maintenance (2026-12-20)

- **TEST-ONLY FIXTURE BEHAVIOR:** Historical deterministic fixtures explicitly
  select the cadence they require. The 0.001-Hz cases isolate legacy
  no-shared-firing fixtures and are not arcade, production, or presentation
  timing values.
- **DEVELOPMENT-ONLY SAFEGUARD:** Artifact-generating tests use unique temporary
  directories and constrained cleanup instead of overwriting protected
  recordings or AI artifacts. Meaningful assertions remain unchanged.
- **VALIDATION BASELINE:** The accepted maintenance work corrected 23
  historical failures, and the completed current-worktree Release suite passed
  3,050 tests with zero failures and zero skips. No production gameplay
  behavior changed. A closeout may identify that some maintenance corrections
  remain uncommitted when they reside in unrelated untracked files.

### Attract mode (manually accepted 2026-12-19)

- **ROM-BACKED CONTEXT:** The original arcade alternates ordinary attract
  gameplay, leaderboard presentation, and an animated title. A Start action
  interrupts that front-end cycle and initializes player-controlled play.
  This establishes the broad behavior, not exact C# tick durations or the
  recording-based demonstration controller.
- **ROM-BACKED TITLE / ACCEPTED PROJECT TRANSLATION:** The animated title uses
  ROM-derived rectangle and seven-letter TEMPEST stroke geometry, ROM-informed
  rectangle contraction, logo expansion and layered convergence, and the
  Atari copyright. C# translates each ROM display update into three fixed
  simulation ticks and translates extents into host portrait coordinates.
  The animation completes naturally at its ROM-derived terminal state.
- **PROJECT DECISION / ACCEPTED PROJECT TRANSLATION:** C# starts attract mode
  automatically, including ordinary gameplay-configuration launches. It uses
  existing recordings in the fixed order Level 7, Level 1, Level 2, and
  Level 5, then repeats. Each demonstration cycle is 15 fixed ticks of black,
  recording playback to its natural endpoint, 15 fixed ticks of black, 700
  fixed ticks of the accepted leaderboard, 15 fixed ticks of black, natural
  title completion, and 180 fixed ticks (three seconds at the accepted 60-Hz
  update rate) displaying the final all-white title frame. These selected
  recordings and timings are project decisions, not a literal reproduction
  of the ROM attract controller.
- **PROJECT-SELECTED RECORDING BASELINES:** The accepted Level 7 replacement
  starts at Level 7 with five lives; Levels 1, 2, and 5 retain three lives.
  The recording manifest stores accepted SHA-256 content fingerprints plus
  informational seed/duration values. Fingerprint normalization ignores only
  checkout line-ending differences, so JSON content, input frames, and
  metadata changes remain detectable.
- **RECORDING-CHANGE WARNING POLICY:** A valid recording whose normalized
  content differs from its accepted fingerprint produces a visible warning
  naming the file and reporting old/new fingerprints and available metadata.
  Functional validation then continues, and fingerprint mismatch alone does
  not fail. Missing, malformed, unsupported, wrong-level, incompatible,
  non-initializing, impossible-duration, wrong-order, or functionally failing
  recordings still fail. The baseline is never replaced automatically.
- **ACCEPTED C# FLOW:** The existing R and P Start aliases interrupt every
  attract presentation and begin a fresh player game. Requested ordinary
  gameplay options are preserved for that game; for example, `--level 10
  --lives 5` still begins attract mode and applies Level 10 with five lives
  after Start. The window-close request and Escape through Raylib's close path
  retain the existing quit behavior; Enter does not.
- **PRESS START / PROJECT DECISION:** A red vector `PRESS START` prompt appears
  during all four recorded demonstrations, below the HUD information and
  above the tube. It is absent from black, leaderboard, title, ordinary
  playback, and player-game presentation.
- **ISOLATION:** Demonstrations never enter human score qualification,
  initials entry, or persistent leaderboard mutation. Their recording,
  random, score, lives, and input state are not shared with the player game.
  Completed real gameplay still uses the accepted qualification and initials
  flow; after its completed 700-tick leaderboard display, attract mode returns
  at the first Level 7 cycle.
- **AUDIO / ACCEPTED C# BEHAVIOR:** All attract presentations are silent.
  Pending demonstration/output audio is cleared when attract mode begins or
  resumes. Starting a real game clears pending attract audio and restores
  normal gameplay output. Existing gameplay effects and audio processing are
  unchanged.
- **MANUAL ACCEPTANCE — PASS (2026-12-19):** Neal verified immediate attract
  startup, the four-recording loop, Start interruption, post-game initials
  qualification and entry, silent demonstrations, restoration of gameplay
  audio, post-game return to attract, the rendered title, natural title
  completion, three-second final white-title hold, PRESS START overlay,
  representative recording/playback, speed and invincibility options, and no
  observed gameplay regressions. This does not claim every command-line
  option or combination was tested. Manual acceptance is complete; no
  additional gameplay testing is requested.
- **DEFERRED:** Randomly selected recordings, adaptive Test Player demos,
  machine-learning self-play, a shared C#/MAME autonomous controller, and
  leaderboard score dates remain separate work. Enemy-firing timing
  investigation is closed for now; the accepted 20 Hz production cadence is
  unchanged.

### Adaptive Test Player attract demonstration (manually accepted 2026-12-26)

- **PROJECT IMPLEMENTATION DECISION:** The attract demonstration uses a fresh
  adaptive Test Player session for each cycle. Its starting level is selected
  independently and randomly from 1-16, with repeated selections permitted.
  This replaces the prior attract-specific recording catalog; it is not
  presented as original arcade ROM behavior.
- **NORMAL GAMEPLAY / PROJECT DECISION:** Normal production rules apply,
  including damage, death, Game Over, scoring, enemy behavior, and natural
  progression. Invincibility remains disabled. There is no runtime gameplay
  timeout, automatic recovery for a stalled demonstration, or change to the
  adaptive controller strategy.
- **TRANSITION HANDOFF:** A successful demonstration completes the selected
  level, the full tube exit, and the next-level approach. It renders the
  Blaster's destination arrival without advancing destination-level active
  gameplay, then uses the existing black interval and leaderboard sequence.
- **PRESERVED BEHAVIOR:** Existing coin/start interruption, attract audio
  sessions, title presentation, leaderboard presentation, and transition
  rendering remain unchanged. Ordinary recording/playback support remains
  available outside this attract-specific path.
- **VALIDATION / ACCEPTANCE:** The 2026-12-25 implementation validation passed
  134 focused tests, covered every supported starting level, and passed a
  zero-warning Release build. **MANUAL ACCEPTANCE: PASSED** (2026-12-26);
  Neal reported: "The implementation is perfect. It works as expected."

### Game Over tube placement (manually accepted 2026-12-18)

- **CORRECTION:** A legacy Level 6 Game Over state exception had substituted a
  different projection and local-scale path. The exception was removed, so
  `GameOverPresentation`, `GameOverAnimation`, and terminal `GameOver` preserve
  the accepted active-gameplay tube transform.
- **REUSABLE-SHAPE BOUNDARY:** The correction uses the canonical-shape production
  projection path; it does not add Level 6 offsets or retune geometry.
- **MANUAL ACCEPTANCE — PASS:** Neal confirmed Levels 1-16 and the additional
  repeated-Shape-6 levels 22, 38, 54, 70, and 86. The defect is corrected and
  no further Game Over tube-placement work is required. This is not a claim
  that every production level was individually tested.

### Eggs and Level 1 wave accounting

- **REFERENCE VERIFIED** — “Egg” is Incitti's name for a small incoming
  precursor point, not an egg-shaped enemy. It starts beyond the far end of the
  tube, moves while waiting, approaches the web, and hatches at the web into an
  enemy.
- **REFERENCE VERIFIED** — The Level 1 supply is ten enemy units. Four Eggs
  are released initially, reserve Eggs are released over time, no more than
  four active Eggs are maintained, and at most two are approaching/hatching.
  Hatching converts an existing unit; it does not create another enemy.
- **PROJECT DECISION** — The C# release lanes and direction choices are
  deterministic to make the current Level 1 simulation repeatable. This is not
  a claim that the arcade uses the same fixed sequence.
- **PROJECT DECISION** — Enemy-unit outcomes remain distinct: kill-scored
  destruction, existing natural/escaped outcomes where applicable, and
  non-kill all-rim clearing. A rim-cleared unit is not a destroyed enemy and
  awards no kill score. The recreation can begin exit when incoming/reserve
  Eggs are exhausted and every remaining qualifying enemy reaches the rim;
  otherwise units must resolve through their ordinary outcomes. This
  accounting describes the recreation and does not establish hidden arcade
  accounting.

### Late-wave hurry-up

- **REFERENCE VERIFIED** — Incitti latches `rimit` when reserve Eggs and active
  Eggs are exhausted, active enemies remain, and at least one active enemy is
  below the rim. Its decision follows Egg and enemy updates. It remains set
  through ordinary life conversion and clears on new-level setup.
- **PROJECT DECISION** — The recreation evaluates that trigger after hatching,
  enemy updates and player-collision checks, before its final completion check.
  Enemy updates on the trigger tick use the previous latch; the next active
  tick uses hurry-up. If a collision starts PlayerDying during those checks,
  remaining same-tick Hurry-Up/all-rim/completion processing is skipped.
  An already latched value survives the death freeze and fresh-Egg
  reconstruction. Full game restart or replay initialization clears it. These
  exact C# timing and lifecycle rules are not arcade-verified by manual
  gameplay.
- **DEVELOPMENT ONLY** — Hurry-up is enabled only in the existing direct-hatched
  Fuseball and Pulsar scenarios. Normal Level 1, Spiker and Tanker scenarios
  remain unchanged; these artificial waves do not establish Atari composition.
- **PROJECT DECISION** — Hurry-up awards no points, increments no destroyed
  count, removes or resolves no enemies, and does not alter Egg/accounting
  totals. With Egg sources exhausted, a below-rim Fuseball or Pulsar continues
  to trigger the existing Hurry-Up behavior; when every remaining qualifying
  enemy reaches the rim, all-rim completion takes precedence and begins exit.
  The recreation evaluates all-rim after enemy updates and player-collision
  checks, before Hurry-Up latching and its final kill-all check. This exact
  evaluation order is a **PROJECT DECISION** informed by the reference source,
  not a measured arcade tick/order.

### Completion and tube exit

- **PROJECT DECISION — ordinary-exit lane control correction (2026-11-03)** —
  Actual `ExitZoom` travel on Levels 1-3 polls spinner, keyboard and controller
  input and uses the same normal player movement path as the working Level 4-5
  Spike exit. Ordinary `ExitDelay` remains frozen; firing gates are unchanged.
  The existing 21-update delay, 124-update travel, projection progression and
  successful between-level approach handoff are unchanged. Avoid Spikes
  waiting, Spike collision/reversal/retry and Spike firing/scoring are unchanged.
  Automated coverage passes. Neal manually accepted the C# correction on
  2026-11-03: lane changes work during actual tube-exit travel on every
  implemented Level 1-5, including corrected ordinary exits on Levels 1-3 and
  the previously working Spike/Avoid Spikes exits on Levels 4-5. No new
  gameplay issue was observed. This is C# acceptance, not new arcade verification.
- **ARCADE VERIFIED** — Neal manually confirmed the broad all-rim behavior in
  all five existing scenarios: ordinary Level 1 (`--lives 10`),
  `--fuseball-test --lives 10`, `--pulsar-test --lives 10`,
  `--tanker-test --lives 10`, and `--spiker-test --lives 10`. In each tested
  scenario, after incoming Eggs were exhausted and all remaining enemies
  reached the rim, those enemies disappeared and Blaster exit began; individual
  kills of those rim enemies were not required. The scenarios passed with no
  new gameplay problem or regression reported. These development compositions
  do not establish authentic arcade wave composition.
- **REFERENCE VERIFIED** — Incitti's source gates the rim-clear path on
  exhausted reserve Eggs and an empty active Egg list, then starts exit when
  either no enemies remain or every listed enemy-type baddie has post-update
  height at least 400. Its predicate is height-based rather than
  animation-state-based; spikes, bullets, and Eggs are handled separately.
  This source behavior does not establish the exact arcade qualification.
- **PROJECT DECISION** — The current C# implementation checks post-update
  `Height >= Level.Depth` for each qualifying active enemy. The exact numeric
  threshold (currently 400) and state qualification are not arcade-verified;
  Neal did not measure timer ticks or exact numeric timing. Player collision
  is processed before rim-clear qualification. Rim-cleared enemies receive no
  kill score and do not increment the kill-only destroyed count. Exact
  evaluation order, pending Super Zapper timer handling, internal accounting,
  collision simultaneity, and Spike-retry accounting remain
  **REFERENCE VERIFIED / PROJECT DECISION** policies unless separately
  observed.
- **ARCADE VERIFIED** — Neal manually confirmed the broad observable
  successful Level 1 exit followed by automatic engagement with square Level
  2, without a Level Complete/R pause. The qualitative Level 2
  square/canflip behavior previously validated in direct access remained
  normal during the natural run. This does not establish exact exit/commit
  ticks or internal setup behavior.
- **PROJECT DECISION** — The C# standard Level 1 exit uses its existing exit
  delay and zoom, then installs fresh Level 2 at the successful-travel
  boundary. The exact `Player.Depth < 10` condition, update ordering,
  fresh-runtime replacement, accounting/list/callback cleanup, projection
  reset, player offset and Egg sequencing describe implementation policy;
  they were not measured as Atari internals.
- **HISTORICAL PROJECT DECISION (before C4)** — Natural Level 2 completion
  was terminal and displayed “LEVEL 2 COMPLETE / NEXT LEVEL NOT IMPLEMENTED
  / PRESS R TO START A NEW
  CAMPAIGN.” R starts a new Level 1 campaign and resets score. Direct
  `--level3-test` access to the mixed Level 3 configuration is **DEVELOPMENT
  ONLY**. This superseded Level 2 policy was a recreation decision, not a
  claim that Atari Level 2 is terminal.
- **ARCADE VERIFIED** — In the natural transition run, Neal observed Level 2
  start with four visible Eggs and the 12-unit wave, score and current lives
  carried, and Super Zapper restored to two usable charges. Previously
  validated square/canflip behavior remained normal and no regression was
  observed. This validates observable outcomes, not exact Egg sequencing or
  the internal timing of the charge/flash reset.
- **PROJECT DECISION** — The C# implementation resets Super Zapper to two
  charges and clears its flash as part of fresh Level 2 initialization. The
  exact reset timing and flash-reset behavior are implementation policy, not
  newly established Atari facts.
- **DEVELOPMENT ONLY** — The Spiker scenario adds a spike-avoidance interval
  and can reverse/retry the exit after a spike collision. This is not part of
  the standard Level 1 clear sequence.
- **ARCADE VERIFIED** — In Neal's manual validation of the isolated,
  **DEVELOPMENT ONLY** `--pulsar-test` scenario, destroying all Pulsars
  permits the established tube-exit sequence. This does not establish an
  authentic all-Pulsar Atari wave.

### Super Zapper

- **ARCADE VERIFIED** — Neal manually validated Super Zapper use in all five
  existing scenarios: ordinary Level 1 (`--lives 10`), `--spiker-test`,
  `--tanker-test`, `--fuseball-test`, and `--pulsar-test`. Super Zapper use
  succeeded in each scenario and no Super Zapper-specific regression was
  observed. This records the observed play-through result; it does not
  validate exact internal selection comparisons, timer values, accounting,
  or measured timing constants. The scenario flags remain **DEVELOPMENT ONLY**
  compositions.
- **REFERENCE VERIFIED** — Incitti's target-selection comparisons, accepted
  target delays (4, 6, 8, and onward for all-target use; 4 for single-target
  use), exact timer/update ordering, eight-update stillborn Tanker cargo
  timers, and 60-step flash lifetime are source-derived. Neal did not measure
  these exact values during manual validation.
- **PROJECT DECISION** — Hidden cargo identities, delayed activation,
  accounting conservation, and completion blocking are recreation mechanics.
  Automated tests establish those C# invariants, not arcade-visible proof.
- **PROJECT DECISION** — In the C# all-rim path, a pending Super Zapper target
  that is still active when rim clearing commits is removed without its later
  kill score. A zap that resolves before that check follows its ordinary
  resolution path. Neal did not validate or measure this timer precedence;
  exact timer/update ordering remains source-derived or a recreation policy.
- **PROJECT DECISION** — For all-rim completion, a Tanker or cargo unit can
  receive a non-kill rim-clear outcome, distinct from a destroyed original
  Tanker, a naturally escaped original, or kill-resolved cargo. Neal's
  scenario validation confirms the visible broad all-rim result, not these
  hidden outcome categories or their accounting.

#### Accepted color presentation (2026-11-05)

- **MANUAL ACCEPTANCE: PASS** — Neal manually tested the corrected Super
  Zapper visual presentation and reports that it is very good. No further
  visual or gameplay changes are needed.
- **ROM-BACKED** — While `zap_running` is positive, unoccupied longitudinal
  rails use `phase = timectr & 7`, `index = phase == 7 ? 1 : phase`, producing
  the repeating slot sequence `0,1,2,3,4,5,6,1`. This uses the free-running
  global time-counter phase; activation does not restart the cycle, so the
  first visible slot depends on the current phase. Pulsar lane handling wins
  first, occupied Blaster boundaries remain slot 1, and other longitudinal
  rails receive the active Super Zapper slot. Near/far circumferential rim
  connections retain normal slot 6. Player and enemies retain their ordinary
  colors, and normal rail colors return when the presentation becomes inactive.
  Both successful Super Zapper presentations use this same color rule.
- **PROJECT TRANSLATIONS** — C# maps slots 0-6 to existing white, palette-0
  Blaster yellow, green, red, cyan, magenta and blue. The available ROM
  listing omits the packed palette bytes at `$c1fd` as `.chunk 8`; exact Atari
  RGB output remains UNKNOWN. These C# hues are project translations, not
  literal ROM-derived RGB values.
- **PROJECT DECISION** — The accepted C# presentation envelope and Super
  Zapper gameplay semantics are unchanged; this is a visual-fidelity
  correction only.

## 3. Flippers

### Entry and movement

- **REFERENCE VERIFIED** — A Level 1 Flipper hatches at the far end of a lane
  and climbs toward the rim without changing lanes in mid-tube. At the rim it
  pauses, then pivots between adjacent rim lanes while pursuing the Blaster.
  Incitti's relevant reference values are a climb increment of 2, a 24-update
  rim pause, and an 8-degree pivot increment. These exact values have not been
  validated against arcade timing.
- **REFERENCE VERIFIED** — Incitti accepts shots on the Flipper's `OnEdge`
  within the strict band `0 < FlipperHeight - ShotHeight < 16`, awarding
  150 points. Its lane is assigned to the destination when a pivot starts.
- **ARCADE VERIFIED (closed rims only)** — For Flippers on the currently
  implemented closed-rim Levels 1-5, once pursuit direction is established it
  does not reverse merely because the Blaster crosses behind and makes the
  opposite route shorter. The observation verifies persistence, not the hidden
  direction-selection implementation or exact selection tick, and does not
  establish a universal rule for later levels.
- **PROJECT DECISION** — C# Flippers, including Tanker cargo, store rim pursuit
  direction separately from any below-rim route direction. The first rim
  destination on current closed-rim geometries uses the existing player-relative
  selection; later rim destinations retain that direction until the enemy is
  destroyed or replaced. Fresh Eggs/hatches, cargo reconstruction, new levels
  and restarts create new enemy instances and therefore start without stale
  pursuit   state. Future open-tube endpoints may legitimately require reversal.
  At the time of this earlier checkpoint, Level 8 topology-aware endpoint
  handling was a project translation still pending manual acceptance; the
  accepted result is documented in the Level 8 section below. This does not
  establish a universal later-level rule.
- **PROJECT DECISION** — The recreation keeps Flippers shootable in their
  lane while climbing or paused and from either participating lane throughout
  a transition. Two-lane shot acceptance is not literal Incitti ownership.

### Level 2 below-rim lane changes

- **ARCADE VERIFIED** — Displayed Level 2 permits Flippers to change lanes
  while below the rim. On 2026-10-31, Neal manually tested the isolated B2
  scenario and found its broad below-rim lane-changing behavior consistent
  with Atari Level 2.
- **ARCADE VERIFIED** — Moving the Blaster during an already-active
  transition does not visibly retarget it halfway through. Later transitions
  may respond to the Blaster's then-current position. This qualitative
  observation does not establish exact player-sampling points or tick timing.
- **ARCADE VERIFIED** — Below-rim transition geometry itself is not lethal
  to the Blaster, even when it visually crosses the Blaster. Straight-side
  and corner transitions appeared mechanically correct; no snapping or
  wrong-lane landing was observed. Rim pursuit and the previously validated
  completed-pivot collision behavior remained normal.

### Directed enemy pivots and C1/C1.5 manual validation

- **PROJECT TRANSLATION / MANUALLY ACCEPTED (2026-12-30 open-tube correction)**
  — Production C# Levels 9 and 10 previously selected the exterior complement
  of the intended Flipper pivot in some directed lane transitions. Source
  geometry establishes that the correction uses the winding of each open
  tube's implicit closed outline to choose the interior spatial sweep. The
  implicit closing chord remains non-playable and is not added to the modeled
  tube. Continuous-tube winding and the established Level 16 ROM shared-center
  path remain unchanged. This correction is a project geometry translation;
  it is not independently claimed as arcade-verified.
- **AUTOMATED VALIDATION (HISTORICAL, NOT RERUN FOR CLOSEOUT)** — The
  implementation report records 39/39 focused correction tests and 191/191
  affected/shared regressions passing, including Levels 9 and 10 in both
  directions, below-rim and rim transitions, complete rendered Flipper
  geometry, representative open Levels 8/11/14/15, and closed Levels 12/16.
  The fresh non-incremental Release build passed with zero warnings and
  errors. A broader Debug run was canceled after more than nine minutes and
  recorded unrelated failures; it is not classified as a passing full suite.
- **NEAL MANUAL ACCEPTANCE (2026-12-30)** — Neal states: "I have tested it,
  and the issues have been corrected. I also had the test player test all 16
  levels. I did not see any further problems. This passes and no further
  changes are needed." The previously incorrect Levels 9 and 10 Flipper
  rotation is accepted as corrected. Test Player coverage exercised Levels
  1-16 without further observed problems; this does not claim that Neal
  manually played every level. Movement programs, lane selection, timing,
  geometry and presentation otherwise remain accepted and unchanged.

- **ARCADE VERIFIED** — Neal's 2026-10-31 manual validation of the C1/C1.5
  correction confirmed that Flippers swing inward through the tube/web on
  normal Level 1, Level 2 square, and the Level 3 plus-board geometry
  diagnostic. On the plus board, 90-degree convex and full 270-degree reflex
  pivots swing inward; the reflex route takes the long route rather than the
  opposite 90-degree shortcut. The 180-degree transitions looked sensible,
  Flippers landed on the intended lane, and no outward arc, strange tube
  crossing, snapping or crash was observed. The longer 270-degree transition
  retains the observed opportunity to shoot or move underneath. These are
  observed outcomes, not claims about Atari's internal pivot representation
  or exact tick timing.
- **ARCADE VERIFIED** — In the isolated Pulsar diagnostic, Neal observed
  inward lane changes through the web, sensible direction, and transition
  duration that varied with geometry rather than appearing constant. Pulsing
  and its hazard remained normal; no unrelated regression or crash was
  observed. This does not establish exact Pulsar rates, pauses or timer values.
- **DEVELOPMENT ONLY** — `--pulsar-cycle-ms`, `--pulsar-hazard-ms`, and
  `--pulsar-audio-rate` are optional runtime diagnostic overrides for direct
  starts at production Levels 17-99 and Level 200. They do not alter normal
  production defaults or enemy/wave configuration and remain attached to the
  live session through natural progression. Playback restores them from
  effective fixed-step recording metadata and rejects repeated CLI overrides.
- **ARCADE VERIFIED** — In the Tanker diagnostic, ordinary Tanker destruction
  released two live cargo Flippers on distinct non-Tanker lanes. Their
  established outward lane route remained correct while their visible pivots
  swung inward; below-rim direction remained stable, and rim arrival and
  subsequent behavior looked correct. Neal observed no new collision problem
  or crash. The exact intermediate Atari lane sequence and timing remain
  unknown.
- **ARCADE VERIFIED** — In the Level 3 diagnostic, Neal reported that Blaster
  direction and movement felt correct while observing the enemy-pivot fix.
  This does not establish exact Blaster sensitivity or timing and does not
  apply the enemy pivot rule to the Blaster.
- **PROJECT DECISION** — Destination lane/direction, full directed
  sweep/duration, and spatial pivot side are separate properties in this
  recreation. A required 270-degree route retains its full directed sweep and
  duration while its visible enemy arc swings inward; the spatial correction
  must not replace it with a 90-degree shortcut. This is an implementation
  representation, not a claim that the arcade uses the same data model.
- **REFERENCE VERIFIED** — Incitti disables `canflip` only at zero-based
  level 0 and enables it thereafter. Its ordinary Level 2 path adds 2 height
  on the first climb, enters an initially zero pause, attempts firing, then
  chooses direction relative to the current player lane. The next pause
  update adds 1 height and begins an adjacent turn. Below-rim direction stays
  latched across turns and pauses. At the rim, Incitti's Flipper calls
  `FindShortDir` again at each pause expiry before stepping to the next lane;
  this literal source behavior differs from Neal's arcade-verified persistence
  observation.
- **REFERENCE VERIFIED** — Source-derived Level 2 tuning is an 8-degree
  turn increment, 21-update below-rim pause and 24-update rim pause. Turning
  adds 2 height and below-rim pauses add 1. Exact random/tie behavior,
  random-call ordering, state decisions, transition boundaries, height
  increments and numeric shot band were not manually measured and are not
  arcade-verified by this run.
- **PROJECT DECISION** — B1/B2 use square endpoint hinges with radial
  correction for the rounded source segment lengths, clamp height at the rim,
  anchor active rendering to the source lane and commit the destination on
  completion. This math and internal Flipper representation do not describe
  observed arcade internals. Two-lane shot acceptance, shot-before-player
  collision ordering and exact collision/state boundaries remain recreation
  policy where the manual run did not distinguish them.
- **DEVELOPMENT ONLY** — `--level2-test` remains direct Level 2 access and
  replays that scenario; it does not select or advance a campaign. The square
  configuration and B1/B2 behavior are shared with natural Level 2. Automated
  tests establish C# lifecycle and accounting contracts, not arcade facts.
  Neal reported no B2 crash, and the B1 completed-pivot renderer crash did
  not recur; this is scenario stability evidence, not proof of arcade
  geometry or internal implementation.

### Player collision

- **ARCADE VERIFIED** — A rim Flipper does not kill merely because it visually
  overlaps the Blaster during its visible pivot. It becomes lethal when the
  pivot completes into the lane currently occupied by the Blaster. Destroying
  it before that completion saves the Blaster.
- **REFERENCE VERIFIED** — A climbing Flipper that reaches the rim directly
  in the Blaster's lane is lethal at that arrival. This is distinct from the
  observed pivot rule above. The C# behavior was corrected after reference
  review; the direct-arrival case has not been separately established here as
  an arcade observation.
- **PROJECT DECISION** — Shot-versus-Flipper checks precede Flipper-to-player
  collision in the recreation. A shot that destroys a Flipper on the otherwise
  lethal update prevents that Flipper from also costing a life.

### Manual arcade validation

- **ARCADE VERIFIED** — In the ordinary Level 1 scenario, Flippers travel
  directly up their lanes without reacting to Blaster left/right movement
  below the rim, then begin pursuing the Blaster after reaching rim behavior.
- **ARCADE VERIFIED** — Tanker-released cargo Flippers do not dynamically
  follow Blaster movement while traveling below the rim.

### Rim pursuit direction correction

- **ARCADE VERIFIED (closed rims only)** — Neal manually accepted persistent
  pursuit direction for the currently implemented closed-rim Levels 1-5: a
  Flipper does not reverse merely because the Blaster moves behind it and the
  opposite route becomes shorter. This does not establish a universal rule
  across later difficulty levels.
- **OPEN-RIM NOTE** — Physical endpoints on open/unconnected tubes can
  legitimately require reversal. Neal's earlier recollection of Level 8 as
  open and V-shaped is not the geometry evidence; the later candidate uses
  local Rev 2 ROM data; Neal later manually accepted the Level 8 endpoint
  behavior as documented in its production section. Do not extend the
  closed-rim pursuit latch to unspecified later levels.
- **REFERENCE VERIFIED** — Incitti's Fuseball has separate lateral movement
  and vertical excursions; its direction can change on a probabilistic
  lateral update. Tankers climb and release cargo but do not chase on the rim.
  Spikers build and retreat on their lane. These three types have no
  rim-pursuit direction latch in C#.
- **PROJECT DECISION** — C# Tanker cargo retains its outward below-rim lane
  route, then uses the Flipper rim-pursuit latch after arrival. Cargo's initial
  release direction and later player-pursuit direction are distinct state.

### Rim pursuit speed calibration and manual acceptance (2026-11-05)

**ARCADE/MANUAL ACCEPTED:** Neal manually tested the normal 2.5-calibrated
rim-pursuit behavior across implemented Levels 1-7 and reported that the
levels feel right. The calibration materially corrects the original
stationary-defense problem: camping in one rim lane and single-tapping or
holding Fire no longer makes it extremely easy to destroy nearly every
Flipper after rim arrival. Chasing Flippers create meaningful pressure, so
normal spinner movement, awareness and shot timing matter again. Temporary
stationary defense and careful shooting remain useful, and Neal observed no
regression across Levels 1-7. This is perceptual manual acceptance of the
implemented behavior, not proof of hidden arcade internals.

- **PROJECT DECISION / MANUAL CALIBRATION** — The accepted normal C# rim
  angular rate is 2.5 times each level's former configured Flipper turn rate.
  Neal's direct arcade comparison is the authority for choosing 2.5. It is
  not a literal multiplier established by the Atari ROM.
- **ROM-BACKED** — Atari has distinct top-of-tube Flipper processing and
  level-derived top acceleration. This evidence supports a distinct,
  accelerated rim phase but does not establish the C# 2.5 calibration.
- **DEVELOPMENT DIAGNOSTIC** — `--rim-speed <multiplier>` remains available
  around the accepted normal rate. Omitting it and specifying `--rim-speed 1`
  produce identical accepted behavior. `--rim-speed 0.4` approximately
  reproduces the former pre-calibration C# rim rate; other positive finite
  values remain diagnostic multipliers.
- **BOUNDED ROM FINDING** — The traced master-ROM rim-pursuit flow contains no
  explicit one-lane-from-player speed, acceleration, delay, or top-turn-factor
  branch and no special faster adjacent-lane pounce state. The ordinary
  top-rim movement continues until contact in the inspected flow. This bounded
  result does not prove that no such behavior exists elsewhere; geometry,
  directed-pivot angle, contact timing or perception could explain the
  reported pounce.
- **REJECTED EXPERIMENT** — Neal's A/B test found no useful perceptual benefit
  from the player-shot/Flipper contact-ordering experiment and found its shot
  timing/feel subtly wrong. Do not treat that experiment as accepted behavior
  or restore it. The accepted production ordering remains the behavior from
  baseline `3bebf42cbe9514846ab32bf4c8a12bcfdb048da7`.

The acceptance covers the implemented closed-rim Levels 1-7 only. Open-tube
endpoints on future levels may require different pursuit behavior; do not
extrapolate the closed-rim pursuit rule to them. Rim pause, below-rim movement
(including Level 7's accepted `2-3-2-2-2` route), Flipper and Blaster firing,
player shots, Super Zapper strategy, and all other gameplay behavior remain
unchanged by this calibration.

## 4. Enemy bullets

- **ARCADE/MANUAL ACCEPTED (production Flipper firing)** — Neal observed that
  Level 1 Flippers fire while climbing, with reasonably sparse shots, no
  machine-gun behavior or obvious bullet flood, and one bullet sound per
  actual shot. In Level 2 they continue normal below-rim lane changing, visibly
  fire before reaching the rim, and do not leave the entire level silent.
  Lane transitions may temporarily block emission but do not cause prolonged
  firing droughts; individual Flippers generally produce only a small number
  of shots. In Levels 3-5, ordinary and Tanker-released cargo Flippers fire
  sensibly, Tanker firing remains normal, and shared enemy-shot pressure
  prevents excessive bullet volume. Flipper movement, geometry, directed
  pivots, rim pursuit, death/re-entry, progression, and Level 5 behavior
  remain unchanged. No new issues were observed. This is Neal's visible
  gameplay acceptance, not manual verification of numeric ROM constants.
- **SHARED FIRING CLOSEOUT — 2026-12-15 / MANUAL ACCEPTANCE — PASS** — Neal
  manually accepted the shared enemy-firing correction. He reported no new bugs
  and no observed regressions, and rated the resulting firing behavior as
  improved compared with the beginning of the Tanker/Flipper firing
  investigation. Exact MAME frequency or statistical equivalence remains
  unquantified and is not claimed.
- **REFERENCE VERIFIED (Atari ROM)** — The global `enm_shoot` phase runs after
  enemy movement and existing-shot movement. A newly initialized enemy has
  `shot_delay = 0`; eligible enemies decrement it before the between-segments
  check. Thus lane changing advances the timer but blocks emission, and an
  expired delay remains ready until the transition ends. Successful shots
  alone reload the per-level holdoff (80/77/74/71/68 ticks on displayed Levels
  1-5). Medium/default active-shot capacities are 2/2/2/3/4. The chance table
  accepts a random byte greater than or equal to thresholds 00/E0/F0/FA/FF for
  0/1/2/3/4 active shots. These source facts are anchored at `enm_shoot`
  `$a2a5-$a303`, the normal gameplay call sequence `$9717-$9723`, and enemy
  initialization `$9977-$9979` in
  `Reference/arcade/Tempest Rom Source code.md`.
- **PROJECT DECISION (C# approximation)** — Natural production Levels 1-5
  use a separate `TempestGame` Flipper-fire phase after movement. Flipper
  movement does not create bullets. `Height <= 343` approximates the ROM
  `enemy_along >= $30` cutoff by mapping arcade `$f0/$10` to C# entry/rim
  heights 0/400; exact coordinate equivalence is unavailable. Successful
  shots reuse `EnemyBullet`, its established travel/collision/scoring/rendering
  behavior, and emit `AudioEvent.EnemyBullet` once.
- **PROJECT DECISION (Tanker boundary)** — Existing C# Tanker firing is
  unchanged. Tanker-created bullets share the global active-shot count used
  by Flipper probability and capacity. Exact arcade Tanker firing integration
  remains deferred.
- **REFERENCE VERIFIED (Incitti divergence)** — The former C#/Incitti-derived
  movement-state firing countdown advanced only in selected Flipper states,
  starving below-rim Level 2 lane changes and allowing a silent level. This
  differs from the ROM's separate global firing phase and Neal's observations;
  finite Flipper ammunition and that countdown are no longer the production
  firing policy.
- **REFERENCE VERIFIED** — Incitti's Spiker (“Spinner” in the source) can
  fire a bullet after a growth-driven retreat decision; its separate firing
  roll is strictly greater than 70. This optional behavior is also not
  arcade-verified.
- **PROJECT DECISION** — Natural progression enables the ROM-derived Flipper
  firing policy on Levels 1-5. `--enemy-bullets-test` remains a development
  seam for isolated scenarios that support it; it does not arm Flippers in
  isolated Tanker or Spiker tests. Bullet hits do not count as enemy kills.
  The recreation clears bullets on life reconstruction and when exit begins.
- **DEVELOPMENT ONLY** — Spiker retreat bullets require the Spiker and enemy
  bullet test options together in the isolated Spiker wave. Isolated
  `--tanker-test` bullets require the enemy-bullet option; production-shaped
  Tanker bullets in direct `--level3-test` and the Level 4 candidate are
  visible without it. Neither development route establishes unknown arcade
  firing probabilities or timers.

## 5. Spikers and spikes

- **REFERENCE VERIFIED** — The reference calls the Spiker a “Spinner.” It
  builds a persistent spike in its lane, then retreats. A retreat returns a
  pending enemy unit without awarding a kill or points. Shooting a Spiker
  awards 50 points. Shooting a spike shortens it by 10 and awards 1 point;
  spikes persist after their builder leaves.
- **REFERENCE VERIFIED** — Incitti's `Egg.PickEnemy` suppresses Spikers when
  `enemiesleft + egg_list.Count() < 4` or `numspinners > 3`; equality at four
  still permits them. The active count includes active enemy units (including
  materialized Tanker cargo and enemies awaiting delayed Super Zapper
  resolution), but not bullets or Spikes. `egg_list.Count()` includes roaming,
  approaching, and hatching Eggs, including the Egg currently hatching.
  Unreleased `eggsleft` reserve is separate and excluded. Retreat removes the
  Spiker from `enemiesleft` and returns one unit to `eggsleft`; the later Egg
  hatch invokes the general picker again.
- **ARCADE VERIFIED (visible behavior only)** — Neal observed that endless
  final-Spiker recycling does not match his Atari recollection. This does not
  verify the hidden Egg/identity mechanism by which Atari prevents it.
- **REFERENCE VERIFIED** — Player-shot updates continue through spike
  avoidance, exit zoom, and reverse zoom, except the vortex freeze; the
  reference does not clear in-flight shots when avoidance begins. `Player.Update`
  remains eligible to fire in AvoidSpikes and StartZoom as well as ExitZoom.
  Neal's direct observation above overrides this for new firing during the
  configured Level 4 AvoidSpikes/ExitDelay interval. During zoom/reverse zoom,
  the reference updates only Spike hazards as baddies. A player shot in the
  Spike's lane hits when its depth is below the Spike tip, subtracts 10 height,
  scores 1, and removes the Spike at zero or below. Spike/player collision
  remains lethal in the same lane when the Spike extends beyond the Blaster.
- **REFERENCE VERIFIED** — Spiker speed selection in the source uses a
  fractional/random expression whose precise arcade-equivalent distribution
  is not established.
- **DEVELOPMENT ONLY** — The C# Spiker test wave starts height-60 spikes on
  every lane, uses a fixed Spiker speed of 3, and permits Spikers alongside
  Flippers on the existing Level 1 tube. Spikes do not count as enemies and
  do not block this scenario's wave-clear test. These choices do not describe
  authentic Level 1 or later-level composition.
- **REFERENCE VERIFIED (D1 source findings)** — The Level 4 production
  configuration uses the source binoculars board, 17-unit original supply,
  Flipper/Tanker/Spiker eligibility, and one starting height-60 Spike on each
  lane. Incitti identifies Spikers as enemies; persistent Spikes are separate
  hazards and do not count as enemy supply.
- **PROJECT DECISION (D2)** — Natural progression and the direct diagnostic
  share the accepted Level 4 configuration and gameplay.
- **PROJECT DECISION (D1 correction)** — C# retreat preserves the same
  unresolved original ID and clears its selected runtime type so the returned
  Egg re-enters the source-backed general picker. Spike-exit shots resolve
  against persistent Spikes only; hits do not alter enemy or identity
  accounting. Automated tests cover the strict selection boundary, retreat
  and re-hatch, exact Spike damage/scoring, depletion, exit collision
  prevention, and the warning's configured visibility boundary. Neal manually
  accepted the late-wave Spiker behavior. Post-death Spike shooting after
  reconstruction and long-Spike collision during sustained exit fire are
  manually accepted visible behavior; the four-update cooldown and swept
  collision remain C# project decisions. This does not verify the hidden Atari
  identity mechanism.
- **PROJECT TRANSLATION / MANUALLY ACCEPTED (2026-12-30 projectile speed)** —
  A Spiker projectile preserves an already-faster configured projectile rate;
  otherwise its rate is the firing Spiker's speed plus one host unit per
  update. This guarantees positive relative rimward movement without retuning
  already-faster shared rates or other enemy species. The one-unit value is
  not a measured arcade speed and does not claim exact arcade timing.
  Production firing and growth-retreat firing both use the rule. Projectile
  lane, height, owner/origin telemetry, and survival after the firing Spiker
  disappears remain unchanged.
- **PROJECT TRANSLATION / MANUALLY ACCEPTED (2026-12-30 lane reentry)** —
  Eligible lower-level Spiker reentry makes one fresh inclusive random lane
  selection. Selecting the prior lane again remains valid. Existing
  higher-level lane-cycle behavior is unchanged. Neal's overall correction
  acceptance includes the automated lane-reentry result without claiming
  manual verification of every random outcome.
- **ACCEPTED UNRESOLVED LIMITATION (2026-12-30)** — Neal rarely observes a
  projectile near the bottom without a visibly firing actor. A projectile can
  legitimately survive its firing Spiker, but this does not conclusively
  explain every observation. The issue is rare and accepted as non-blocking;
  no suppression or ownership change is made. Further investigation is
  deferred and unscheduled.
- **PROJECT DECISION** — In the development scenario, spikes remain visible
  and hazardous after their Spiker retreats or the Blaster loses a life.
  Arcade timing and feel for growth, retreat, spike damage, and exit avoidance
  remain unverified.
- **DEVELOPMENT ONLY / PROJECT DECISION** — Spike hazards are separate from
  enemy all-rim qualification and remain available during the existing Spiker
  exit behavior. Their exact interaction with rim clearing, reverse, and retry
  accounting is not established by Neal's all-rim observations.

## 6. Tankers and cargo Flippers

- **ARCADE VERIFIED** — Neal's Atari observation is that Tankers fire
  individual shots at intervals and at least two can occur before the
  release/rim area. In the 2026-10-31 C2 manual validation, Neal observed one
  uninterrupted recreation Tanker naturally fire two individual, separated
  shots before release, matching that expectation. The carrier kept climbing,
  with no firing burst at release; existing bullets survived carrier release
  or destruction. Cargo, Super Zapper and input remained normal, with no
  unrelated regression. The silent control remained silent. This validates
  observable capability only, not exactly two shots for every Tanker.
  Exact Atari ammunition, initial delay, probability, interval, cutoff and
  per-Tanker shot count remain unknown; source constants are not promoted.
- **REFERENCE VERIFIED** — The Incitti Tanker can carry two Flippers. It
  climbs on a lane and releases live cargo either naturally near the rim or
  when destroyed by a player shot. A shot destruction awards 200 points;
  natural release awards no Tanker kill score. Incitti creates each child in a
  mandatory initial pivot toward the Tanker's former lane. These source rules
  describe Incitti, not necessarily Atari Tanker behavior.
- **ARCADE VERIFIED** — When a player shot destroys a Tanker, the Tanker is
  destroyed but both released cargo Flippers survive and appear in two
  different lanes other than the Tanker's former lane. This ordinary shot
  release produces live cargo, distinct from the Super Zapper's delayed
  Tanker resolution and stillborn cargo path described below. The final
  observed recreation behavior is two live children emerging in distinct
  non-Tanker lanes; the exact intermediate Atari lane sequence is not
  established.
- **ARCADE VERIFIED** — In Neal's manual test, another player shot already
  traveling through the tube when the Tanker was shot caused no unusual cargo
  behavior.
- **PROJECT DECISION** — The recreation uses deterministic outward initial
  pivots to produce the observed two-live-child, distinct non-Tanker-lane
  result and keep the former Tanker lane clear. Neal's 2026-10-31 manual
  validation confirmed this lane-routing result and separately observed that
  the children's visible pivots swing inward through the web. The route and
  its distinction from pivot side are recreation behavior; the complete
  unseen Atari route remains unknown. Exact pause timing, climb increments,
  and Tanker release timing remain unverified.
- **REFERENCE VERIFIED** — The source-derived route has an initial inward
  pivot; this conflicts with Neal's direct arcade observation of the final
  visible release result. Direct arcade evidence takes precedence.
- **REFERENCE VERIFIED** — Super Zapper delayed Tanker resolution uses the
  Tanker cargo path to create stillborn children with delayed resolution.
  Exact timer values and accounting transitions are source/test details, not
  visually verified arcade timing or hidden-ledger behavior.
- **ARCADE VERIFIED** — Neal manually validated Super Zapper use in the
  development Tanker scenario. This scenario-level validation does not by
  itself verify exact stillborn timer duration, internal cargo accounting, or
  delayed-resolution update order.
- **REFERENCE VERIFIED** — Incitti's early-tier Tanker climb expression
  `1.75 + lv / 20` uses integer division. At displayed Level 3 (`lv = 2`),
  this yields 1.75, not 1.85. The recreation uses that literal increment;
  it is not arcade-measured timing.
- **DEVELOPMENT ONLY** — The C# Tanker test scenario creates one deterministic
  Tanker among the ten original enemy units; the other slots hatch as
  Flippers. The test Tanker starts at height 10, uses a fixed 1.75 climb
  increment, and releases cargo after its height passes 385. This is an
  artificial test wave on Level 1 geometry, not normal Level 3 composition.
- **DEVELOPMENT ONLY** — The Tanker scenario tracks its original enemy slot
  separately from released cargo so a life loss can reconstruct unresolved
  units without duplicating resolved units. The optional combined
  `--tanker-test --enemy-bullets-test` mode also arms Tanker bullets. The
  older README description that Tankers do not fire is stale relative to the
  later source-backed combined-mode work.

## 7. Fuseballs

- **REFERENCE VERIFIED** — Incitti Fuseballs move laterally across a lane
  boundary, can wrap or reverse at tube endpoints, and alternate lateral
  travel with climbing or descending excursions. Their shot window excludes
  the outer portions of the lane; a valid hit awards 250 points at the rim,
  increasing by 250-point depth bands up to 1250 at height zero. The 1250
  endpoint is not normally reachable by shooting in the current direct-hatch
  path because shots expire before that collision. The source uses a
  five-color, four-frame vector animation.
- **REFERENCE VERIFIED** — The source increments its lateral counter before
  testing `cnt > 8`, so lateral steps are nine updates apart, not eight. The
  vertical-duration threshold is re-rolled on each update rather than chosen
  once on entry. These exact timings/math have not been validated against
  arcade gameplay.
- **DEVELOPMENT ONLY** — `--fuseball-test` hatches all ten ordinary units
  directly as Fuseballs on the existing tube. It uses the unscaled 3.3 source
  climb term and the existing Egg/accounting/death-reconstruction rules. It is
  not normal level composition.
- **ARCADE VERIFIED** — In manual gameplay of the isolated
  **DEVELOPMENT ONLY** `--fuseball-test` scenario, Neal verified that
  Fuseballs move up and down the lanes, can be shot, and show a score display
  when hit. A Fuseball reaching the rim kills the Blaster when both occupy
  the same lane. After all Fuseballs are destroyed, the Blaster travels down
  the tube through the established exit behavior. These observations do not
  establish authentic all-Fuseball arcade wave composition.
- **REFERENCE VERIFIED** — Exact movement cadence, climb/descent duration,
  numeric collision boundaries, score formula and thresholds, animation frame
  timing, and reference speed remain source-derived; they were not established
  by the manual observations above.
- **ROM-BACKED / PROJECT TRANSLATION — VISUAL ANIMATION:** The tracked Atari
  disassembly contains four Fuseball vector-picture records with changing
  vector presentation; it does not establish the exact arcade animation
  clock. Production previously remained on phase zero because the shared
  counter advanced only in `FuseballTest`. Normal active play now advances
  the existing simulation-tied modulo-16 clock once per step, selecting one
  of the existing four phases by dividing by four. Both legacy and Atari
  presentation use that shared phase. The existing five color groups and
  25-line structure remain unchanged; geometry and colors were not redesigned.
  The cadence is an accepted project translation, not frame-exact Atari timing.
- **PROJECT DECISION — MANUAL ACCEPTANCE:** Neal judged the production
  animation near perfect: its subtle four-phase motion and cadence look
  appropriate during normal play, rather than a rigid shape translating
  through the tube. Movement and gameplay remain normal. Freeze the current
  implementation; no geometry, color, phase-order, cadence, or other Fuseball
  visual-animation tuning is wanted.
- **PROJECT DECISION** — In the implemented all-rim path, Fuseball
  qualification is height-based and does not depend on lateral position or
  action state. The all-rim observation in the Fuseball development scenario
  validates the broad disappearance/exit result, not a numeric cutoff or
  state-specific qualification.
- **ARCADE VERIFIED** — In Neal's hurry-up validation of
  `--fuseball-test --lives 10`, a noticeable late-wave increase in upward
  speed was visible and consistent with his Atari Tempest expectation.
  This validates the observable acceleration, not a measured numeric rate.
- **REFERENCE VERIFIED** — Under `rimit`, Incitti forces climbing at a lateral
  boundary even when the ordinary random result selects descent, and applies
  its existing climb term twice before clamping at the rim. The development
  value 3.3 therefore produces 6.6 per climbing update; neither numeric rate
  nor the exact decision boundary is arcade-verified. Descent speed, lateral
  cadence, collision rules, scoring and animation are unchanged.
- **PROJECT TRANSLATION / ACCEPTED CORRECTION — FUSEBALL RIM CONTACT (2026-12-30):**
  a demonstrated defect could leave a Fuseball in `KillingPlayer` after the
  invincibility diagnostic rejected the fatal Blaster collision, preventing
  ordinary rim movement and retreat. The collision path now calls
  `BeginPlayerKill` only after `KillPlayerFrom` accepts the fatal collision.
  Normal fatal Fuseball contact still enters the existing Blaster death
  lifecycle; an invincible contact leaves the Fuseball in its ordinary movement
  lifecycle, eligible to continue lateral rim movement and retreat. Movement
  timing, descent, death/reconstruction, Flipper rotation, and unrelated
  gameplay are unchanged. This is a correction to collision/lifecycle ordering,
  not a new arcade behavior or timing calibration.
- **MANUAL ACCEPTANCE — FUSEBALL RIM-RETREAT CORRECTION:** Neal reports:
  "I have manually verified that this has been fixed. It now retreats with
  invincibility on and there is a collision with the blaster." This establishes
  manual acceptance of the demonstrated correction, not manual testing of
  every level. Historical automated validation passed the 24 focused
  Fuseball tests, 85 related regression tests, Debug and Release solution
  builds, and `git diff --check`. The full Debug suite was **CANCELED** after
  seven unrelated failures and a subsequent stall; it is not a full-suite pass.

## 8. Pulsars

### Arcade-validated behavior

The following observations were made in the **DEVELOPMENT ONLY** isolated
`--pulsar-test` composition on the existing tube. They validate the observed
Pulsar behavior in that scenario, not an authentic all-Pulsar Atari wave.

- **ARCADE VERIFIED** — Pulsars appear as six-segment zigzags in their lanes.
  They climb and descend, and can pause or transition into neighboring lanes.
- **ARCADE VERIFIED** — During a pulse, the Pulsar appearance changes and the
  affected lane's radial boundaries flash. The affected lane is hazardous to
  the Blaster even when the Pulsar itself is farther down the tube.
- **ARCADE VERIFIED** — Rim contact destroys the Blaster. Pulsars can be shot
  for 200 points.
- **ARCADE VERIFIED** — After a life loss, unresolved Pulsars return through
  the Egg/re-entry behavior while already destroyed Pulsars remain destroyed.
  Destroying all Pulsars allows the established tube-exit sequence.
- **ARCADE VERIFIED** — While a lane is actively pulsing, the near/top rim
  connection spanning that affected lane disappears and returns when the
  pulse ends. Unaffected near/top connections remain visible, and the affected
  lane's radial boundaries continue flashing. Occupying that lane during the
  pulse destroys the Blaster.
- **ARCADE VERIFIED** — In Neal's hurry-up validation of
  `--pulsar-test --lives 10`, the observable late-wave Pulsar behavior appeared
  correct, with no vertical speed increase expected or observed. This does
  not establish an exact top-end decision, random boundary or movement rate.

### Reference behavior and recreation choices

- **REFERENCE VERIFIED** — The current source-derived Pulsar configuration
  uses a decision after 51 updates, a shared 181-update pulse cycle, and
  18-update lane and 14-update rim pauses. The pause values come from the
  source's first Pulsar-eligible level setup (`lv = 16`) and its integer
  arithmetic. They are not arcade-verified timing constants.
- **REFERENCE VERIFIED** — Incitti's `rimit` redirects the top-end choice to
  the lane-pause/flip branch rather than newly selecting descent. It does not
  increase vertical speed: climbing, descending and climbing flips retain
  their one-unit movement term. Existing pauses, lane transfer, flip behavior
  and shared pulse oscillator remain unchanged. These exact source rules are
  distinct from Neal's observable late-wave validation.
- **REFERENCE VERIFIED** — Incitti's Pulsar stores one `dir` field and
  recalculates it with `FindShortDir` on each climbing and descending update.
  Lane-pause transfer uses that value; open tubes reverse it at an endpoint.
  The source has no separate persistent rim-chase field.
- **PROJECT DECISION** — The arcade-verified rim-pursuit persistence rule also
  applies to development-only Pulsars while they continue rim pursuit. C#
  latches direction when a rim lane destination is first selected and clears
  it when the Pulsar chooses to descend. The source's repeated shortest-route
  calculation differs; pulse timing, pulse hazards, and directed geometry are
  unchanged. Pulsars remain development-only before natural Level 17.
- **DEVELOPMENT ONLY** — `--pulsar-test` hatches all ten units directly as
  Pulsars on the closed Level 1 tube, using the source's `lv = 16` movement
  settings. It is not Level 17 composition or progression.
- **PROJECT DECISION** — The recreation freezes Pulsars and the shared pulse
  clock during its 60-update death interval. Incitti advances the relevant
  state during much of its death presentation.
- **PROJECT DECISION** — In the implemented all-rim path, Pulsar qualification
  is height-based and does not depend on pause, flip, pulse, or other action
  state. The all-rim observation in the Pulsar development scenario validates
  the broad disappearance/exit result, not a numeric cutoff or
  state-specific qualification.
- **PROJECT DECISION** — Rendering omits only the affected lane's near/top
  rim connection during its active visual pulse. Neal's arcade observation
  takes precedence over the earlier analysis that assumed the ordinary rim
  lines remained. The recreation does not copy Incitti's broader line
  suppressions where those disagree with the observed arcade presentation.

## 9. Rendering and visual behavior that affects gameplay

- **ARCADE VERIFIED** — Pulsar pulse presentation includes the changed
  six-segment glyph, flashing radial boundaries, and temporary omission of
  only the affected lane's near/top rim connection. This is gameplay-relevant:
  the same lane is lethal during the pulse.

- **PROJECT REQUIREMENT** — one shared Pulsar warning sound represents one
  destructive unsafe phase; no loop or retrigger occurs during the unsafe
  interval, and no sound is played in the safe interval. Fixed-step simulation
  remains authoritative and never uses audio completion for collision or state.
- **PROJECT IMPLEMENTATION** — the reusable audio-preparation architecture keeps
  total cycle, unsafe duration, safe interval, and prepared sample character
  independent. Production Levels outside 17-32 retain their existing audio
  behavior.
- **PROJECT IMPLEMENTATION** — production Levels 17-32 and diagnostic Level
  200 use semantic hazard-duration preparation. Their 16-update/266.666667 ms
  effective hazard uses the original `pulse.wav` unchanged. Non-baseline
  hazards use pitch-preserved in-memory PCM preparation once and reuse the
  resulting bounded voice pool.
- **MANUALLY ACCEPTED / PROJECT CALIBRATION** — Neal passed integrated
  production Level 200 gameplay and listening with the 2000-ms cycle and
  approximately 266.667-ms unsafe interval. SoundTouch.Net 2.3.2 preparation
  retains the accepted recognizable Pulsar character/pitch and has no blocking
  audio/runtime regression. This is manual perceptual acceptance, not an
  arcade-exact waveform or timing claim.
- **MANUALLY ACCEPTED WORKING CALIBRATION** — Level 200's 2000 ms cycle,
  266.667 ms destructive interval, and 1733.333 ms safe interval are working
  settings, not arcade-exact claims.
- **MANUALLY ACCEPTED — LEVELS 17-32** —
  production Levels 17-32 are wired to the same typed 120/16/104 fixed-update
  Pulsar behavior family. They retain their existing per-level supply,
  species selectors and limits, cargo policy, Spike state, movement
  configuration, geometry, palette, and progression identity. The shared
  policy promotes the safe-cycle admission boundary, yellow/white glyph,
  white/green two-update warning phase, transition exclusion, and baseline
  audio preparation. This is a promotion of the manually accepted Level 200
  project calibration, not an arcade-exact timing claim. Neal manually
  play-tested and reported `manual play is OK`. Automated validation is not
  manual gameplay acceptance. Levels 33+ remain unchanged.
- **DEVELOPMENT-ONLY** — `--pulsar-audio-rate` is a post-preparation Raylib
  coupled pitch/rate override. It may intentionally break audio/hazard physical
  alignment; the override never changes fixed-step timing.
- **REFERENCE VERIFIED** — Fuseball's reference visual is a five-color,
  four-frame vector figure. Exact arcade appearance and animation cadence have
  not been independently recorded here.
- **PROJECT DECISION** — The recreation uses projected vector line art for its
  tube and enemies. Automated geometry/render-submission tests do not establish
  native framebuffer output or arcade visual fidelity.
- **ROM-LISTING-BACKED / PROJECT TRANSLATION** — Normal Blaster hits and enemy
  projectile hits use the shared type-0 effect allocator at `$a3d4/$a3d6`.
  The eight records capture lane/depth, advance age by 3 to the threshold 10,
  and replace the greatest-age entry when full (equal-age ties select the
  lowest index). `draw_explosions` `$b79a` combines `(age >> 1) & $fe` with
  type-0 table offset `$00`, selecting graphic-table entries 0, 0, 1, 2 at
  ages 0, 3, 6, 9. These are the single-color-index-0 size-1, size-2, and
  size-3 vector programs at `$14c2`, `$14f8`, and `$1522`. The separate
  `$1b18`…`$1b04` hit-by-shot sequence and `$1b1a` color changes are not the
  common type-0 path. C# maps ROM color index 0 to existing `Color.White` as a
  narrowly scoped project translation; it does not claim an Atari RGB match.
- **PROJECT TRANSLATION** — C# snapshots the
  final lane/depth after confirmed Blaster hits on Flippers (including
  materialized Tanker cargo), Tankers, Spiker bodies, Pulsars, and enemy
  projectiles. Spike erosion, Fuseball/Fuzzball hits, Super Zapper, and player
  death remain outside this type-0 effect. The effect is visual-only: it does
  not enter enemy/projectile collections, collision, score/audio, ledgers, or
  completion checks. C# advances existing effects before shot collision so a
  new age-zero record is drawable; the ROM's ordinary update sequence advances
  a newly created record before drawing. Ages 0 and 3 select the same size-1
  picture, so this preserves the initial visible state with a one-tick
  project-boundary translation. Completion timing is unchanged.
- **NEAL MANUAL ARCADE-FIDELITY ACCEPTANCE (2026-11-08)** — Neal reports that
  the common type-0 explosion looks identical to the arcade game, with correct
  geometry/drawing and perfect animation timing. He paused recorded gameplay
  and used forward/reverse frame stepping to inspect the individual phases.
  This accepts the resulting C# appearance and timing to Neal's satisfaction;
  it does not turn the C# color mapping or perspective conventions into ROM
  facts. Treat the effect as closed and frozen unless a future regression or
  new arcade/ROM evidence justifies revisiting it.
- **DEFERRED** — Fuseball/Fuzzball special destruction and ROM effect types
  2-4 remain a separate investigation and implementation milestone.
- **ROM-LISTING-BACKED — enemy-shot vector rendering (2026-11-12):** The four
  ROM pictures each contain four disconnected lit segments and four
  point-like marks; blank beam movements draw no visible lines, and the
  verified logical geometry and asymmetries are preserved. Global
  modulo-four selection does not establish a real-time frequency.
- **PROJECT TRANSLATION — enemy-shot vector rendering:** The accepted C# phase
  selects one deterministic shared frame, advancing once per four
  `RunOneStep` calls, converts logical Y-up to screen Y-down, applies the
  current normalization/scale, rasterizes each point as one pixel, and keeps
  the rendered color white. These are not ROM-proven cadence, pixel
  dimensions, or RGB values.
- **NEAL MANUAL VISUAL/PLAYABILITY ACCEPTANCE:** Neal accepted the current
  shots as visually good, unobtrusive, and not more difficult to play. A
  possible apparent size difference remains uncertain because the whole
  arcade presentation is also larger; it is not an established discrepancy
  and does not authorize size retuning. No gameplay or
  `EnemyBullet.Rotation` behavior changed. This does not claim pixel-identical
  or exact-size arcade fidelity.
- **PROJECT DECISION** — Fuseball score labels, the current tube projection,
  and the simplified death presentation are recreation choices. They should
  not be interpreted as verified arcade presentation.
- **DEVELOPMENT ONLY** — Spikes remain visible during Spiker exit travel
  because they can still be lethal in that scenario. Other enemy rendering
  during exits is not part of the standard gameplay contract.

## 10. Development-only selectors and scenarios

These controls are test conveniences, not arcade level-selection or composition:

| Option | Development behavior |
|---|---|
| `--level N` | **DEVELOPMENT ONLY:** fresh start at any implemented production level (1–15), continuing ordinary production progression. |
| `--start-level N` | **DEVELOPMENT ONLY:** fresh start restricted to an implemented production campaign level; continues ordinary campaign progression from that level. |
| `--level7-spiker-speed <value>` | **DEVELOPMENT ONLY:** Level 7 Spiker movement calibration override (1.0–3.0 inclusive); playback restores a recorded override rather than accepting a direct override. Normal Level 7 uses the accepted Tanker movement relationship. |
| `--level2-test` | Direct access to the shared closed 16-lane square, supply-12 Flipper-only canflip configuration; terminal development replay, no progression selection. |
| `--level3-geometry-test` | Direct access to the Flipper-only Level 3 plus-board geometry diagnostic; separate from the mixed production-shaped wave. |
| `--level3-test` | Direct graphical access to the existing production-shaped mixed Level 3 configuration; terminal replay without enabling natural progression. Production Tanker bullets are visible without `--enemy-bullets-test`; the natural progression Flipper firing phase is not enabled by this diagnostic alone. |
| `--level4-test` | Direct access to the isolated Level 4 production candidate: binoculars board, 17 original obligations, randomized Flipper/Tanker/Spiker eligibility, persistent starting Spikes, and spike-avoid exit with its configured Avoid Spikes warning; terminal replay without natural progression. Visible behavior manually accepted; no claim of general arcade fidelity. |
| `--level6-test` | Direct access to the production Level 6 triangle, 22-unit Flipper/Tanker/Spiker wave, starting Spikes, Level 6 Avoid Spikes timing, and production Flipper firing; terminal replay without natural progression. DEVELOPMENT ONLY; Level 6 C# gameplay manually accepted, not a claim of general arcade fidelity. |
| `--level7-test` | Direct access to the production Level 7 clover, ROM-backed 20-original Flipper/Tanker/Spiker wave, starting Spikes, `2-3-2-2-2` ordinary and programmed deep-cargo Flipper routes, production firing, and Level 7 Avoid Spikes timing; isolated terminal replay, composes with `--lives`. DEVELOPMENT ONLY; Level 7 gameplay manually accepted, not a claim of general arcade fidelity. |
| `--spiker-test` | Replaces the normal wave with a Spiker/Flipper test wave and height-60 spikes on every lane. |
| `--tanker-test` | Replaces the normal wave with one controlled Tanker plus ordinary Flipper slots and cargo. |
| `--fuseball-test` | Direct-hatches the ten-unit supply as Fuseballs, with source-derived late-wave hurry-up. |
| `--pulsar-test` | Direct-hatches the ten-unit supply as Pulsars, with source-derived late-wave hurry-up. |
| `--enemy-bullets-test` | Enables the development enemy-bullet behavior; combinations with Spiker or Tanker scenarios enable their corresponding source-backed firing paths. |
| `--lives <n>` | Overrides the starting life count for longer development sessions. |
| `--speed <multiplier>` | **DEVELOPMENT / DIAGNOSTIC PROJECT FEATURE:** changes only interactive host-loop pacing from the accepted default 60 FPS; supports 0.25–4.0 inclusive, with target FPS rounded to nearest integer and exact halves away from zero. Per-tick simulation remains unchanged. |
| `--spinner-sensitivity <multiplier>` | **DEVELOPMENT / DIAGNOSTIC / MANUAL-CALIBRATION PROJECT FEATURE:** scales only live horizontal mouse/spinner delta; default 1.0, range 0.1–4.0 inclusive. Recorded input is scaled before recording; playback and input-diagnostic modes reject this option. |
| `--record-gameplay <file>` | Records effective per-tick input for ordinary production gameplay; new files use strict format version 2 and can include `--level`, `--start-level`, `--lives`, `--rim-speed`, `--level7-spiker-speed`, and live `--spinner-sensitivity`. |
| `--playback-file <file>` | Restores production startup identity and seed from a version-1 or version-2 recording; rejects direct-start selectors and simulation overrides. |
| `--export-playback-video <recording> [output.mp4]` | **ACCEPTED DEVELOPMENT / TESTING UTILITY:** deterministically exports silent 960x1280 H.264/YUV420p video at 60 FPS through a hidden Raylib production-renderer context and external FFmpeg. Omitted output uses a same-directory, non-conflicting MP4 name. |

For production starts, both direct-start selectors create a fresh game at the
requested level and continue through the same production progression; both
currently accept Levels 1–15. Neither selector
creates campaign history for skipped levels. Level-specific `--levelN-test`
and other test/scenario options remain separate development diagnostics.

**NEAL MANUAL ACCEPTANCE — PASS (2026-11-23):** Neal verified production
`--start-level` startup at Level 10 and natural continuation through Level 13,
and normal progression from Level 9 through Level 13 with score, lives, and
active presentation carried. Level 13 is accepted for genuine tube identity,
closed-tube gameplay and spinner behavior; normal gameplay and enemy mix;
Tanker behavior/cargo, Spiker and Fuseball behavior, absence of Pulsars,
starting Spikes, firing and Super Zapper; death/re-entry; wave completion;
HUD Level 13; and normal Atari Playing presentation after calibration.
Level 13 was terminal at that acceptance checkpoint. Level 10's
established geometry/raw presentation evidence retains its ROM-backed
classification; its preserved Level-7-like gameplay remains a PROJECT
TRANSLATION, not an arcade-mechanics claim.

Neal manually accepted the original development-only direct-level workflow
and controller exit convenience on 2026-11-06. V has no production action and
Escape/window close remain available. Enter/Return was removed as an
application-exit control by the accepted 2026-12-27 correction, while its
leaderboard initials-confirmation behavior remains. Other controller mappings
are unchanged. These are development controls, not arcade gameplay behavior.

**Observed / unresolved / non-blocking / deferred (2026-11-06):** During
manual testing, the game unexpectedly exited on multiple occasions and the
console ended with `INFO: Window closed successfully`. The initiating event is
unknown; the shutdown message does not establish a cause. A possible controller
interaction is only a hypothesis. Neal noted ordinary Alt, Control, and Shift
events from other controller buttons and wondered whether a combination could
be relevant, but that is not established evidence. This observation was not
investigated, and no logging, mapping changes, or input diagnostics were added
for it. No level or trigger was isolated in this earlier entry; whether it is
related to the separate Level 5 post-death report below is unknown.

The Level 2 and enemy-specific wave options are mutually exclusive. Deterministic random
seams, controlled selection, artificial wave composition, extra lives, and
test-only rendering/collision instrumentation are all **DEVELOPMENT ONLY**.
Passing a simulation test establishes a C# invariant, not arcade fidelity.

`--speed` requests `60 * multiplier` interactive loop iterations per second.
The default and explicit `--speed 1` both preserve the existing 60-FPS target.
The loop remains one simulation step and one draw per ordinary pass, without
catch-up or elapsed-time scaling. Consequently, every tick-driven gameplay
event changes together in wall-clock time while its per-tick amount remains
unchanged. Input sampling and rendering follow the selected loop cadence; a
host that cannot sustain the request runs slower. Audio samples retain normal
rate and pitch. Recording and visible playback accept the option, but
recordings remain tick-indexed and do not store speed. Headless playback
rejects `--speed` and remains unthrottled. This is not Atari functionality,
not a difficulty setting, and not evidence for changing the accepted 1.0
rate.

**MANUALLY ACCEPTED BY NEAL:** Live gameplay and existing recorded-gameplay
files work correctly at slower and faster settings, with no problems reported.
Pause, forward/grouped stepping and reverse scrubbing preserve their existing
simulation-boundary semantics across selected speeds. Faster recorded
playback is especially useful for rapidly inspecting several levels, and the
diagnostic is expected to help test harder future levels. The accepted default
remains 1.0. Neal's subjective observation that approximately 0.95 may feel
slightly closer to his arcade machine is minor and does not justify a default
change; it is not evidence establishing arcade timing.
- **DEVELOPMENT ONLY — C3b manual graphical acceptance (C# behavior only)** —
  Across multiple direct Level 3 runs, Neal accepted the entry/HUD, visible
  production Tanker bullets without `--enemy-bullets-test`, silent default
  ordinary/cargo Flippers, player-shot and natural Tanker cargo release,
  Super Zapper behavior, death/re-entry, and completion/replay. No crashes or
  other observed problems were reported; overall rating: **5/5 —
  "Impressive."** This does not verify hidden identity sets, RNG ordering,
  exact timers/probabilities, or unknown Atari behavior.
- **DEVELOPMENT ONLY** — Neal manually checked that the isolated Pulsar
  scenario does not spawn unrelated enemy types. This validates the test
  scenario's isolation, not authentic arcade wave composition.

### Live spinner/mouse sensitivity diagnostic

`--spinner-sensitivity <multiplier>` is a **DEVELOPMENT / DIAGNOSTIC /
MANUAL-CALIBRATION PROJECT FEATURE**, not Atari ROM behavior, an arcade
difficulty setting, tube geometry, or automatic hardware calibration. It
defaults to `1.0` and accepts finite invariant-culture values from `0.1`
through `4.0`, inclusive. Explicit values are printed once at startup.

The physical USB spinner is observed to provide horizontal mouse movement to
the game. The multiplier is applied only to the live
`Raylib.GetMouseDelta().X` sample before the effective `PlayerInput` reaches
simulation and recording. Ordinary horizontal mouse movement is included;
vertical mouse movement and the wheel are irrelevant. The multiplier changes
magnitude only, preserving clockwise/counter-clockwise movement, closed-tube
wrapping and Level 8 open-endpoint clamping/reversal. Keyboard, controller,
fire and Super Zapper input are unchanged. No clamp, dead zone, smoothing,
filtering or nonlinear response is introduced.

The option is independent of `--speed`, which changes host-loop pacing rather
than mouse-delta magnitude. It does not modify Windows pointer settings or
spinner hardware configuration. Live recordings store the effective scaled
per-tick `MouseDeltaX` without a schema or metadata change. Visible and
headless playback do not rescale recorded values and reject the option;
`--input-diagnostic` also rejects it because that mode does not run gameplay
movement. Historical recordings retain their existing behavior. Manual
physical-spinner calibration is **MANUALLY ACCEPTED BY NEAL**: the feature
works correctly, all manual tests passed, clockwise/counter-clockwise behavior
remains correct, and no blocking gameplay regression was found. Neal manually
tested approximately `0.8` and found it improved control with his physical
spinner. This is a manually observed optional calibration alternative, not a
universal, arcade-verified, ROM-backed, accepted-default, or required hardware
value; the default remains `1.0`. The multiplier does not represent a literal
Atari spinner-count conversion. No further tuning is required for this
milestone.

### Recorded production gameplay files

The original Level 1 record/playback round trip is manually accepted and its
input semantics remain protected: one effective input frame, including
neutral and restart values, is captured for every `RunOneStep`; playback uses
the normal seeded production simulation, preserves tick order, and returns to
live controls exactly when recorded input ends. New recordings can start at an
implemented production Level 1–7 and store the effective starting level,
lives, rim-speed multiplier and initial seed. The level resolves through the
same production catalog used by `--level N`; special test/scenario modes
remain incompatible.

Version 2 retains the `tempest-gameplay-input` identifier and the version-1
seed, duration, frame and input/restart fields. It adds
`StartingDisplayedLevel`, `StartingLives`, and `RimSpeedMultiplier`, and
retains `StartingScenario` with the version-2 value `production`. Strict
unknown-member handling and complete required-field validation remain in
force. Version 1 stays readable with its original schema and means Level 1,
3 lives, rim speed 1.0, and its original seed/frames; version-1 files are not
rewritten. Older builds are not required to read version 2.

The file command grammar is `--record-gameplay <file>` or
`--playback-file <file>`, followed by compatible options. Recording permits
`--level N`, `--lives N`, `--rim-speed N`, `--speed N`,
`--spinner-sensitivity N`, and `--game-over-density N` in any order. Playback
accepts renderer-only `--game-over-density N` and interactive `--speed N`; it rejects `--level`,
`--lives`, `--rim-speed`, `--spinner-sensitivity`, and special scenarios before
opening the game.
Neither renderer density nor interactive speed is part of recording identity.
Defaults are Level 1, 3 lives and rim speed 1.0 plus a generated nonnegative
seed.

The recorded configuration and seed are applied before startup consumes
gameplay randomness. Direct Level 5 uses the accepted production geometry,
starting Spikes, `$53` behavior and ordinary progression to Level 6; the
recording does not create a terminal scenario. The existing campaign
full-game restart remains a fresh Level 1 restart with the effective starting
lives restored and rim speed retained. Save behavior is unchanged: normal
window close only, temporary sibling file, non-overwriting move. Generated
files belong under ignored `Temp/` and are disposable unless deliberately
preserved.

**RECORD / PLAYBACK VERSION 2: MANUALLY ACCEPTED.** Neal tested a direct
production Level 5 recording and separate playback. He verified Level 5
startup, 10 lives, Blaster movement/firing, Super Zapper use, deaths if any
occurred, Level 5 enemy/Spike behavior, correct Level 6 progression if reached
in the recording, and normal live-input handoff when recorded input ended. He
reported no problems. This is manual acceptance of the C# behavior, not new
arcade evidence. Malformed-file cases and every automated edge case were not
manually verified.

### Silent offline playback-to-MP4 export — manually accepted

**PROJECT DECISION — ACCEPTED DEVELOPMENT / TESTING UTILITY.** A supported
deterministic recording can be exported without opening interactive gameplay.
The exporter uses the existing `GameplayPlaybackSession`, advances one
production simulation tick for every 60 FPS output frame, and supplies no
real-time pacing delay. The normal gameplay and HUD are drawn through the
production `VectorRenderer` in a hidden Raylib context. Only the centered
960x1280 portrait viewport is exported; development diagnostics outside it
are excluded.

Output is silent H.264/YUV420p MP4. FFmpeg is an external dependency selected
from `PATH` or by a full `--ffmpeg-path`; it is not installed or redistributed
by the project. When an explicit output is supplied, existing destinations
remain protected from overwrite. When it is omitted, `.json` becomes `.mp4` in
the recording directory and the first available base, `-2`, `-3`, and later
numeric suffix is reserved safely. The recording and existing playback format
are unchanged.

**NEAL MANUAL ACCEPTANCE — PASS (2026-12-27):** Neal verified the MP4 video
appearance, acceptable output size and conversion time, automatic filename
generation, and preservation of existing MP4 files by suffix selection.
Synchronized MP4 audio, direct live gameplay recording, and replacing FFmpeg
with a native or fully integrated encoder are intentionally deferred.

Playback speed, backward stepping, rewind, automatic looping, playback
start/end frame, true seeking, snapshots, deterministic state signatures, a
dedicated headless playback runner, playlist/browser UI, and attract-mode
integration remain deferred.

**PHASE 1 AUTOMATED ACCEPTANCE PASSED. VISIBLE RECORDED-PLAYBACK CONTROLS
PHASE 2: MANUALLY ACCEPTED.** The controls are project debugger decisions,
not arcade behavior evidence.

The Raylib-independent `GameplayPlaybackSession` owns validated startup,
production simulation and forward replay execution. Boundary 0 is the restored
startup before frame 0; consuming frame N calls `TempestGame.RunOneStep` once
and yields boundary N+1. `RunToBoundary(N)` advances via those same steps,
rejects invalid or earlier targets, and stops at the requested boundary or
recording duration. The immutable bounded `GameplayStateSummary` includes
playback/startup metadata, selected current game state and stably ordered
Flipper identity, movement and pivot values. The session defaults to the
existing silent audio adapter.

Visible `--playback-file` now uses `GameplayPlaybackSession` as the
authoritative recording cursor, boundary, frame source, input-gating,
production-step and completion path. The compatible built-in Level 1 profile
also uses the session; the built-in Level 4 profile retains its terminal
diagnostic startup because that startup contract is not represented by the
production playback session.

Neal manually accepted the initial visible playback and the repeat/group
navigation refinement. Space toggles pause/resume on a press edge. While
paused, each Right Arrow tap advances exactly one recorded tick; Neal considers
one tick per tap ideal. Holding Right repeats that same +1 operation on
Raylib's native `IsKeyPressedRepeat` events, and releasing Right stops
stepping. He accepts the native repeat cadence without retuning: its incidental
near-real-time feel is not a playback-speed requirement. This combination
supports scrubbing quickly through uninteresting portions, releasing near an
event, and then inspecting it tick by tick.

Shift+Right advances five sequential ordinary ticks, and each repeated Right
event while Shift is held starts another five-tick group. At recording end,
groups stop cleanly at the final boundary without consuming a nonexistent
frame. While running, Right events add no steps; ordinary playback still
advances one recorded frame per loop iteration.

**REVERSE RECORDED-PLAYBACK SCRUBBING PHASE 3B: MANUALLY ACCEPTED.** Neal
tested the real 12,761-tick Levels 1–7 recording and reports, "This is
perfect. It does everything I need it to do." The complete editing-style
workflow is hold Left/Right to scrub, release near an event, tap an arrow for
one-tick inspection, and hold Shift with an arrow for faster five-tick groups;
Space remains pause/resume. Native keyboard-repeat timing is unchanged.

While paused, Left tap/repeat reconstructs -1 boundary and Shift+Left
tap/repeat reconstructs -5 ticks, clamped at zero. Right/Shift+Right perform
their established +1/+5 sequential forward steps. The protected round trips
are N -> Left -> N-1 -> Right -> N and N -> Shift+Left -> N-5 ->
Shift+Right -> N. The final boundary remains rewindable while the paused
playback debugger owns the recording.

Reconstruction restores recorded startup in a fresh session, silently replays
ordinary frames from boundary zero through the exact target, and publishes
that session only after success. It does not reverse game operations.
Intermediate ticks are not rendered, the existing window stays open, and the
paused overlay shows the reconstructed boundary. Historical audio is
suppressed; the visible audio sink is restored for subsequent forward steps,
including after repeated reconstruction. Debugger controls are not
`PlayerInput`, are not serialized, and do not change the Blaster or recording.
Live-input handoff remains one-way: after resume, arrows control movement and
Space activates Super Zapper; unrecorded live play cannot be rewound.

Neal confirms reverse scrubbing remains responsive late in the real recording.
Snapshots are not currently needed; replay-from-start remains the accepted
design, with no benchmark claim. Recording v1/v2, metadata, frame format,
strict validation and read-only semantics are unchanged, as are Phase 3A's
`--headless-playback`, `--boundary` and `--json` semantics. This is accepted
C# debugger behavior, not new arcade behavior evidence.

### Paused playback screenshot capture — manually accepted (2026-11-07)

**PROJECT DECISION / MANUALLY ACCEPTED C# DEVELOPMENT TOOLING (2026-11-07).**
Neal confirmed screenshots save correctly under
`C:\Users\nrnob\source\repos\Tempest\UserData\Screenshots\`, Ctrl+Shift+S
captures only during paused visible file playback, and pause/resume plus
forward and reverse stepping work as designed. He manually inspected the
saved screenshots and confirmed valid gameplay captures at the selected
playback boundaries. This is final acceptance of the screenshot/playback
milestone, not ROM-backed behavior or new arcade fidelity evidence.

The implementation captures the rendered game window after drawing the PAUSED
boundary/duration overlay and before `EndDrawing`. A bounded diagnostic
during an earlier function-key attempt observed exactly one logical F12,
zero F11, no project request, and a new native `screenshot000.png`; that
function-key assumption was discarded. The pre-correction Ctrl+Shift+S
diagnostic observed Control and Shift, one S press edge, F12 false, a project request, and
no generic native screenshot, but no project file was created because Raylib
failed on the absolute Windows destination. Neal's final acceptance above
supersedes the earlier corrected-path manual-retest gate.

The installed Raylib-cs 8.1.0 package uses native Raylib 6.0. Its native
`rcore.c` checks `KEY_F12` and writes `screenshot%03i.png` in the working
directory. The binding exposes `TakeScreenshot(string)`, but no screenshot-key
setter or runtime disable setting; `SetConfigFlags` does not control this
shortcut. It cannot be disabled through the installed supported API without
rebuilding/replacing Raylib; no native patch, Windows hook or low-level
interception is introduced. The project command is now Ctrl+Shift+S: either
Control key, either Shift key, and an S press edge. The project has no
conflicting S or Ctrl+Shift+S command. Ctrl normally fires during live play,
but paused file playback does not read `PlayerInput`. Function keys are not
used by Tempest for screenshots; F12 remains native Raylib behavior and is
not a project command.

The opt-in `--screenshot-key-diagnostic` samples Control/Shift held state and
S/F12 press edges for one 18-frame window after the first S or F12 edge during
paused visible file playback. It reports the chord observations, project
request, Raylib-relative path, expected full destination, file existence/length,
and new or overwritten generic screenshots since diagnostic start. It reports
once and does not log unrelated keys.

The current development root is the process working directory, distinct from
`AppContext.BaseDirectory` (the application binary root). From the repository
root, project PNGs go beside `Temp\` to `UserData\Screenshots\`, using
displayed level, exact boundary and a numeric suffix to avoid overwrite. The
first accepted capture creates the directory; startup does not. .NET reserves
and verifies the full destination, while Raylib receives a forward-slash
relative path such as
`UserData/Screenshots/playback-level-2-boundary-000988.png`. The absolute
Windows destination previously passed to Raylib was mangled by Raylib 6,
which prefixed the current working directory. Failure output includes both
the relative path and expected full path. The root-level `UserData/` directory
is ignored. Packaging can later provide an application data root appropriate
to a standalone build; packaged-root detection is out of scope.

Bare recording filenames resolve consistently under development-root
`UserData\GameplayRecordings\` for `--record-gameplay`, `--playback-file` and
`--headless-playback`. Explicit relative paths such as
`Temp\GameplayRecordings\levels1-7.json` retain their process-working-directory
meaning, and absolute paths remain unchanged. `Temp\GameplayRecordings\`
continues to be the ignored disposable development location; existing
recordings are not moved or rewritten. No recording format, startup metadata,
frame contents, strict validation, gameplay or playback semantics changed.
Taking a screenshot does not create the separate GameplayRecordings directory.

Ctrl+Shift+S capture is limited to paused visible file playback and remains
separate from `PlayerInput`. It does not advance simulation, boundary, cursor or
RNG; running playback, live gameplay and headless playback do not capture.
Capture failures are reported without resuming or advancing playback. The
pre-correction diagnostic established the chord request and absence of native
F12 capture. The corrected relative-path handoff is now manually accepted for
valid saved PNGs at the selected boundaries. Unique repeat suffixes remain
covered by automated tests.

The enemy-destruction visual remains deferred: the C# Blaster-hit enemy
disappears immediately, while Neal observes a brief small arcade explosion.

Pause keeps the window responsive and redraws the current game state while
simulation, recording cursor, tick-based presentation and simulation audio
events remain frozen; already-playing voices may finish naturally. Each
executed step may emit its ordinary audio events once. The uppercase
`PAUSED  boundary / duration` status uses the shared vector font and shows the
resulting boundary after one- or five-tick navigation.

Completion is reported once. If the final recorded frame is stepped while
paused, the final boundary is rendered and remains paused, no nonexistent
frame or live input is consumed, and forward navigation is inert. Neal
accepted the `PAUSED  boundary / duration` overlay, final-boundary behavior,
audio policy and live-input restoration. Space resumes to the existing
live-input path on the following outer iteration; ordinary Space/Super Zapper
and Left/Right movement mappings then return. No recording format, simulation
or Phase 1 headless/Raylib-independent contract changed. Phase 3B remains
replay-from-start backward reconstruction and performance measurement.
Rewind, speed control, seeking and snapshots are not part of Phase 2.

### Headless recorded-playback analysis — Phase 3A manually accepted

**HEADLESS RECORDED-PLAYBACK RUNNER PHASE 3A: MANUALLY ACCEPTED.** Neal
tested the CLI with real recordings stored under ignored
`Temp\GameplayRecordings\`; these files remain disposable and were not
committed. For `testlevel5-3.json`, the boundary-4820 run reached exactly
4820/7260, leaving 2,440 frames with `RequestedBoundaryReached`. Completion
reached 7,260/7,260 with zero remaining frames and `RecordingCompleted`;
the final state was Level 7 Complete, score 21,805 and 8 lives. Boundary
999,999 was rejected as outside 0 through 7,260 with exit code 5.

The `level1.json` recording completed at 797/797 in Level 2 Approach with
score 1,725 and 20 lives. The `levels1-7.json` recording completed at
12,761/12,761 in Level 7 Complete with score 39,545 and 15 lives. Neal
observed no perceptible delay processing the 12,761 recorded ticks in
ordinary use. No formal timing instrumentation or benchmark was used or is
needed for this milestone.

`HeadlessGameplayPlaybackRunner` accepts a validated recording or recording
path and delegates to `GameplayPlaybackSession`, the same production session
used by visible file playback. It does not create another replay loop.
Boundary 0 is restored startup before frame 0; consuming each frame advances
one boundary. `RunToBoundary(N)` stops exactly at N and rejects targets below
zero, beyond duration, or earlier than the current runner boundary. Running
without a target consumes all recorded frames, even if the game enters Game
Over, Level Complete, death or another non-Playing state. Headless playback
has no live input and no live-input handoff.

The development CLI is dispatched before Raylib window, audio-device, input,
renderer or frame-pacing setup. It uses `SilentAudioEvents`, runs sequentially
without real-time pacing, and leaves the input recording read-only. Its
explicit camel-cased JSON schema contains requested/achieved boundary,
duration, remaining frames, completion reason, selected copied game-state
values and stably ordered Flipper diagnostics. Human-readable output is also
available. Exit codes distinguish success (0), invalid command (2), invalid
recording (3), simulation exception (4) and out-of-range boundary (5); a
simulation exception is printed with its full exception details. The optional
in-process observer receives boundary 0 and each reached boundary with an
immutable `GameplayStateSummary`; it cannot access the runner's mutable game.
There is no assertion language.

Example commands:

```powershell
dotnet run --project src\Tempest.Game -- --headless-playback <recording-file>
dotnet run --project src\Tempest.Game -- --headless-playback <recording-file> --boundary 4820 --json
```

For Copilot-assisted inspection, invoke separate fresh runs at N-1, N and
N+1, compare their structured summaries, then write a focused typed regression
for a confirmed behavioral change. Recording v1 remains Level 1, three lives
and rim speed 1.0; v2 retains its explicit startup metadata. Neither recording
schema nor accepted Space pause/resume, Right +1 or Shift+Right +5 changed.
Headless playback is read-only. The accepted CLI
provides VS Code Copilot a project-owned way to inspect exact boundaries and
bounded state from the same recordings Neal can scrub visually; nearby fresh
runs can inform focused regression tests. Phase 3B backward visual scrubbing
is manually accepted using deterministic reconstruction from boundary 0;
Neal confirmed responsiveness on the real 12,761-tick recording, so snapshots
are not currently needed. Paused-playback screenshot capture and its corrected
UserData path are manually accepted as of 2026-11-07, including pause/resume
and forward/reverse stepping. The existing immediate disappearance of a
Blaster-hit enemy, compared with the arcade's brief small explosion, remains a separate deferred
visual-fidelity issue. This is acceptance of C# development tooling, not new
arcade behavior evidence.

**NEAL-OBSERVED / DEFERRED VISUAL-FIDELITY GAP:** In the C# game, an enemy hit
by a Blaster shot currently disappears immediately. Neal observes that the
original arcade briefly replaces a destroyed enemy with a small explosion
animation. This separate presentation issue is deferred; it was not
implemented as part of Phase 2.

### Headless Test Player measurement baseline (development-only)

The adaptive headless player and its firing-measurement telemetry are
development/test infrastructure, not arcade-behavior evidence and not
production gameplay AI. The implementation provides deterministic fixed-seed
and randomized seed scenarios, paired A/B support, passive actor/lifetime
identity, ordinary/cargo Flipper classification, eligible-firing and
successful-projection accounting, censoring, and firing-specific aggregation.
It does not tune or establish enemy firing behavior against an arcade target.

The accepted 2026-12-15 shared enemy-firing correction integrates ordinary
Flippers, Tankers, and production Spikers into one
`EnemyFiringOpportunityScheduler` phase. It reuses `EnemyFiringGovernor`,
per-actor delay state, shared projectile capacity, random-pressure thresholds,
random-before-capacity ordering, and one gameplay RNG stream. The C# actor
evaluation order is Tankers, Flippers, then Spikers as an explicitly classified
project translation; ROM-backed evidence establishes the shared phase but does
not establish this C# species ordering or exact ROM-slot mapping.

**PROJECT TRANSLATION / manually accepted provisional fidelity setting
(2026-12-16):** The shared production enemy-firing opportunity default is
20 Hz across Levels 1-99. Neal manually compared candidate cadences against
MAME and selected 20 Hz as the closest acceptable current approximation. The
exact Atari arcade cadence has not been objectively established; stronger
arcade timing evidence may justify a future revision. The
`--enemy-firing-hz` override remains available, including 24 and 27.34375 Hz.
New recordings store the cadence explicitly; older recordings without it
retain the former 27.34375 Hz playback default. Neal manually accepted this
production timing, while retaining the classification that 20 Hz is a
project calibration rather than an objectively measured arcade frequency.
Passive telemetry records displayed level, actor state/lane/height, projectile
lane/height, cadence, and lifecycle outcomes; accepted statistical
infrastructure remains preserved.
Pulsar/Fuseball firing-flag interpretation remains deferred, and their gameplay
behavior was not changed.

The development-only 20-pair statistical pilot and its reporting correction do
not change production firing behavior. The accepted aggregation correction
resamples gameplay seed pairs, sorts bootstrap replicate means before
percentile lookup, and labels paired direction explicitly. It does not make
pilot intervals arcade-verified. The original Level 1 successful-shot totals
of 247 at both frequencies also do not imply that Flippers bypassed or were
independent of the shared firing phase: the pilot separately recorded 2,284
eligible decisions at 20 Hz and 2,729 at 27.34375 Hz.

The 2026-12-16 cross-level correction separately establishes that multi-seed
physical-actor aggregation must use cadence, seed, displayed level, species,
origin, and `PhysicalActorId`; lifetime identity additionally includes
`LifetimeId`. This is a reporting and test-infrastructure safeguard, not a
production gameplay rule. The rough 10%–15% subjective perception remains
unmeasured and not a target. Neal's manual MAME comparison continues to support
20 Hz over 27.34375 Hz; 24 Hz remains manually untested.

Fresh validation passed 81 focused headless/telemetry tests and 55 relevant
Tanker/Spiker firing tests, and the Release build passed with 0 warnings and
0 errors. Historical `lvl1-16.json` and its checkpoint profile are preserved
but retired from active automated regression; intentional timing changes
invalidated their deterministic trajectories, so they are not current
behavioral oracles.

At the time of this baseline, Pulsar and Fuseball adaptive support, visible
adaptive play, machine-learning attract mode, the 20 Hz/27.34375 Hz statistical
experiment, and an arcade-fidelity conclusion were deferred. The subsequent
provisional cadence decision is recorded above.

### Headless Test Player timing-data strategy (manually accepted)

**NEAL-SPECIFIED / DEVELOPMENT-ONLY / MANUALLY ACCEPTED FOR TIMING-DATA
COLLECTION — NOT ARCADE-FIDELITY ACCEPTANCE.** The integrated Test Player
strategy is considered sufficiently effective for the planned enemy-firing
and timing measurements. Neal accepted its visible exits, defensive behavior,
and Level 7 integrated play while retaining the distinction that it is not
finished expert Tempest play and remains open to future offensive refinement.

The controller consumes read-only production-derived simulation state and
emits ordinary `PlayerInput`. Production movement, firing, collision, death,
scoring, level progression, and enemy mechanics remain authoritative. The
controller does not learn during play and does not use machine learning.
Fixed-seed deterministic play and randomized-seed sampling are separate modes;
telemetry observes outcomes and must not steer the player toward a target
measurement. Super Zapper behavior is scenario-controlled and must remain
disabled for enemy-lifetime/firing measurements that would be contaminated
by Zapper destruction.

The accepted policy includes:

- anticipatory exit preparation, exit-lane and Spike handling, and firing
  during exit/descent;
- credible incoming-projectile defense through normal shot interception when
  practical and evasion when not, with a threat latch that avoids oscillation
  and resumes ordinary play after the threat clears;
- rim-Flipper combat that prefers one normal shot against an attacking
  high-rim or pivoting Flipper, with evasion and possible simultaneous
  movement and Fire when a shot is unavailable or unsafe;
- prospective-lane safety that rejects relevant observable projectiles and
  high-rim Flippers whose destination lane is the proposed lane, with no
  false-safe fallback when neither adjacent lane is safe.

Neal judged the final prospective-lane candidate slightly more cautious and
better defensively. No further defensive/survival refinement is required
before timing-data collection. All reviewed level exits worked; remaining
deaths are acceptable for the current objective with 20 starting lives.

The five-recording death-attribution investigation established 18
death-lifecycle starts: 11 Flipper and 7 enemy-projectile starts. It identified
multiple-Flipper convergence, one-Fire latching, lane destination/re-entry,
late/Spike-obstructed interception, and multiple projectile pressure. The
prospective-lane safety correction addressed specifically authorized lane-entry
hazards. It did not perform another complete attribution pass and is not
claimed to eliminate every prior cause.

Non-blocking deferred work includes multi-Flipper latch refinement,
same-lane/multiple-projectile strategy, Spike-obstruction and late-interception
handling, broader offensive targeting, expert-like play, future visible
adaptive refinements, and later machine-learning investigation. Neal observed
that the current policy prominently targets Spikers while Tankers and
below-rim Flippers/enemies are not aggressively targeted. He considers more
offensive destruction a plausible future way to reduce rim pressure; that
expectation is unproven and explicitly deferred.

The final prospective-lane candidate used 20 lives, normal mortality, Zapper
disabled, requested 27.34375-Hz enemy-firing opportunities, Level 7, and a
12,000-tick bound. Its protected recordings reached the following final
states: seed 1558015003 Level 10/Playing/19 lives/1 completed death;
1950150346 Level 9/Playing/18 lives/2 deaths; 1382399979
Level 10/PlayerDying/18 lives/2 completed deaths plus an active death
lifecycle; 1491869523 Level 9/Playing/14 lives/6 deaths; and 961028781
Level 9/ExitDelay/18 lives/2 deaths. Displayed level at the boundary is
development evidence, not the acceptance criterion.

This manual acceptance does not prove C# firing cadence, repeat-fire
distribution, or arcade behavior. MAME observations and other arcade evidence
remain independent external authority.

### Adaptive Test Player final acceptance

**DEVELOPMENT-ONLY / FINAL MANUAL ACCEPTANCE: PASS (2026-12-23) /
DEVELOPMENT COMPLETE.** The visible and bounded headless Test Players share
one accepted deterministic controller policy. It is not production gameplay
AI and does not represent original arcade AI.

The accepted policy predicts Tanker attacks, Flipper and rim-Flipper targets,
Fuseball rim arrival, Spiker interception, Pulsar timing/hazards, and
Tanker-released Pulsars. It also performs projectile defense, complete-route
movement, safe-exit/Spike routing, emergency Super Zapper use, end-of-wave
offensive Super Zapper use, and final-step revalidation for lethal rim moves.
Deterministic seed selection, direct starts, adjustable visible speed,
normal damage, ordinary recording/playback, and bounded headless execution are
supported.

Visible `--visible-test-player` play defaults to 3 starting lives and supports
the positive-integer `--lives N` override. It accepts direct production starts
through Level 99 and continues beyond Level 99 through the existing production
repeat until Game Over or quit. The bounded headless mode uses the same policy
and life configuration but retains explicit Level 99, simulation-tick, and
wall-clock bounds.

The controller reads production-derived state and emits ordinary `PlayerInput`.
It does not alter production movement, collision, firing, RNG, damage, enemy
behavior, progression, score, or level definitions. Recording captures the
executed gated input through the ordinary fixed-step recording format;
deterministic playback uses that same production path.

Neal manually completed multiple seed-varied 99-level campaigns without losing
a life. After starting-life integration he additionally verified the 3-life
default, `--lives N`, completion through Level 99, and approximately 20 further
levels without a death. Minor refinements may exist but are intentionally
deferred indefinitely.

**Classification:** controller behavior is **DEVELOPMENT-ONLY** and accepted
as a **PROJECT DECISION**. It is not **ARCADE-OBSERVED**, **ROM-BACKED**, or
**REFERENCE-DERIVED**, and automated tests do not independently establish
Neal's manual campaign observations.

### Independent unattended headless campaign runner (accepted 2026-12-26)

**DEVELOPMENT-ONLY / PROJECT DECISION / MANUAL ACCEPTANCE: PASS.** The
`--headless-campaign-runner` utility runs sequential, fresh-seed adaptive
campaigns independently from a Windows terminal, without initializing Raylib,
audio, rendering, or input. Each seed constructs a new campaign, controller,
game, RNG, and policy state. Sessions have configurable overall duration,
optional seed-count and per-campaign limits, starting seed, starting level,
lives, and output location.

The utility defaults to Levels 1-96 and accepts explicit ranges through Level
99, using `--starting-level` and `--ending-level`. This range is a development
testing decision, not a change to production level definitions. The visible
Test Player and runner default to 3 starting lives; positive `--lives N`
overrides remain supported.

The utility uses the existing adaptive controller without changing its
offensive or defensive strategy. Normal production damage, simulation, enemy
behavior, progression, scoring, and terminal behavior remain unchanged.
Results are persisted incrementally under a unique session directory:
campaign outcomes, Blaster deaths, runtime failures, session identity, and
human-readable and JSON summaries. Q finishes the active campaign and then
requests graceful session termination; Ctrl+C retains its existing
simulation-tick interruption behavior. Timeouts, life exhaustion, exceptions,
interruption, normal completion, and graceful stop remain distinct.

Optional `--record-campaign-failures` preserves the exact executed adaptive
input prefix from the original campaign launch for deaths, timeouts,
interruptions, exceptions, and qualifying terminal failures. The resulting
version-2 recording associates campaign/result metadata and replay boundaries
and uses the existing visible/headless deterministic playback path. Strict
`PrimaryEvent` deserialization is compatible with the generated metadata and
ordinary recordings remain compatible. Recording is optional and does not
change adaptive decisions.

Direct higher-level startup remains a fresh game and RNG stream; it is not
equivalent to inherited campaign state. The separate visible
`--reproduce-level N` utility reconstructs a selected seed headlessly through
natural progression, preserving the same `TempestGame`, seeded RNG, score,
lives, global state, and adaptive-policy instance. It requires a source-,
seed-, start-, lives-, and configuration-identical campaign and needs no
recorded death. The visible window begins paused at the new level's
`LevelState.Approach`; Space resumes the same adaptive controller.

Neal manually accepted the independent PowerShell workflow, range and Q
termination, three-life default, optional failure reproduction, corrected
visible loading, and Option C level reconstruction on December 26, 2026.
The acceptance is for development/testing utilities and does not establish
arcade fidelity or alter the adaptive strategy.

Read-only investigations concluded that no execution or memory optimization
was warranted. A Levels 65-96 campaign typically completed in approximately
38-42 seconds under the observed conditions, with negligible surrounding
session overhead and no rendering/audio initialization. Ten consecutive
campaigns showed approximately 147-155 GB of cumulative managed allocation
per campaign, stable post-warmup working set around 63-67 MiB, and live managed
memory of about 0.775 MiB after a separate diagnostic full GC. Cumulative
allocation is not simultaneous occupancy, and no persistent retention trend
was demonstrated.

Focused automated validation remained separate by milestone: deterministic
failure recording 120/120, playback correction 117/117, reconstruction 134/134,
and runner range/Q behavior 90/90. These results establish implementation
contracts only; Neal's manual acceptance remains the project authority for
visible and operator behavior.

### Adaptive Test Player survival refinements (accepted 2026-12-24)

**DEVELOPMENT-ONLY / PROJECT DECISION / MANUAL ACCEPTANCE: PASS.** Five
interdependent controller refinements protect the accepted aggressive policy:
1. predictive last-resort Super Zapper use evaluates production destruction
   effectiveness, preferring proven ordinary survival when available and
   retaining existing offensive Zapper behavior;
2. validated ordinary survival actions execute legal movement, safe firing, or
   their combined form when the existing evaluator proves survival, and the
   next update reevaluates;
3. proactive escape enforcement moves only when waiting would close a valid
   route, preserving offense otherwise and not creating persistent retreat;
4. rim-Flipper offensive maneuver ownership cancels a displaced open-rim
   defensive route, including the previously fatal seed 220 exception, while
   preserving valid offensive continuation and ordinary selection afterward;
5. potential Pulsar cargo lanes supplement exact `CargoReleaseLanes` only for
   imminently relevant defensive safety, preventing the seed 224 Level 88
   death without changing production cargo admission or collision behavior.

These systems reuse one predictive and ordinary-action evaluation path.
Defensive systems protect aggressive offense; they do not replace it. The
controller emits ordinary `PlayerInput` and does not change production
movement, combat, firing, RNG, progression, scoring, or enemy behavior.

Focused validation covered controller prediction, route execution, Fire
preservation, Zapper timing and delays, seed 220 maneuver ownership, and the
same-update Pulsar capacity expansion at the seed 224 boundary. Historical
accepted evidence includes 50 focused controller tests, 8 Pulsar cargo
lifecycle tests, zero-death terminal-Level-99 campaigns for seeds 224, 1, 85,
and 93, and a fresh passing Release build. Those are automated implementation
facts, not arcade fidelity claims.

Neal manually accepted the visible adaptive behavior and the refined survival
systems, including aggressive offensive handling of seed 224's Tanker and
released Pulsars. Acceptance does not imply manual review of every deterministic
seed. Deterministic seed fixtures protect execution, legality, ownership, and
survival invariants rather than incidental historical lane selection.

### Level 5 post-death invalid-direction fix (manually accepted)

**NEAL-OBSERVED / PRODUCTION-LIFECYCLE-REPRODUCED / C# ROOT CAUSE PROVEN /
FIX IMPLEMENTED / MANUALLY ACCEPTED.** The original unhandled
`ArgumentOutOfRangeException("direction")` passed from `Flipper.BeginPivot()`
to `Level.CalculateDirectedLaneTransition()`. The production-realistic
regression established this sufficient lifecycle: a Level 5 Tanker released
two cargo Flippers; one remained unresolved when its collision killed the
Blaster; death/re-entry cleared runtime entities but retained cargo identity;
that identity returned through a fresh Egg; and `CreateFreshTankerCargo`
reconstructed a Flipper whose default `Direction == 0` later reached a
Spike-gated below-rim pivot. The geometry guard correctly rejected the invalid
direction.

The `$53` Spike-sensitive policy exposed the missing initialization invariant;
it was not shown to be incorrect. The accepted correction gives reconstructed
Level 5 cargo a valid reference-shortest direction toward the player and
validates the direction domain at `BeginPivot` before constructing a directed
transition. The strict geometry guard remains unchanged. The `$53` gate,
threshold, climbing behavior and timing are unchanged; existing Level 7
programmed-direction restoration remains unchanged. This is a C# lifecycle
defect and correction, not new arcade evidence.

Neal extensively tested production Level 5, repeatedly exercised the former
failure sequence, and verified stable death/re-entry, normal gameplay and
Level 5-to-6 progression without an obvious Flipper, Spike, Tanker or cargo
regression. All other currently implemented production levels were manually
tested without an unexpected exit or obvious neighboring-level regression.
Several recordings and playbacks were retested. One supplied Level 5 playback
completed after 7,260 simulation ticks, reported live controls resumed, and
later exited with `Exit reason: WindowShouldClose`; no exception occurred and
Raylib cleanup completed normally. The normal-exit diagnostic remains
nonintrusive, and gameplay exceptions remain uncaught and visible. Neal
accepted the correction; manual testing does not claim to isolate every
automated cargo identity or direction edge case. Automated validation and
remaining limitations are recorded in
`AI-Logs/Reports/2026-11-06-level5-post-death-invalid-direction-acceptance-closeout-report.md`.

## 11. Known uncertainties and deferred behavior

- **ARCADE VERIFIED scope** — Direct arcade observations explicitly listed
  above cover the Flipper pivot collision rule, the qualitative Level 2
  below-rim transition observations, inward Flipper/Pulsar/cargo pivots and
  the observed full 270-degree route, the itemized Fuseball
  behaviors, the Pulsar behaviors Neal observed in the isolated development
  scenario, the listed Super Zapper scenario validation, the Tanker-cargo
  release and movement observations, and the broad all-rim behavior Neal
  manually confirmed in all five existing scenarios. No additional behavior
  is implied.
- **REFERENCE VERIFIED only** — Exact Flipper, bullet, Spiker, Tanker,
  Fuseball, and Pulsar constants remain source-derived unless explicitly
  identified above as arcade-validated. This includes the Pulsar 51/181/18/14
  timings, Fuseball's nine-update lateral cadence and its 3.3-to-6.6 hurry-up
  climb terms. Exact rimit trigger timing, random decision boundaries and
  source lifecycle remain source-derived; the C# evaluation/freeze/reset
  policy remains **PROJECT DECISION**, not newly arcade-verified. Neal did not
  measure all-rim timer ticks or exact numeric timing. The exact
  `Height >= Level.Depth` threshold, update order relative to hidden internal
  state, pending Super Zapper timer behavior, Tanker identity/accounting,
  collision simultaneity, and Spike-reversal accounting are not
  **ARCADE VERIFIED**.
- **Unresolved** — The direct climbing-Flipper rim-arrival collision is in
  Incitti and current C#, but has not been separately confirmed against the
  arcade. The older development note described rim death only at completed
  pivot; later source review distinguished direct arrival from pivoting.
- **Unresolved** — The repository records a suspected case of two rim
  Flippers converging on the same lane, but it has not been reproduced or
  compared with the arcade.
- **ARCADE VERIFIED** — Neal observed that once reserve/incoming Eggs are
  exhausted, all remaining enemies reaching the top rim is sufficient for the
  remaining enemies to disappear and tube exit to begin. Neal manually
  confirmed this broad result in normal Level 1 and the Fuseball, Pulsar,
  Tanker, and Spiker development scenarios. Exact qualifying heights,
  timer/tick timing, and enemy-state rules are not established by those
  observations.
- **Unresolved** — Exact player input sensitivity, shot cadence, death
  presentation/timing, Egg pacing, normal enemy-bullet frequency, Spiker and
  Tanker arcade eligibility/composition, and exit visuals need direct arcade
  comparison where they matter.
- **PROJECT DECISION** — The former temporary terminal after Level 6 was
  superseded by the accepted Level 7 production boundary. Authentic
  post-Level-7 composition, open-tube rendering, bonus rules, broader
  enemy/cargo combinations, and source-specific death effects remain out of
  scope or deferred. Natural Level 1-to-Level 2-to-Level 3 progression has
  passed manual acceptance of visible C# behavior. Neal also manually accepted
  the natural Level 3 -> Level 4 handoff and Level 4 campaign, including the
  corrected firing boundary. Neal has now manually accepted natural Level
  4 -> 5, Level 5 startup/gameplay, and completion into the existing terminal
  boundary. Together with the prior acceptance reconciliation, the implemented
  Level 1-5 production campaign completed manual acceptance in the recreation.
  Neal also played Level 6 multiple times and accepted it with no gameplay
  issues observed. Levels 1-6 are the manually accepted production foundation;
  the later Level 7 implementation extends natural progression, with Neal's
  Level 7 manual acceptance was pending at that earlier checkpoint and was
  completed later as recorded above. This does not establish hidden
  implementation details or general arcade fidelity; remaining uncertainties
  are recorded above. Audio fidelity remains a long-term roadmap item; the
  accepted C# audio system is documented separately.
- **DEFERRED / NON-BLOCKING (sound-effect volume balance; 2026-11-04)** —
  Neal identified the enemy-destruction/explosion effect triggered when a
  Blaster shot destroys an enemy as significantly too loud relative to other
  effects across the current game, not specifically Level 6. Broader
  sound-effect balance needs future review; no other individual effect is
  established as incorrect. Windows volume adjustment is an acceptable
  temporary workaround. No audio implementation change is authorized during
  this closeout.
- **ARCADE VERIFIED** — Neal observed a brief Atari between-level approach
  after the Blaster exits a tube: a first-person view moves through space
  toward the next tube, which begins small/distant and grows as the player
  approaches; the Blaster is visible on the distant rim and spinner movement
  moves it around that rim during the approach, before combat engagement.
  Supplied actual Atari transition frames establish tiny point stars around
  the distant tube, blue early-level stars, diminishing stars as the tube
  grows, the visible rim Blaster, and exact `SUPERZAPPER RECHARGE` wording.
  Neal directly observes onset around halfway through the current tube's
  exit, disappearance shortly before arrival, blue exits 1-4, and a
  white/red/green/blue mixture from exit 5 onward. His approximately
  four-second first-star-to-arrival target and roughly 30-45-degree elevated
  impression are qualitative observations, not frame/angle measurements.
  These observations do not establish projection formulas, exact thresholds,
  enemy-start timing or exact firing enablement.
- **ROM-BACKED (transition rendering):** the incoming transition uses the four
  ROM cumulative star-cloud programs, eight deterministic depth slots, the
  `1,2,3,4,1,2,3,4` pattern, seven-unit decrement, propagation, recycling,
  recycle-disable, and whole-cloud expiration. The approach consumes 54 ROM
  logical depth updates. It reuses the destination's ordinary tube geometry,
  keeps the Blaster attached to the approaching rim, and preserves spinner,
  keyboard and left-stick movement while gameplay combat remains frozen.
- **PROJECT TRANSLATION (implementation):** the 54 logical approach updates are
  distributed deterministically over 157 C# presentation ticks to retain the
  approximately four-second accepted composition. The ROM `$500` depth span
  maps to a 960-unit host offset. ROM star projection uses a transition-only
  70 scale and positive 24-unit camera distance. Ordinary gameplay projection
  remains separate and unchanged. The same transition works for all 16
  canonical tube shapes, while destination-level palette roles continue to use
  the existing 16-level cycle. Host RGB translations remain project behavior,
  not measured hardware color equivalence.
- **VALIDATION / MANUAL ACCEPTANCE:** focused tests passed 373/373, including
  ROM cloud data, lifecycle, deterministic timing/projection, 16-shape reuse,
  palettes, Blaster/input, progression, recording/playback and terminal
  Level 99 contracts. The fresh non-incremental Release build passed with
  zero warnings/errors and `git diff --check` passed. **MANUAL VISUAL
  ACCEPTANCE: PASSED.** Neal reported: "It looks good. No further changes are
  needed." Exact host mathbox-to-screen conversion and host RGB equivalence
  remain approximations; exact arcade equivalence is not claimed.

## 12. Behavior-validation history

- **Level 1 Flipper baseline** — The project established a playable Flipper
  wave, shots, scoring, and life handling. **REFERENCE VERIFIED** mechanics
  were used for source-derived values; automated tests protect recreation
  behavior. The manually observed Flipper pivot collision rule is
  **ARCADE VERIFIED**.
- **Egg and death reconstruction** — Egg entry, hatching, and reconstruction
  of unresolved enemies were added and regression-tested. Tests verify C#
  accounting and lifecycle, not arcade truth; the 50-update pacing remains
  **REFERENCE VERIFIED**.
- **Direct Flipper rim arrival** — Source review found that a climbing
  Flipper reaching the occupied rim lane must be lethal. The implementation
  and lifecycle tests were corrected without changing the separately
  arcade-verified completed-pivot rule. Direct arrival remains
  **REFERENCE VERIFIED**, pending its own arcade check.
- **Enemy bullets and Spiker/Tanker work** — Milestone reports and tests
  established opt-in bullet paths, persistent spikes, cargo release, and
  accounting behavior in the C# recreation. These are **REFERENCE VERIFIED**
  where tied to Incitti and **DEVELOPMENT ONLY** where enabled by scenario
  flags; the reports do not establish arcade fidelity.
- **Fuseball milestone** — The implementation report corrected an earlier
  eight-update description to nine updates by checking the literal counter
  order. Neal's manual observations establish lane travel, shootability, a hit
  score display, same-lane rim lethality, and the exit after the final kill as
  **ARCADE VERIFIED**. Exact cadence, duration, collision bounds, scoring
  formula/thresholds, animation timing, and speed remain
  **REFERENCE VERIFIED**.
- **Pulsar analysis and implementation** — Source analysis first concluded
  that ordinary rim lines were preserved during a pulse. Neal's direct arcade
  observation showed that the affected near/top rim connection disappears
  while unaffected connections remain. Re-reading Incitti also exposed a
  broader source-rendering behavior that did not match that arcade
  observation. The C# renderer was corrected to the observed, narrower rule.
  This is **ARCADE VERIFIED** and demonstrates why arcade observation
  outranks an analysis report or a source interpretation.
- **Pulsar movement and timing** — Simulation tests establish the current
  source-derived 51-update decision, 181-update oscillator, and 18/14 pauses.
  These remain **REFERENCE VERIFIED**, not arcade-verified exact timings.
- **Super Zapper manual validation** — Neal manually validated Super Zapper in
  the ordinary, Spiker, Tanker, Fuseball, and Pulsar scenarios. No
  Super-Zapper-specific regression was observed. This is **ARCADE VERIFIED**
  only for the exercised observable gameplay; exact selection comparisons,
  4/6/8... delays, timer ordering, eight-update stillborn countdowns, the
  60-step flash lifetime, and internal accounting remain
  **REFERENCE VERIFIED** or **PROJECT DECISION**, not measured arcade facts.
- **Tanker-cargo correction** — Neal observed that ordinary Level 1 Flippers
  climb their lanes without below-rim pursuit and pursue at the rim. He
  separately confirmed that Tanker cargo does not track the Blaster below the
  rim, that a player-shot Tanker destruction leaves both cargo Flippers alive
  in distinct non-Tanker lanes, and that another in-flight shot produced no
  unusual cargo behavior in his test. The 2026-10-31 C1/C1.5 manual validation
  additionally confirmed the children's visible pivots swing inward through
  the web while the established outward lane route, fixed below-rim
  direction, rim arrival and subsequent behavior remain correct. These
  observed results are **ARCADE VERIFIED**. The exact intermediate Atari
  route, pause timing, climb increments, Tanker release timing, unlock level,
  and `canflip` progression remain unverified. Outward initial lane routing
  remains a **PROJECT DECISION** matching the observed result; it is distinct
  from the spatial direction of the pivot.
- **All-rim completion implementation and manual validation** — Neal manually
  ran and passed normal Level 1 (`--lives 10`) and the Fuseball, Pulsar, Tanker,
  and Spiker development scenarios. He observed that after incoming Eggs were
  exhausted, all remaining enemies reaching the rim caused them to disappear
  and Blaster exit to begin; no new gameplay problem or regression was
  reported. This broad visible result is **ARCADE VERIFIED**. The C# uses
  post-update height qualification and processes player collisions first, but
  Neal did not measure the exact threshold or timing. Exact ordering relative
  to hidden state, pending zap behavior, Tanker accounting, collision
  simultaneity, and Spike-retry accounting remain **REFERENCE VERIFIED /
  PROJECT DECISION**, not newly arcade-verified.
- **Natural Level 1-to-Level 2 progression** — Neal manually ran
  `dotnet run --project src/Tempest.Game -- --lives 10`. He observed the
  normal Level 1 tube exit, automatic square Level 2 entry without a terminal
  pause, Level 2 identity/render change, unchanged score and remaining lives,
  four visible Eggs, a 12-unit wave, two usable Super Zapper charges, and
  previously validated square/canflip behavior without a reported regression.
  In that run, 10 starting lives became 8 after two Level 1 deaths and Level 2
  began with 8. This observable behavior is **ARCADE VERIFIED** within the
  manual comparison; the example is not a fixed life rule. No transition ticks
  were measured. The exact `Player.Depth < 10` commit, update ordering,
  runtime replacement, internal accounting, callback/list cleanup, projection
  reset, player offset, Egg sequencing, and Zapper recharge/flash-reset timing
  remain **REFERENCE VERIFIED / PROJECT DECISION** as applicable, not arcade
  observations.
- **Pre-C4 Level 2 terminal behavior and restart** — Neal observed no Level 3, the
  explicit terminal message, and R returning to a fresh Level 1 with score
  reset. This historical C# terminal and R policy was a **PROJECT DECISION**;
  it did not claim that Atari Level 2 is terminal and was replaced by C4.
- **C4 natural Level 2-to-Level 3 implementation** — Automated tests verify
  that successful natural Level 2 exit installs the existing `Level3Mixed`
  configuration with fresh wave state, carried score/lives, and the
  configuration's two-charge Super Zapper state; at the C4 checkpoint Level 3
  had no successor. Direct development scenarios remained isolated. Neal
  manually accepted the visible natural progression, Level 3 board/display/HUD,
  fresh mixed wave, two usable Super Zapper charges, gameplay spot-check,
  terminal behavior and restart at that checkpoint. D2 now supersedes that
  terminal policy. This validates visible C# behavior only; neither tests nor
  manual acceptance establish hidden scheduling/internal behavior or new
  arcade evidence.
- **Between-level approach presentation** — Neal reports that Atari shows a
  brief first-person approach through space to the next tube. The distant
  tube grows in view; the Blaster appears on its distant rim and remains
  spinner-movable during approach, then combat begins. This gameplay-relevant
  approach is implemented for natural production transitions. Neal manually
  accepted the visible natural Level 1 -> 2 -> 3 -> 4 campaign approach.
  He observed no ExitZoom handoff discontinuity, projection flash, wrong board,
  Blaster jump or new
  problem, and found it impressive and close to remembered Atari behavior.
  These observations accept the current implementation; they do not establish
  exact arcade timing or projection parameters. The accepted ROM-backed
  replacement uses four cloud programs across eight depth slots and a
  54-logical-update approach while retaining the approximately-four-second
  journey under the project's 157-tick host translation. Host depth/scale and
  RGB translation remain PROJECT TRANSLATIONS. **MANUAL VISUAL ACCEPTANCE:
  PASSED** for the replacement: "It looks good. No further changes are needed."
  Do not continue tuning accepted transition details. Incitti remains an
  engineering reference, not behavioral authority.
- **rimit / Hurry-Up milestone** — Automated validation passed 121 focused
  hurry-up/Fuseball/Pulsar cases and all 289 suite cases, with no failures or
  skips; build had zero warnings/errors. Tests protect exact C# trigger order,
  latch/reconstruction/reset behavior, enemy changes and accounting, not
  arcade fidelity. Neal subsequently manually tested
  `--fuseball-test --lives 10` and `--pulsar-test --lives 10`. Observable
  Fuseball late-wave acceleration matched his Atari expectation
  (**ARCADE VERIFIED** within that observation). Pulsar late-wave behavior
  appeared correct without an expected or observed vertical speed increase;
  the exact top-end redirect remains **REFERENCE VERIFIED**. Existing movement,
  shooting/scoring, rim interaction, life-loss/re-entry and exit appeared
  normal; Pulsar pulse visuals, disappearing affected near/top connection
  and lane hazard also appeared normal. Everything else tested appeared
  normal, with no new problem or regression observed. These manual findings
  do not verify exact numeric rates, internal trigger ticks or latch timing,
  nor authentic wave composition (**DEVELOPMENT ONLY**). The later all-rim
  completion milestone superseded the former kill-all-only completion policy.

## 13. Level 5 Spike-sensitive Flipper behavior (2026-11-06)

**ROM-BACKED:** The checked-in arcade ROM selects movement program `$53` for
displayed Level 5. `$53` moves the Flipper, then tests the live Spike height of
its current lane. Opcode `$1c` treats zero Spike height as `$ff` and otherwise
allows the flip when `spike_ht >= enemy_along`, including equality. A false
predicate returns to the move-and-test loop; a true predicate starts the normal
flip, with along movement during the turn. The newly occupied lane is tested
after the completed flip and a subsequent along movement. There is no explicit
lock state or random lock/unlock decision.

**ARCADE OBSERVED / MANUALLY ACCEPTED:** Neal manually played production
Level 5 after the `$53` correction and accepted the corrected behavior. Ordinary
Flippers continue climbing below the relevant live Spike tip while the next
below-rim lane change is suppressed; lane changing resumes once the live
threshold permits it. The resulting Spike-lane-following behavior looks and
feels acceptable against Neal's arcade expectation, with no blocking Level 5
gameplay regression observed. This overall acceptance does not claim that Neal
manually isolated every automated shortened-Spike, destroyed-Spike,
Tanker-cargo-depth, or reconstruction edge case.

**CURRENT C# / PROJECT TRANSLATION:** The former Level 5 generic `CanFlip`
behavior did not consult Spike state. The implementation uses a narrow
Level-configuration movement policy. C# `Flipper.Height` grows from 0 at the
far end toward the 400-unit rim, and `Spike.Height` identifies the live tip in
that coordinate model; after each climb step, a below-rim lane change is
permitted when the current-lane Spike is absent/depleted or `Flipper.Height >=
Spike.Height`. This is a C# coordinate translation, not a literal conversion of
ROM bytes. Shortened Spikes therefore release the gate sooner, and live Spike
state is read again rather than latched. Ordinary death/re-entry creates fresh
Flippers using the active Level 5 policy, not an old movement-program phase.

The policy is level-specific: Levels 4 (`$24`), 6 (`$0b`), and 7 (`$24`) do not
inherit the Spike gate; Level 7's manually accepted `2-3-2-2-2` route remains
separate. Natural/near-rim Tanker cargo retains straight-climb behavior
corresponding to ROM `$07`; deep player-shot Level 5 cargo uses the Level 5
policy. The C# `Height <= 370` cargo cutoff reuses the established project
deep-cargo threshold and is an approximation of the ROM `$20` release-depth
selection, not an exact coordinate conversion. Tanker sibling identity and
direction ownership are unchanged.

Automated tests protect below-tip climbing, equality/above-tip release,
destroyed and shortened Spikes, live reevaluation, entry into a Spike lane,
Level 4/6/7 isolation, Tanker release distinctions, re-entry and existing
progression. These tests establish C# behavior only; the listed edge cases are
not represented as individually observed manual checks.

**MANUAL ACCEPTANCE: MANUALLY ACCEPTED.** The accepted gameplay correction
remains Level-5-specific; preserve Levels 4, 6, and 7 as described above.

### Level 5 ordinary Flipper selection correction (2026-11-08)

**ROM-LISTING-BACKED:** The local ROM `min_flippers` table sets Level 5's
minimum to zero, and the ordinary selection paths at `$9a15-$9a86` require a
nonzero minimum. Level 5 therefore has no ordinary bottom-entry Flippers;
its Flipper maximum of five continues to account for active cargo. Tanker
selection and its two Flipper cargo children are separate from that ordinary
Flipper minimum.

**PROJECT TRANSLATION:** Level 5 reuses the C# mixed selector with ordinary
Flipper selection disabled. Cargo Flippers continue through their existing
identity-aware path. On death, an unresolved original Flipper species choice
is cleared and must be selected again under the Level 5 policy; Tanker cargo
is not cleared by this rule.

**EXISTING PROJECT BEHAVIOR PRESERVED:** Production Level 5 keeps its original
supply of 20, identity ledger, four initial Eggs, reserve/release schedule,
Tanker cargo ownership and reconstruction, and completion obligations.
Tanker-released cargo Flippers remain valid. Levels 4, 6, and 7 keep their
independent selection behavior. The ledger, death reconstruction, and cargo
ownership are C# project mechanisms, not claims about literal ROM internals.

**NEAL MANUAL ACCEPTANCE (2026-11-08):** After several production Level 5
playthroughs, Neal accepted this correction. He did not observe any ordinary
Flipper entering directly from the bottom. This is manual acceptance of the
visible Level 5 behavior, not a broader claim of arcade fidelity.

Level 6 admission was a separate evaluation at this checkpoint; its accepted
concurrency closeout is recorded below. The broader observation that C#
levels can take substantially longer to clear than the arcade remains
unresolved and is not explained by this correction.

## Production Level 8 ROM-derived behavior — manually accepted (2026-11-08)

**REV-2-BINARY-CONFIRMED / RAW-ROM-DATA:** Displayed Level 8 is internal level
index 7 and selects shape row 7, with `lev_open[7]=$FF`. The ordered shape has
16 vertices and 15 playable lanes, indexed 0-14, with no vertex-15-to-vertex-0
edge. Raw X bytes are
`10 1E 2C 3A 48 56 64 70 90 9E AC BA C8 D6 E4 F0`; raw Y bytes are
`F0 D0 B0 90 70 50 30 10 10 30 50 70 90 B0 D0 F0`. The angle sectors are
`0D 0D 0D 0D 0D 0D 0D 00 03 03 03 03 03 03 03 00`.

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Presentation values include
scale `$18`, Y3D `$B0`, Y2D `$0060`, Flipper scale `$0240`, tube-color index
`$05`, and Level 1-16 color block `00 04 08 0C C3 07 0B 0B`. These do not
specify C# pixels or RGB values.

**PROJECT TRANSLATION / SCREENSHOT-SUPPORTED ORIENTATION:** C# subtracts `$80`
from each raw coordinate and scales by `25/14`, then reflects centered Y
(`yScreen = -yCentered`) for the screen-down projection. This single Y
reflection preserves all 16 vertices, their order, relative distances and
angles, and the 15-lane open topology. Neal's
`UserData/Screenshots/Level8-orientation.png` shows the endpoints upper-left
and upper-right with the short connecting segment at the bottom. The existing
unreflected mapping put the endpoints below that segment. A Y reflection
corrects only that vertical inversion; X reflection leaves the inversion
unchanged, while 180-degree rotation also swaps the source left/right endpoint
identities and is not required by the evidence. Axis swaps and quarter-turns
put an endpoint on a side rather than placing both endpoints across the top.
`CenterY=300`, `YOffset=0`, blue tube color, initial Blaster lane 7, and
starting Spike height approximately 71.428571 remain project choices. The
Spike value translates ROM `$C8` with `(0xF0 - rawAlong) * 400 /
(0xF0 - 0x10)`. Fifteen starting Spikes occupy lanes 0-14; erosion remains
the existing C# position/height approximation.

**ROM-LISTING-BACKED / PROJECT CORRECTION:** Active ExitZoom now advances
normal player firing and shots, resolves shot-versus-Spike erosion, and checks
the exiting Blaster against the remaining Spike in its current lane. Existing
shot capacity, cooldown, sound, and deterministic input recording remain in
use; enemy-wave simulation remains frozen. These active hazards are independent
of the `AvoidSpikes` presentation policy: Level 8 stays on Standard exit and
does not show the earlier AVOID SPIKES interstitial. Spike collision during
exit uses the existing C# depth-height mapping and starts the normal reverse
zoom/life reconstruction path. If the cleared Level 8 wave remains complete
after a life loss, it retries through Standard exit delay rather than
substituting the Avoid Spikes interstitial.

**PROJECT CONTROL MAPPING / MANUALLY ACCEPTED:** The user-facing
rotational invariant is spinner direction, not screen-left/right. Positive
mouse delta represents physical clockwise rotation; negative delta is
counter-clockwise. Levels 1-7 have clockwise increasing lane order. Level 8's
screenshot-supported Y reflection reverses the signed winding while preserving
ROM vertex and lane identities, so increasing lane indices there follow the
rim counter-clockwise. The movement system derives the clockwise lane-index
step from the tube outline and applies it to spinner delta only. Thus Level 8
clockwise moves toward decreasing lane indices (visually left), and
counter-clockwise toward increasing indices (visually right). Open endpoints
still clamp; no lane wraps across the gap. Keyboard and controller inputs keep
their established screen-direction mapping, and enemy/cargo lane semantics
are unchanged. Levels 1-7 retain their existing spinner mapping.

The generic topology model exposes 15 Level 8 lanes, clamps Blaster motion at
both endpoints, prevents enemy/cargo gap wrapping, and omits the false closing
rim edge. The renderer retains 16 depth rails and draws 15 near- and far-rim
edges. Closed Levels 1-7 retain wraparound behavior.

**REV-2-BINARY-CONFIRMED:** Medium/default supply is 24; the ordinary active
gate is six; Flippers are 0/5, Tankers 1/2, Spikers 2/4, Pulsars 0/0, and
Fuzzballs 0/0. Ordinary bottom selection is limited to Tankers and Spikers;
Tankers carry two Flippers without adding generic supply. Active/released
Flippers and two latent Flipper slots per active Tanker reserve capacity
against the Flipper maximum before another Tanker is selectable. The
deterministic post-minimum selector is a **PROJECT TRANSLATION**, not the exact
ROM Spike-height/random-start policy.

ROM-equivalent Tanker along positions below `$20` use straight Flipper entry
`$07`; positions at or above `$20`, including equality, use Level 8 program
`$19`. Natural Tanker release below `$20` uses `$07`; deep player-shot
destruction uses `$19`. The `$19` route repeats one along interval and a
directed flip, without Level 7's 2/3 reversal program or a Spike test.
Movement speed, firing cadence, direction-bit mapping, and Spike erosion are
not claimed as literal ROM timing.

Death reconstructs generic unresolved supply: species/program choices clear,
latent cargo is lost with its Tanker, released unresolved cargo re-enters as
generic units, and resolved outcomes remain resolved. Level 7 naturally
progresses to Level 8 through the existing approach with score/lives carried
and fresh Super Zapper charges. Generic `--level 8` and recording v2 startup
use the production configuration. At the 2026-11-08 Level 8 closeout
checkpoint, Level 8 was terminal; the accepted Level 9 closeout below
supersedes that production boundary. Restart continues to return to a fresh
Level 1 campaign.

**EXISTING PROJECT BEHAVIOR:** Recording v2, visible/headless playback,
pause/forward/reverse navigation, screenshot capture, and interactive
`--speed` use the generic startup-level representation; `--speed` is not
serialized.

**MANUALLY ARCADE-FIDELITY ACCEPTED:** Neal's final Level 8 play test accepts
the ROM-derived tube shape, corrected screen orientation, open topology and
endpoint presentation, clockwise/counter-clockwise spinner behavior, endpoint
clamping/reversal, and absence of wrap across the gap. Level 8 gameplay also
passes, including the accepted supply/species/cargo behavior, the shallow
`$07` versus deep `$19` Tanker-cargo route, the repeating
one-along-interval/one-flip `$19` result, and starting-Spike presentation.
Active-exit firing and shot movement, shot-versus-Spike interaction, exit
Spike hazards, and corrected retry behavior pass; no blocking Level 8 gameplay
issue remains and no further tuning is currently required. These observations
accept the resulting project behavior, not literal C# coordinate/color/control
translations as Atari hardware constants.

Neal also manually verified an existing Levels 1-7 recording, playback
pause/resume, forward/reverse stepping, and `--speed`, with no observed
regression. Automated tests cover natural Level 7-to-8 progression; no separate
manual result for that exact transition is asserted here. ROM-derived behavior
and project translations above retain their evidence classifications. At this
Level 8 milestone checkpoint, Level 8 was terminal and Level 9 was outside
that milestone; the accepted Level 9 closeout below extends the production
boundary without reopening accepted Level 8 behavior.

## Production Level 1 four-Flipper maximum (2026-11-09)

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Level 1's original supply is
10 and its ordinary enemy is the Flipper. The maximum concurrent active
Flipper count is four. The ROM's separate six-total-active ordinary-enemy
gate is not implemented by this project correction.

**MANUALLY ARCADE-FIDELITY ACCEPTED:** Neal's final production play confirmed
that no more than four Flippers are simultaneously active, fewer Flippers
visibly occupy the tube, ready Eggs wait and later hatch, and all ten
obligations appear and resolve. The wave remains substantial without feeling
artificially sparse. Enemy bullets remain visible and behave normally; rim
pursuit remains threatening, stationary defense is not trivially safe, and
spinner control, player firing, Super Zapper, and death/re-entry remain
normal. Normal Level 1 completion and Level 1-to-2 progression work. Neal also
played and recorded the production campaign through
Levels 1-8 with no blocking regression observed.

**ACCEPTED PRODUCTION RULE:** No-option campaign startup and generic
`--level 1` both enforce the maximum. It remains in force on fresh campaign
and Game Over restart and during death/re-entry. Production Level 1 retains
four starting Eggs, the accepted reserve, 50-tick reserve-release and
approach-selection policy, approach limits, movement, deterministic
lane/direction behavior, 2.5 rim-speed calibration, rim pause/targeting,
firing rules, shot and bullet capacities, collision ordering, scoring, lives,
and Super Zapper behavior.

**PROJECT TRANSLATION / ACTIVE COUNT:** Hatching consults the authoritative
active Flipper collection. Counting begins when the existing hatch path adds a
Flipper and ends when the existing lifecycle removes it. A Flipper with
delayed Zapper resolution still counts. At four active Flippers, another
ready Egg remains unresolved in `ReadyToHatch`; it is not discarded,
returned to reserve, resolved, retargeted, or rerolled. It hatches through the
normal path after a slot opens. The cap checks occupancy before invoking the
hatch factory, so waiting does not consume hatch randomness. This waiting-Egg
mechanism is not the ROM's literal pending-entry structure or timing policy.

Level 1 obligations remain conserved:

`reserve + Eggs + active Flippers + destroyed + rim-cleared = 10`

The cap does not gate Egg release or approach and does not change reserve
timing. It does not add a six-total-active gate or alter other species policy.
Four Eggs begin active and six originals remain in reserve; the existing
50-tick reserve release and approach schedule remain unchanged. Levels 3-8
remain unchanged. No Level 9 work is part of this correction.

**RECORDING / PLAYBACK:** No cap or scenario field is added to the recording
schema. Normal Level 1 recordings, visible playback, and headless playback
start with the production rule automatically. Replay under updated simulation
may change historical trajectories; byte-for-byte historical trajectory
compatibility is not claimed.

**AUTOMATED TEST EVIDENCE:** Startup paths, cap/waiting/accounting,
determinism, Egg timing isolation, firing and bullet rendering, death/re-entry,
Super Zapper, completion/progression, recordings/playback, and Levels 2-8
regressions are covered by tests. These establish project behavior, not arcade
timing.

The manual acceptance covers production behavior and arcade-like feel, not
literal equivalence of every hidden Level 1 timing value or the C# Egg waiting
mechanism. The production Level 1 four-Flipper correction is manually accepted
and closed.

## Production Level 2 four-Flipper maximum (2026-11-09)

Production Level 2 uses the canonical `LevelConfiguration.Level2Square`
through natural campaign progression, generic `--level 2`, death/re-entry,
recording/playback startup and headless simulation. The original supply
remains 12 Flippers. The former development option
`--level2-four-flipper-cap-test` has been removed; the manually accepted
diagnostic behavior is now ordinary production behavior.

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Level 2's maximum is four
active Flippers, unchanged across Easy, Medium, and Hard. Below-rim and rim
Flippers both count from ordinary hatch into the authoritative active
collection until the existing lifecycle removes them, including while delayed
Super Zapper resolution is pending. The separate ROM `max_enm` table value is
six, but its runtime comparison is inclusive rather than a strict six-object
ceiling. That global gate does not independently constrain Flipper-only Level
2 and remains unimplemented.

**PROJECT TRANSLATION:** The production C# hatch path checks the authoritative active
Flipper collection at the existing hatch boundary. At four active Flippers,
the next eligible Egg remains unresolved in `ReadyToHatch`; it is not
destroyed, returned to reserve, rim-cleared, scored, rerolled, or replaced.
It hatches through the ordinary path once capacity opens, using existing
ordering, and no hatch update can transiently create a fifth Flipper. Blocked
waiting consumes no repeated hatch randomness. Release and approach continue
while the cap is full. This waiting behavior is not the ROM's literal
pending-entry mechanism or timing.

The canonical Level 2 supply and schedule remain unchanged: four starting
Eggs, eight reserve originals, 50-active-tick reserve release, maximum Egg
queue four, maximum approaching/ready Eggs two, existing approach-selection
interval, Egg update cadence and lane sequence. Canflip direction/destination
latching, geometry, pivots, collision, shot ownership, movement and randomness
remain unchanged. Firing, two-shot capacity, 77-tick C# holdoff, bullet
visibility/collision, 2.5 rim-speed calibration, rim pursuit, death/re-entry,
Super Zapper scoring/resolution, accounting, completion and Level 2-to-3
progression remain unchanged. No cap metadata or recording-schema version
change was added. Accepted Level 1 remains unchanged, and Levels 3-8 do not
inherit the policy.

Neal's manual A/B comparison of normal production Level 2 with the diagnostic
passed strongly: fewer simultaneous Flippers, below-rim pivots, converging
threats and grouped rim arrivals; more useful breathing room; continued
dangerous rim pursuit and normal visible enemy bullets; and all 12 obligations
entering without an artificially sparse wave. The promoted normal-production
Level 2 also passed manual gameplay acceptance and feels much closer to the
original arcade. Canflip remains accepted, and existing recording files play
back without error. Production Level 2 is **MANUALLY ARCADE-FIDELITY
ACCEPTED**.

The small deep-end mark observed while the cap blocks a ready Egg is the real
unresolved Egg at height zero: **EXPECTED/HARMLESS PROJECT PRESENTATION**. It
is not an enemy, projectile, collision object, or accounting defect. Do not
hide, move or remove it. If this display becomes recurring across future
production levels, revisit it separately (**DEFERRED**). Neal's possible
memory of seeing something similar is **VAGUE ARCADE RECOLLECTION /
UNVERIFIED**. A pending object could be consistent with the arcade, but if so
might be rare in ordinary play because destroying active enemies opens
capacity before an Egg remains visibly blocked for long. This is not arcade
verification or evidence that the C# red mark or waiting-object model matches
the original; evidence is insufficient to decide.

Accepted production Level 1 remains unchanged, as do Levels 3-8. Concurrency
work for later levels requires separate investigation and manual acceptance.
The global ROM `max_enm` gate remains unimplemented.

## Production Level 3 mixed-admission concurrency (2026-11-09)

**ROM-BACKED (local Rev. 2 listing and binary):** Level 3 ordinary entry uses
Flipper/Tanker species availability and minimums alongside seven physical
enemy slots (indices 0 through 6). Ordinary entry allows at most one active
Tanker. The Flipper table maximum of four is not an unconditional hard cap:
latent Tanker cargo reduces Flipper availability by two per carrier using
wrapping byte subtraction, after which availability is clamped to physical
free places. Tankers require nonzero Flipper availability for their cargo,
not two free Flipper units. Rim/live enemies continue to occupy physical
places, and released cargo bypasses ordinary species selection. Level 3's
ordinary entry supply is 15 generic pending entries; it is not a fixed
Flipper/Tanker wave mixture.

Accordingly, Level 3 does not use a simple Level 1/2-style four-Flipper cap.
Wrapping cargo arithmetic can permit Flipper admission above four, while the
seven-place ordinary allocation and one-Tanker availability constrain
ordinary entry. These statements describe the inspected Rev. 2 ROM mechanism,
not an observed or measured arcade population distribution.

**PROJECT DECISION (accepted C# translation):** The production mixed-wave
admission checks ready Eggs before constructing an enemy or committing an
unselected original's stable ledger identity/type. Ordinary admission follows
the ROM-informed one-Tanker rule, Flipper availability arithmetic/minimums,
and seven-place capacity concept. Existing rim, transition, and pending-Zap
enemies remain in the active counts. A blocked Egg waits ready without losing
its identity or retained type. This waiting behavior is the C# translation;
it is not claimed to reproduce the ROM pending-entry structure or timing.
Stable C# ledger identities and the accepted complete two-Flipper Tanker
cargo pair are preserved.

**PROJECT DECISION / PROJECT TRANSLATION (saturation edge):** The ROM's
physical slot allocator can fail to allocate a second child when a Tanker
splits at full occupancy. C# deliberately preserves both cargo identities
and materializes the complete pair, so a release can exceed seven live
objects. Ordinary admission remains blocked until a place opens. This
accepted cargo behavior is not a literal strict seven-live-object
reproduction for every cargo-release case. Neal's manual play did not directly
observe or resolve this internal edge case.

**MANUALLY ARCADE-FIDELITY ACCEPTED (visible gameplay; 2026-11-09):** Neal
manually accepted the resulting Level 3 gameplay, judging, “As far as I can
determine, it is perfect. Exact game play as the arcade game.” His eight
checks passed:

1. Level 3 felt less overcrowded and matched arcade gameplay.
2. More than one Tanker was not observed simultaneously through normal entry.
3. Tanker destruction still released both Flippers normally.
4. Entry cadence looked natural, with no obvious freezing or unnatural gaps.
5. Flipper population varied naturally rather than appearing rigidly capped
   at four.
6. Death and reentry behaved normally.
7. Super Zapper behavior remained normal.
8. Rim combat and eventual level completion remained normal.

This arcade-fidelity judgment applies to the visible gameplay Neal tested. It
does not convert the C# waiting mechanism, stable identity ledger, or complete
pair at saturation into ROM-backed behavior, nor does it establish hidden
implementation equivalence or exact timing. The Level 3 concurrency
investigation and accepted milestone are closed; Level 4 concurrency is
outside this scope and requires its own investigation and acceptance.

## Production Level 4 concurrency and ordinary admission (2026-11-09)

**ROM-BACKED (local Rev. 2 listing):** The investigated default displayed
Level 4 has 17 generic original pending entries. Ordinary entry selects only
Flippers (minimum 1, maximum 4) and Spikers (minimum 1, maximum 2); Tanker,
Pulsar, and Fuseball ordinary availability is zero. Seven physical places are
shared, and an unmet Spiker minimum has priority over an unmet Flipper
minimum. Consequently four Flippers plus two Spikers may exhaust ordinary
species availability while one physical place remains open. This is not a
global four-Flipper cap. Rim and other still-live enemies continue occupying
physical capacity. Late Tankers arise through terminal Spiker conversion
after generic pending supply is exhausted, not ordinary Tanker entry;
released cargo bypasses ordinary species selection.

**PROJECT TRANSLATION / APPROXIMATION:** The C# project preserves stable
original/cargo identities and exact accounting rather than reproducing the
ROM's generic reconstruction mechanism literally. While its mapping of
generic original pending supply remains, an intermediate Spiker retreat
returns the same identity through reserve/Egg instead of implementing live
shortest-Spike hopping. At zero mapped pending supply, the same original
identity converts at the C# retreat boundary; that boundary is an
approximation, not literal ROM timing or coordinates, and prevents endless
final-Spiker recycling. Retained converted Tankers may reenter under physical
headroom while preserving identity, type, and cargo; this is not ordinary
Tanker admission. Complete cargo pairs are preserved on release and may
temporarily exceed seven live C# objects; ordinary admission waits until
capacity reopens. Strict seven-live-object fidelity is not claimed at that
saturation edge.

**MANUALLY ARCADE-FIDELITY ACCEPTED (visible gameplay):** Neal's judgment was,
“As far as I can determine, Level 4 is identical to the arcade game.” This is
strong acceptance of the visible gameplay he tested, not hidden internal
behavior. It does not promote the accepted C# identity, retreat, reentry, or
cargo-saturation translations to ROM-backed facts.

**AUTOMATED VALIDATION:** Final Release validation passed: 39 focused Level 4
tests, 1,154 tests in the affected test project and full solution, and a full
solution Release build with 0 warnings and 0 errors. The historical Debug
VSTest attempt remains blocked before test execution by Windows Application
Control `0x800711C7`; this is an infrastructure/security block, not a
gameplay defect or a passing test result. The separate Release route
completed without changing or bypassing Windows security.

## Production Level 5 concurrency and death reconstruction (2026-11-10)

**ROM-BACKED (local Rev. 2 listing):** Displayed Level 5 has 20 generic
pending originals on Easy/Medium and 23 on Hard. Its ordinary
minimum/maximum values are Flipper 0/5, Tanker 1/1, Spiker 2/3, Pulsar 0/0,
and Fuseball 0/0. Seven shared physical enemy places are used. Unmet Spiker
minimum 2 precedes Tanker minimum 1. A positive Flipper availability does
not make Flipper ordinarily selectable because the minimum is zero. Latent
Tanker cargo subtracts from Flipper availability but occupies no physical
place; released cargo bypasses ordinary species selection. Ordinary species
availability can stop entry while places remain open. At zero generic
pending supply, the same live Spiker converts in place to a
Flipper-carrying Tanker; this is not ordinary Tanker admission. Species
maxima constrain ordinary admissions, not all late-wave live populations.

**ACCEPTED PROJECT TRANSLATION:** Canonical production Level 5 now uses its
own Tanker/Spiker admission policy, minima/maxima, seven-place ordinary
headroom, latent-cargo accounting, and terminal Spiker conversion. Ready
Eggs blocked by current constraints wait with identity intact and without
repeated selection randomness. Converted Tankers preserve project identity
and cargo accounting and reenter based on physical headroom rather than the
ordinary Tanker maximum. Complete cargo pairs retain their identities even
if their release temporarily exceeds seven live C# objects; ordinary
admission waits for headroom.

**PROJECT TRANSLATION / APPROXIMATION:** The shortest-Spike `$CC` threshold
is mapped through the established ROM-along/world-height conversion (about
64.29 C# world-height units), not treated as a literal coordinate. Stable
ledger identities, Egg waiting, admission cadence, and the C# retreat
boundary are project mechanisms, not literal Atari identities or timing.

**ROM-BACKED CONCEPT:** Death reconstruction returns active enemies to
generic pending supply rather than preserving a fixed species recipe.

**ARCADE-OBSERVED (Neal):** Final manual acceptance confirmed that unresolved
quantity survives reconstruction while the pre-death Flipper species and
presentation do not: individual Flippers do not return from the bottom or
reappear on the rim, and the reconstructed Level 5 obligations later use
ordinary Tanker/Spiker selection. Neal directly observed four unresolved
enemies becoming four obligations and eight unresolved materialized cargo
Flippers becoming eight obligations rather than four former-Tanker
obligations. His final acceptance was: “The bug no longer is present in
level 5. Level 5 plays as expected. No regressions in levels 1-4.”

**ACCEPTED C# RECONSTRUCTION TRANSLATION:** Each unresolved materialized
cargo child is converted from its historical cargo identity into one fresh,
unselected generic original obligation; the two children are not collapsed
into their former Tanker. Resolved cargo remains terminal, and latent,
unreleased cargo does not add obligations. The old Flipper species,
cargo-Egg presentation, lane, height, and rim placement are not retained.
New obligations pass through ordinary Level 5 Tanker/Spiker selection.
Repeated deaths preserve the then-current unresolved quantity. This
one-child mapping and stable ledger identity scheme are not asserted as
literal Atari identity behavior.

**REJECTED PRESENTATIONS:** Cargo-Egg reconstruction was rejected because it
caused individual Flippers to enter from the bottom after death. Captured
position/in-tube Flipper restoration was rejected because it retained
Flipper presentation and could make Flippers reappear on the rim. Historical
reports preserve both experiments.

**AUTOMATED VALIDATION:** The corrected candidate passed 7 focused generic
reconstruction tests, 88 focused Level 5/ledger/cargo tests, 767 affected
regressions, and 1,171 full Release solution tests, all with 0 failures and
0 skips. The full Release solution build passed with 0 warnings and 0
errors; VSTest executed each test stage. The final closeout validation and
repository disposition are recorded in the paired AI report.

**FIDELITY BOUNDARIES:** ROM ordinary admission pauses during `zap_running`,
but the accepted C# Super Zapper lifecycle was not redesigned around this
gate. Neal's manual acceptance does not establish hidden zap timing,
coordinate, or admission-cadence equivalence. Strict seven-live-object
fidelity during complete cargo-pair release and hard-mode supply variation
in C# remain outside this milestone. No Level 6 concurrency work was begun.

## Production Level 6 concurrency and Tanker-cargo movement (2026-11-10)

**ROM-BACKED (local Rev. 2 listing):** Default Easy/Medium supply is 22
generic pending originals; Hard supply is 25, without a separate C# Hard
supply mode. Ordinary minima/maximums are Flipper 0/5, Tanker 1/2, Spiker
2/4, Pulsar 0/0, and Fuseball 0/0. Seven shared physical enemy places
constrain ordinary admission; active enemies remain occupants through climb,
retreat, transition, and rim states. Flippers are not ordinary candidates
because their minimum is zero, even when availability is positive; unmet Spiker
minimum precedes Tanker minimum. Latent Tanker cargo reduces Flipper
availability without occupying a place. Released cargo occupies places and
bypasses ordinary species selection. Ordinary availability may stop with an
unused place; species maxima are ordinary-admission limits, not absolute
late-wave populations.

After both minima are met, when Tankers and Spikers are available, the
selector reads the current pending entry's segment Spike, not a global
shortest-Spike scan. A depleted segment's zero value is represented by `$FF`;
values `>= $CC` select Spiker, and values below `$CC` select Tanker. A
retreating Spiker converts in place to a Flipper-carrying Tanker only when
generic pending supply is actually zero, not merely when ordinary admission
is blocked. Conversion bypasses ordinary Tanker availability and can exceed
the ordinary maximum of two. The accepted C# conversion preserves project
identity/accounting semantics; it does not reproduce literal ROM identities.

**ROM-BACKED DEATH RECONSTRUCTION:** Active physical enemies plus remaining
generic pending supply become generic pending obligations; active species
identity is not retained. A live Tanker with latent cargo is one active
obligation, not three. Every unresolved materialized cargo child is one
obligation.

**ACCEPTED C# RECONSTRUCTION TRANSLATION:** The canonical Level 6 ledger
clears pre-death species commitments and conserves unresolved quantity.
Terminal outcomes remain terminal; latent cargo does not add obligations;
materialized cargo contributes individually, and repeated death conserves the
then-current unresolved quantity. Stable C# identities are accounting
machinery, not literal ROM identity reproduction. This Level 6 acceptance is
separate from the earlier Level 5 arcade observations that motivated the
generic-obligation translation.

**PROJECT TRANSLATIONS / APPROXIMATIONS:** C# maps the pending Egg lane
directly to its Level 6 segment and translates live Spike height using the
existing ROM-along mapping. A missing depleted Spike maps to the ROM `$FF`
sentinel. Neither C# height nor the mapping is asserted as literal ROM
coordinates. The C# Tanker-cargo pair retains both child identities and
materializes both; a complete-pair release may temporarily exceed the ROM's
seven physical places, after which ordinary admission waits for headroom.
This is a project translation, not strict ROM slot-allocation fidelity.

**ROM-BACKED TANKER-CARGO MOVEMENT:** Deep cargo at ROM
`enemy_along >= $20` uses Level 6 program `$0b`: eight along-tube advances,
then a lane flip at fixed depth, followed immediately by another eight
advances. The program does not script a direction reversal; the two children
begin with opposite direction bits. Near-rim/natural cargo below `$20` uses
`$07`, which climbs straight without repeating below-rim lane flips; normal
top/rim handling follows.

**ACCEPTED C# MOVEMENT TRANSLATION / APPROXIMATION:** The existing Tanker
ROM-along-position conversion and `$20` boundary select the Level 6 cargo
mode without claiming coordinate identity. `$0b` uses eight C# climb
advances, holds depth throughout its flip, and immediately starts the next
interval without a generic below-rim pause. `$07` climbs straight below the
rim. Both paths use the existing accepted rim behavior.

**NEAL'S LEVEL 6 MANUAL ACCEPTANCE (ARCADE-OBSERVED, VISIBLE SCOPE):** Neal
accepted ordinary Level 6 admission and manual gameplay; the repeatable
first-ten-second pending-lane depleted-Spike crash is resolved. He manually
compared the deep-release cadence frame by frame: straight movement, one
flip with no visible climb, another straight interval, persistent direction,
and opposite travel directions for the pair. He separately accepted natural/
near-rim cargo behavior. No Level 1-5 regression was reported. These
observations do not establish hidden ROM counters or literal coordinate/
timing identity.

**AUTOMATED VALIDATION:** Focused Release Level 6/admission/cargo/firing
tests passed 43/43. Affected Release regressions for cargo, Flipper,
Spiker/Spike, death/re-entry, Super Zapper, progression, rim,
recording/playback, and Levels 1-5/7-8 passed 777/777. The full
`dotnet test TempestCSharp.slnx --configuration Release --blame-hang-timeout 5min`
run passed 1,189/1,189 with no skipped tests; the Release solution build
passed with zero warnings and errors. VSTest completed without a blame
sequence file.

**DEFERRED:** ROM ordinary enemy creation pauses while `zap_running` is
active; C# has no literal equivalent admission pause, and this work does not
add one. Manual acceptance does not establish hidden Super Zapper timing.
Level 7 concurrency, other-level movement programs, and shared movement
refactoring are outside this Level 6 closeout.

## Production Level 9 ROM-derived behavior and Spiker correction — manually accepted (2026-11-12)

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Displayed Level 9 selects
shape row 13 (`lev_remap=$0D`). Its 16 ordered vertices form an open stepped
tube with 15 playable lanes (0–14), no lane 15 and no closing edge. The ROM
shape, angle and presentation data remain distinct from their C# rendering
translation. Medium/default supply is 27, the ordinary active-entry gate is
six, and the ordinary type limits are Tanker 1–2 and Spiker 2–4. Ordinary
Flippers, Pulsars and Fuseballs are excluded. The deterministic post-minimum
Tanker/Spiker selector is a project approximation, not an assertion of exact
ROM selection behavior.

**LEVEL 9 `$53` AND TANKER CARGO:** The Level 9 Flipper route performs its
along movement and then checks the live Spike on its current lane; it may
turn at equality or above the live tip, but remains on that lane below the
tip. Missing/depleted Spikes permit the turn. Natural and shallow Tanker
cargo use straight `$07`; deep shot-released cargo at raw along `$20` and
above uses `$53`. The C# route is a project translation of the ROM behavior.
Fifteen starting Spikes use the accepted project height translation of about
85.7143 C# depth units, not a literal ROM height. Tanker latent cargo
accounting, final-pending Spiker-to-Tanker conversion, the six-unit ordinary
gate and generic death reconstruction are included in the accepted
implementation.

**MANUALLY ACCEPTED LEVEL 9 MECHANICS:** Neal reports that the overall
Level 9 mechanics pass manual testing. This accepts the implemented gameplay
at the stated overall scope; it does not claim that Neal visually inspected
invisible ledger identities or every synthetic edge case. The exact natural
Level 8→9 transition has automated progression coverage, but no separate
manual transition acceptance is asserted.

**ARCADE/MAME-OBSERVED RELATIVE-SPEED REQUIREMENT / MANUALLY ACCEPTED RESULT:**
Spiker projectiles must travel visibly faster than their firing Spiker. The
corrected Level 9 candidate satisfies this relationship and closes the
manually rejected projectile-lag defect. Normal Level 9 production Spiker
speed is the C# **PROJECT CALIBRATION** 2.0 depth units per active step;
shared projectile movement remains 3.0. The numeric 2.0 value is not a ROM
measurement or a claim of exact absolute arcade speed.

**UNRESOLVED SPEED EVIDENCE AND DEFERRED CROSS-LEVEL WORK:** The bounded ROM
static trace yields equal Level 9 Spiker/projectile movement fields, which
does not reconcile the observed projectile-faster relationship. This
ROM/static contradiction remains unresolved. Neal reports that C# currently
feels significantly more difficult/faster than the arcade across implemented
levels, so absolute Level 9 speed equivalence cannot be isolated; no further
Level-9-only tuning is wanted. A separate whole-game difficulty/timing
investigation must consider interacting movement, firing, collision and
simulation timing rather than assuming one global multiplier. The inherited
Spiker/projectile relationship risk in the Level 4 candidate and production
Levels 5, 6 and 8 is a distinct follow-up; Levels 1–8 remain accepted/frozen
and are not modified here.

**HISTORICAL PRODUCTION SCOPE (2026-11-12):** At this Level 9 closeout,
Level 9 was the terminal production level and Level 10 was not yet in the
campaign. Later accepted integrations superseded that boundary: production
continued `9 -> 10 -> 11 -> 12 -> 13`, with Level 13 terminal at that
checkpoint. Subsequent work extended the chain through Level 15.

**PROGRESSION, RECORDING AND TERMINAL BOUNDARY (AT THIS CLOSEOUT):** Natural Level 8→9
progression, direct `--level 9`, Level 9 recording/playback startup and
headless playback are covered by automated tests. The Level 8→9 handoff is not
separately manually accepted. At that time, Level 9 was the terminal production
level; production Level 10 remained unimplemented. The later development-only
diagnostic Level 10 presentation is specified separately below. The optional numeric
`--level9-spiker-speed` override and its version-2 recording metadata are
DEVELOPMENT ONLY calibration tooling; normal production stays at 2.0, and
legacy recordings without override metadata remain compatible.

## Diagnostic Level 10 Atari-presentation candidate — manually accepted (2026-11-17)

**HISTORICAL SCOPE:** The campaign exclusion below describes this 2026-11-17
closeout, not the current accepted production integration. Level 10 was later
wired into production between Levels 9 and 11 and Neal manually accepted
startup and progression on 2026-11-23. Its accepted Level-7-like gameplay and
presentation remain unchanged and do not establish authentic arcade Level 10
gameplay.

**HISTORICAL DEVELOPMENT-ONLY SCOPE (2026-11-17):** At this closeout, direct
`--level 10` selected Level-7-like diagnostic gameplay on the recovered Rev. 2
Level 10 open shape-row-9 geometry, outside natural production progression.
The 2026-11-23 integration made this configuration production Level 10.
Its preserved gameplay remains a PROJECT TRANSLATION, not an authentic
Level 10 arcade-gameplay implementation.

**ROM-BACKED GEOMETRY / PROJECT TRANSLATION:** Level 10 retains the recovered
16-point open geometry and 15 playable lanes. Raw Level 10 geometry and
presentation metadata are ROM-backed; the established raw-coordinate
normalization, Y reflection, reciprocal projection, and final screen-space
placement are project translations rather than direct Atari mathbox/DVG
claims.

**NEAL MANUAL ACCEPTANCE — PASS (2026-11-17):** Neal replayed the existing
genuine-geometry Level 10 recording with `--atari-presentation` and judged its
placement perfect and gameplay perfect. No further bug regression was
observed, and the characteristic depth-dependent enemy slowdown defect was
absent during that replay.

**FROZEN ACCEPTED PLACEMENT:** The final Level 10 screen-space Y placement is
+50 logical pixels downward. This post-projection translation preserves the
accepted horizontal center, model geometry, perspective/depth response, and
tube/entity registration. It is frozen unless a future independently
demonstrated regression requires reopening the candidate.

**PRESERVED BEHAVIOR:** This closeout changes no gameplay, entity movement,
timing, simulation state, Level 7 behavior, Levels 1-9, or production
progression. Recording/playback continues to preserve direct diagnostic
Level 10 startup identity in both standard and Atari-presentation modes.

## Level 15 tube identity correction and Levels 11-16 mapping

**ARCADE-OBSERVED:** Neal identifies the preserved open direct-start candidate
as the arcade Level 15 tube and has manually tested this existing candidate.
Neal accepts its gameplay after manually confirming both the corrected
starting-Spike length and terminal-Spiker behavior. These results do not claim
broader arcade perfection.

**ROM/DISASSEMBLY-BACKED MAPPING:** The ROM stores `p1_level` zero-based;
displayed Level `N` uses lookup index `N-1`. The geometry setup calls
`get_tube_no`, indexes `lev_remap` by that lookup index, then indexes the
ordered `lev_x`, `lev_y`, `lev_angle`, and per-tube presentation arrays by the
remapped shape row. The relevant encounter-order remap entries are:

| Displayed level | Lookup index | Shape row |
|---:|---:|---:|
| 11 | 10 | 8 |
| 12 | 11 | 12 |
| 13 | 12 | 14 |
| 14 | 13 | 15 |
| 15 | 14 | 10 |
| 16 | 15 | 11 |

The previous candidate copied `lev_x[10]`, `lev_y[10]`, and
`lev_angle[10]` (shape row 10), and copied row-10 metadata, but labeled those
bytes using the different value `lev_remap[10]=$08`. That conflated the
lookup index with its remapped table row. `lev_remap[10]=$08` correctly
identifies displayed Level 11's genuine shape row 8; it does not identify the
candidate geometry. `lev_remap[14]=$0A` identifies shape row 10 as displayed
Level 15. This is an indexing/translation error in the prior C# recovery, not
a ROM level-cycle exception or an off-by-one in the ROM lookup.

**LEVEL 11 GEOMETRY EVIDENCE — ROM-BACKED:** Shape row 8 is
open (`lev_open=$FF`), with ordered X values
`10 1E 2D 3C 4B 5A 69 78 87 96 A5 B4 C3 D2 E1 F0`, ordered Y values all
`40`, and 16 zero angle bytes. Its raw presentation values are scale `$0A`,
camera height `$A0`, Y offset `$0100`, and Flipper scale `$02D0` (low `$50`,
high `$05`). At the original investigation this was evidence for a future
Level 11 implementation rather than an accepted production level. Subsequent
work implemented and accepted Levels 11-15; Level 16 remains unimplemented.

**DISPLAY, TUBE, AND GAMEPLAY IDENTITIES:** Geometry lookup index, remapped
shape row, and effective gameplay-parameter level are separate. At
`$92C5-$92D4`, the gameplay loader converts zero-based `curlevel` to effective
parameter level `curlevel+1`; geometry selection uses zero-based
`p1_level` and `lev_remap`. The accepted Level 15 configuration preserves
the recovered row-10 geometry and uses displayed identity 15, lookup index
14, shape row 10. Its configuration retains the separately established
displayed-Level-11 gameplay parameter row as an accepted project baseline; it does not claim
those parameters belong to Level 15. Starting-Spike height is independently
taken from the Level 15 ROM parameter row below.

**PROGRESSION BOUNDARY — PROJECT DECISION:** Production progresses from
Level 14 to the accepted Level 15 configuration. Level 15 is terminal until
Level 16 is implemented. Both `--level 15` and `--start-level 15` start it as
a fresh production game.

**ROM-BACKED STARTING SPIKE / PROJECT TRANSLATION:** The gameplay parameter
loader at `$92C5-$92D4` converts zero-based `curlevel` to the effective
1-based level (`curlevel+1`). Its table pointer `$9657` selects the
`wave_spikeht` table at `$9607_53`, whose range begins at level 1; the Level 15
entry is `$A0`. `set_enm_and_spikes` reads that parameter and copies it into
the ROM `spike_ht` slots. It is an along-tube coordinate, not a C# height:
the ROM's `$10-$F0` span maps to the C# far-end-to-rim `Level.Depth` domain
using `(0xF0 - raw) * Level.Depth / (0xF0 - 0x10)`. Level 15 therefore starts
at `(0xF0 - 0xA0) * 400 / 224`, approximately `142.857` C# height. The prior
candidate used Level 11's `$B0` byte and calculated
`0xB0 * Level.Depth / 224f` (approximately `314.286`), treating the coordinate
as a positive C# height. The starting-Spike correction is confined to Level 15
configuration; Spike initialization, count, lanes, extension, collision, and
scoring remain unchanged. Neal manually retested and accepted the corrected
starting-Spike length. The project conversion is not a claim that the ROM
coordinate is a literal rendered pixel height.

**PROJECT TRANSLATION — TERMINAL SPIKER, MANUALLY ACCEPTED:** The read-only
investigation classified the cycling defect as the direct Level 15 candidate
not being wired into the existing terminal-Spiker lifecycle, not as a
demonstrated regression. For this accepted baseline, the shared
terminal lifecycle now applies: while generic pending originals remain, the
same Spiker identity restarts; at zero pending originals, that same active
identity converts in place to a Tanker through the existing ledger path and
retains exactly two owned latent cargo identities. Ordinary Tanker-selection
capacity and unrelated active enemies do not block this conversion. The
converted Tanker and cargo obligations continue to block normal and all-rim
completion until resolved. Neal manually retested and confirmed the endless
terminal-Spiker cycling defect is fixed. This is acceptance of the C# project
translation for the accepted configuration, not a claim of literal ROM
identity or lifecycle behavior.

**PRESENTATION STATUS — PROJECT DECISION:** Neal accepted direct Level 15's
per-level tube presentation defaults: Y gain `1.15`, scale `1`, vertical
offset `75`, and depth-Y gain `1`. These values are frozen and separate from
the ROM-derived Spike translation. The existing presentation path and geometry
remain unchanged.

## First-pass per-level Atari-presentation calibration

**PROJECT DECISION — MANUALLY SELECTED FIRST PASS:** Neal manually tested the
implemented/diagnostic Atari presentations with fixed viewport guides and
selected the following good-enough values. They are presentation calibrations
based on Neal's manual visual selection, not ROM-derived gameplay geometry or
claims about Atari tube dimensions. The values are intentionally level-specific;
do not infer a shared formula or normalize them. Levels 1-12 retain their
previously accepted values. Neal also manually accepted Level 13's values
against MAME; its depth-Y value is a separate PROJECT TRANSLATION described
below. The Level 15 calibration was separately manually accepted before its
campaign promotion; Neal accepted Level 16's calibration at final closeout.
Manual gameplay remains
the final authority for visual fidelity and playability.

| Displayed level | Tube Y gain | Tube scale | Vertical offset |
|---:|---:|---:|---:|
| 1 | 1.4 | 0.8 | +35 |
| 2 | 1.0 | 1.1 | +35 |
| 3 | 1.2 | 0.97 | +35 |
| 4 | 1.0 | 1.0 | +35 |
| 5 | 1.0 | 1.2 | +15 |
| 6 | 1.0 | 1.28 | +15 |
| 7 | 1.3 | 0.9 | -25 |
| 8 | 1.0 | 1.0 | -75 |
| 9 | 1.5 | 1.05 | -150 |
| 10 (diagnostic) | 1.2 | 0.9 | +15 |
| 11 | 1.5 | 1.1 | 0 |
| 12 | 1.3 | 0.8 | 0 |
| 13 | 1.2 | 1.0 | 0 |
| 14 | 1.0 | 1.1 | +200 |
| 15 | 1.15 | 1.0 | +75 |
| 16 | 1.1 | 1.0 | +100 |

When Atari presentation is enabled and no diagnostic value is supplied, all
selected tube values follow the currently displayed level during direct
startup, progression, visible playback, and presentation transitions. The
Level 10 retains its existing gameplay role in the campaign. Level 15 uses its
accepted calibration from the table and depth-Y gain `1`; Level 16 uses its
accepted calibration and depth-Y gain `1`.
Legacy/non-Atari presentation is unchanged.

**DEVELOPMENT ONLY — DEPTH-Y GAIN:** `--tube-depth-y-gain <value>` is a
generally available finite signed diagnostic for supported Atari-presentation
levels. It independently scales the reciprocal-depth camera-origin Y
contribution: `1` preserves the previous behavior, `0` removes that
depth-dependent contribution, values between 0 and 1 reduce it, values above 1
exaggerate it, and negative values reverse it. It is independent of tube
Y-gain, scale, and vertical-offset controls. The neutral default remains `1`
except Level 13's accepted `0.3`. This Level 13 value is a manually accepted
**PROJECT TRANSLATION**, not an Atari ROM constant; the raw camera-height
metadata is unchanged. The control addresses the shared depth-dependent
camera-origin degree of freedom and does not change model geometry, the
near-rim affine silhouette, common placement, HUD, or depth-size ratio.

**DEVELOPMENT ONLY:** The fixed yellow calibration guides are normally off.
`--calibration-guides` with `--atari-presentation` enables the accepted
yellow guides spanning the portrait viewport at host Y=180 and Y=1210,
including in paused frames and screenshots. They remain fixed in final
presentation coordinates; presentation diagnostics do not transform them.

`--tube-y-gain`, `--tube-scale`, and `--tube-vertical-offset` remain
presentation-only absolute per-dimension overrides: an explicit value replaces
only that dimension's selected level value, while omitted dimensions continue
to use the table. These values do not enter gameplay state, recording data,
geometry, or simulation timing. Tube and attached presentation remain
registered, and the accepted frozen ExitZoom focal behavior is preserved.

## Accepted Level 11 closeout

**ARCADE-OBSERVED — MANUAL ACCEPTANCE:** Neal accepted genuine Level 11
production gameplay and its accepted Level 11 Atari-presentation calibration.
Displayed Level 11 uses ROM shape row 8, open topology, 16 ordered ROM points,
15 playable lanes, corrected collinear orientation, and valid model-frame
mapping. Spinner convention is clockwise -> left and counterclockwise -> right.
Direct Fuseball behavior, initial Spike length, Spike routing/collision/growth,
terminal Spiker-to-Tanker conversion, ordinary $24 Flipper routing,
$07/$24 Tanker-cargo behavior, enemies, firing, Super Zapper, death/re-entry,
HUD, and wave completion passed manual gameplay testing.

**PROJECT DECISION — PRESENTATION:** Level 11's accepted first-pass calibration
is tube Y gain `1.5`, tube scale `1.1`, and vertical offset `0`. It is now the
normal Level 11 default; `--tube-y-gain`, `--tube-scale`,
`--tube-vertical-offset`, and `--calibration-guides` remain absolute diagnostic
controls. This does not change Levels 1-10.

**ROM-BACKED + PROJECT TRANSLATION:** The terminal Fuseball pending-supply
correction uses pending generic supply as the terminal decision state and
translated toward-rim boundaries in the C# movement state machine. It does not
use a fixed extra-cycle count. The ROM-backed result is accepted as good enough;
remaining late-wave visible timing uncertainty is deferred and must not block
Level 11 closure.

**HISTORICAL PRODUCTION BOUNDARY:** At this Level 11 closeout, Level 11 was
terminal and Level 12 was unimplemented. The 2026-11-23 accepted integration
implemented production Level 12 and made it terminal at that checkpoint.
Subsequent accepted work extended the chain through Level 15.

## Level 8 Atari presentation - manually accepted (2026-11-17)

**ROM-BACKED INPUT / PROJECT TRANSLATION:** Displayed Level 8 uses the already
recovered Rev. 2 shape-7 geometry, tube-table index 7 metadata, and the
existing `LevelLoader.LoadLevel8OpenTube` production geometry. Atari
presentation uses the existing Level 8 model-frame mapping and shared
projector for the tube and gameplay entity anchors. The final placement is a
project translation, not an Atari ROM placement constant.

**NEAL MANUAL ACCEPTANCE - PASS:** Neal reports all Level 8
`--atari-presentation` manual tests passed, no regressions were observed, and
the visuals look perfect. No further Level 8 presentation work is wanted.

**FROZEN ACCEPTED PRESENTATION TRANSLATION:** The final logical Y placement is
**+212.28139**, applied after projection to the Level 8 tube points and entity
anchors. It centers the complete tube envelope vertically in the
HUD-cleared gameplay composition without an X correction. This Level-8-specific
placement is frozen; changing it or the geometry, metadata selection,
projection, scale, perspective, or entity presentation requires a separately
demonstrated regression or an explicitly authorized new milestone.

**PRESERVED BEHAVIOR:** This milestone changes presentation only. Gameplay,
simulation timing, RNG, recording/playback simulation, and entity behavior
remain unchanged. The accepted diagnostic Level 10 +50 logical-pixel
placement remains frozen, and Level 7's separate presentation investigation
is unchanged.

## Level 9 Atari presentation - manually accepted (2026-11-17)

**ROM-BACKED INPUT / PROJECT TRANSLATION:** Displayed Level 9 uses the
recovered Rev. 2 geometry and existing Level 9 ROM presentation metadata.
Displayed Level 9 selects shape row 13 with 16 ordered vertices, open topology,
and 15 playable lanes. The existing model-frame mapping and shared tube/entity
projection path remain in use. Recovered geometry and presentation metadata
retain their existing ROM/Rev. 2 evidence classifications. The C# model-frame
mapping and final placement are project translations, not Atari ROM constants
or claims of hardware-equivalent rendering.

**NEAL MANUAL ACCEPTANCE - PASS:** Neal reports that Level 9 tube
presentation, open topology, horizontal placement, vertical placement beneath
the HUD, Blaster/rim registration, enemy registration, player/enemy shot
registration, along-tube motion, rim motion, and gameplay all passed manual
testing. No regressions were observed, and nothing more needs to be changed.

**FROZEN ACCEPTED PRESENTATION TRANSLATION:** The accepted final
Level-9-specific post-projection logical Y placement is **+180.96825**. No
horizontal correction is required. The existing recovered geometry and
coherent shared tube/entity projector remain in use. Level 9 presentation is
frozen: geometry, shape-row selection, point order, topology, lane count,
projection, perspective, scale, horizontal and vertical placement, entity
registration, motion presentation, gameplay timing, and gameplay mechanics
are not to be reopened or retuned without a separately demonstrated
regression or an explicitly authorized future milestone.

**PRESERVED BEHAVIOR:** This milestone changes presentation only. Gameplay,
simulation timing, RNG, recording/playback simulation, and entity behavior
remain unchanged.

## Blaster Atari-presentation rim orientation - manually accepted (2026-11-17)

**PROJECT DECISION — MANUAL ACCEPTANCE (PASS):** In ordinary
Atari-presentation `Playing`, the Blaster body stays outside the visible rim
through ordinary rim movement and direction changes. Neal accepted this
outward orientation and does not want another adjustment.

**PROJECT TRANSLATION:** The render-only correction derives the tube-interior
side from the projected near-to-far rails for the Blaster's current rim edge
and chooses the opposite normal. This shared geometry method covers open and
closed tubes, reflected presentation geometry, and movement-direction
changes; it does not use per-level hardcoded normal signs. The correction
preserves the rim anchor and all gameplay state/behavior, including lane
identity, movement, spinner response, highlighted lane, firing, collision,
and the existing six-line Blaster artwork. Its scope is Atari-presentation
`Playing`, not exit, Approach, transition, death, or legacy rendering.

**BRIGHTNESS DECISION:** The temporary RGB-multiplier experiment showed that
values below 1.0 visibly dim the Blaster, but values above 1.0 provide no
useful visible improvement. No brightness increase or other production
brightness change will be pursued. The existing yellow Blaster
color/intensity remains unchanged and accepted as-is. The temporary
`--blaster-brightness` diagnostic and its CLI, configuration, renderer, and
test surface are removed. This concludes a diagnostic experiment; it is not a
gameplay or presentation failure.

**EVIDENCE AND PRESERVATION:** The manually accepted C# visual result is a
project decision, while selecting the exterior side from projected rail
geometry is a project translation; neither is classified as ROM-backed.
Gameplay position/movement, simulation, and recording/playback formats remain
unchanged. Accepted Levels 8 (+212.28139), 9 (+180.96825), and diagnostic
Level 10 (+50) placements remain frozen. Level 7 architecture and the
separate Blaster-exit presentation defect remain outside this closeout.

## Blaster Exit/Approach scale correction — manually accepted and frozen (2026-11-17)

**PROJECT DECISION — MANUAL ACCEPTANCE (PASS):** Neal reports that the
Blaster tube-exit defect is fixed on all tested levels, the previous extreme
Blaster stretching during exit is gone, and no further work is wanted on this
defect.

**PROJECT TRANSLATION — PRESENTATION ONLY:** During shared Blaster travel,
height is the active presentation adapter's local scale at live Blaster depth
and active presentation offsets/K/ZOffset, normalized by that adapter's scale
at the normal gameplay rim with no Approach offsets and baseline K=70,
ZOffset=5. The stable baseline is evaluated without mutating live camera state.
This accepted project correction addresses the established scale regression;
it is not asserted to be literal Atari ROM or hardware behavior.

The correction is frozen. Gameplay and exit simulation are unchanged.
Ordinary Playing orientation and the current yellow color/intensity remain
accepted; the brightness diagnostic remains removed. Accepted Levels 8
(+212.28139), 9 (+180.96825), and 10 (+50) placements are unchanged, and
Level 7-specific architecture was not changed. Do not retune Blaster sizes,
scale normalization/baseline, exit or Approach cameras, tube geometry or
projection, or accepted level placements absent a separately demonstrated
regression or an explicitly authorized milestone.

## ExitZoom focal compensation — manually accepted and frozen (2026-11-18)

**PROJECT TRANSLATION — MANUAL ACCEPTANCE (PASS):** Neal reports that the
ExitZoom focal-point regression is fixed: Level 5 remains fixed, Levels 8 and
9 now exit properly, ordinary Playing presentation remains correct, and
gameplay remains normal. Neal wants no further work on this bug. The correction
is presentation-only; gameplay and exit simulation are unchanged.

**PROJECT TRANSLATION — ACCEPTED PIVOT RULE:** Closed tubes use the mapped
far-rim center. Open tubes calculate the common intersection of their mapped
near-to-far rails from the active tube geometry; the terminal-endpoint
midpoint of the omitted closing chord is not used. The existing logical-space
compensation remains
`latchedPivotAtExitStart - currentMappedPivot`. It is applied only during
ExitZoom, after the active presentation adapter and accepted per-level
placement and before the shared portrait host camera. The shared translation
keeps the tube, Blaster, Spikes, and tube-space presentation objects together.
It is absent from ordinary Playing and Approach.

The open-rail intersection is calculated by a double-precision least-squares
fit over non-degenerate mapped rails and checked against the maximum
perpendicular residual. Its numerical tolerance is
`max(1e-5, coordinateScale * 32 * float epsilon)`, where `coordinateScale`
is the largest absolute mapped coordinate. No per-level focal constants are
used. These focal rules and the compensation architecture are project
translations; the ROM does not designate either pivot or this C# architecture.

**HISTORICAL SCOPE AND PRESERVATION (2026-11-18):** At this focal-point
milestone, Level 10 was diagnostic-only and not required for this manual
acceptance. Level 7 was outside this focal-point
milestone. Its later reconstruction acceptance covers compatibility with
shared ExitZoom and Approach presentation, not a Level-7-specific focal rule.
Accepted ordinary Playing placement, including Level 8 `+212.28139`, Level 9
`+180.96825`, and diagnostic Level 10 `+50`, remains unchanged. The separately
accepted Blaster Exit/Approach scale correction remains unchanged.

## Shared ExitZoom perspective progression — manually accepted (2026-12-26)

**ROM-BACKED — SHARED EXIT DEPTH:** Atari's exit updater advances the
Blaster's along coordinate and global projection depth with the same
accelerating `zoomspd` value. The shared value establishes coordinated
movement; it does not require reproducing the 6502 storage, timing, or
projection implementation.

**PROJECT TRANSLATION — ACCEPTED PRESENTATION:** C# now derives rendered
Blaster depth and ExitZoom camera K/ZOffset progression from one normalized,
accelerating presentation value sampled from unchanged gameplay
`Player.Depth`. The mapping is a host-coordinate project translation, not an
exact ROM timing or projection reproduction. Gameplay movement, collision
depth, exit duration, completion, scoring, firing, and the LevelApproach
handoff remain unchanged. Ordinary Playing presentation and established tube
geometry, calibration, focal compensation, scale, open/closed handling, and
portrait presentation remain intact. No per-level correction, viewport
clamping, or screen-space Blaster pinning is used.

**MANUAL ACCEPTANCE — PASS (2026-12-26):** Neal observed no visible
improvement and no visible regression. Level 12 was the principal concern and
its existing exit remains acceptable; the other observed exits also appeared
acceptable. The accepted benefit is shared handling and maintainability rather
than a demonstrated MAME visual correction. This is not a claim that the
projection is visually identical to MAME or that Level 12 was visibly
corrected. No further ExitZoom perspective investigation, tuning, or
refinement is requested.

## Level 7 Atari presentation reconstruction — manually accepted (2026-11-18)

**NEAL MANUAL ACCEPTANCE — PASS:** The severe Level 7 Atari-presentation
depth-motion bug is resolved and Level 7 now plays as expected. Enemy
movement from deep to near, player-shot movement from near to deep, and rim
movement appear normal. Tube and gameplay entities remain registered; the
reconstructed tube structure is acceptable; Level 7 geometry needs no
further correction; and no further Level-7-specific presentation work is
wanted for this milestone. Neal also compared C# and MAME/arcade-reference
captures side by side.

**REFERENCE-DERIVED PRODUCTION AUTHORITY:** `LevelConfiguration.Level7Production`
uses `LevelLoader.LoadLevel7Clover()` as the one authoritative production
geometry, with its unchanged 16 ordered points and closed 16-lane topology.
Tube and gameplay entities share that geometry and the
`AtariPresentationAdapter` route. The adapter Jacobian remains the local-scale
authority, the final translation is consistent, and the common portrait
camera is applied once. No active ordinary Level 7 path uses record-06
endpoint interpolation or the failed two-geometry architecture. This accepted
production clover is not claimed to be a literal conversion of Atari record
06.

**PROJECT TRANSLATION — ACCEPTED PLACEMENT:** The accepted final logical
vertical placement is `Level7VerticalPlacement = 228.99702f`; horizontal
correction is zero. This placement preserves the shared gameplay geometry and
does not alter gameplay. Normal Flipper presentation continues to use the
gameplay-selected `DirectedLaneTransition`, production geometry, normal
`CalculateFlipperPivotEndpoints` path, and shared adapter projection for
ordinary and cargo Flippers.

**ROM/ATARI EVIDENCE PRESERVED:** The raw record-06 bytes, metadata, ordering,
closed topology, `AtariTubeRecordCatalog.Level7Record06`, Level 7
`RomPresentationMetadataCatalog` entry, and raw-data/provenance tests remain
preserved. Record 06 remains ROM/Atari-backed evidence but does not drive the
ordinary visible Level 7 tube.

**PRESERVED SYSTEMS:** The reconstruction changes presentation only.
Gameplay geometry and rules, entity movement and timing, RNG, deterministic
recording/playback, and rendering's read-only relationship to gameplay state
remain unchanged. Shared Blaster presentation, ExitZoom focal compensation,
Approach and transitions, accepted Levels 1-6, Level 8 `+212.28139`, Level 9
`+180.96825`, and diagnostic Level 10 `+50` remain frozen. Option-off/legacy
behavior is unchanged.

**SEPARATE DEFERRED WHOLE-GAME VIEWPORT/SCREENSHOT-PROPORTION MILESTONE:**
At the time of this Level 7 closeout, Neal's comparison indicated that the
reconstructed C# tube and reference tube had the same recognizable structure,
with no accepted evidence of incorrect point order, connectivity, lane
structure, or rail attachment. The C# capture appeared horizontally broader
relative to its height. This was not a Level 7 tube-geometry defect and was
not to be compensated by changing Level 7 geometry or placement. The later
physical window/viewport enlargement is recorded in the accepted section
below; it does not resolve screenshot-proportion matching. The remaining
separate investigation may compare C# and arcade/MAME screenshot proportions
and gameplay-area proportions. It does not authorize silently changing
accepted geometry or viewport dimensions. This acceptance does not claim
pixel-identical captures.

**RETIRED DEVELOPMENT DIAGNOSTICS:** The Level 7 visible-runtime and
framebuffer diagnostics were dedicated to investigating this now-resolved
presentation architecture and had no continuing general purpose. Their CLI
options, parser/help support, Program wiring, renderer hooks, source, and
tests are removed. Generic playback, screenshot capture, pause, stepping,
and normal shared diagnostic infrastructure are preserved.

## Whole-game host-window and portrait viewport enlargement — manually accepted (2026-11-18)

**NEAL MANUAL ACCEPTANCE — PASS:** The larger application window and portrait
viewport meet the requested physical enlargement. The viewport is centered
with equal side margins, fills the window height, and presents the accepted
tubes and HUD uniformly larger without reshaping their composition. Entity
registration, gameplay, clipping, viewport border, ExitZoom, and Approach
remain acceptable for this sizing milestone.

**PROJECT DECISION — ACCEPTED WINDOW AND VIEWPORT:** The normal windowed
client area is `1600 x 1280`. The portrait viewport is `960 x 1280`, origin
`(320,0)`, exact `3:4`, with `320` pixels on each side and no top/bottom
margins. The viewport border remains one host pixel. Full-window screenshot
capture continues to use the whole host back buffer; no viewport-only capture
mode was added.

**PROJECT TRANSLATION — UNIFORM HOST ENLARGEMENT:** The accepted portrait
viewport enlarged from `720 x 960` by exactly `4/3` on both axes. The portrait
HUD output scale is `1.6`; the shared playfield zoom is `1.68`, retaining the
existing `1.05` playfield factor. Logical coordinates, projection `K`,
`ZOffset`, perspective, logical camera target, geometry, shared placement,
and per-level adapter inputs are unchanged. The accepted Level 7, Level 8,
Level 9, and diagnostic Level 10 logical vertical placements remain
`+228.99702`, `+212.28139`, `+180.96825`, and `+50`, respectively.

**OPTION AND LEGACY BOUNDARIES:** `--atari-presentation` remains an adapter
opt-in and does not control host or viewport sizing. Without it, normal
rendering still uses the portrait viewport. The separate
`--legacy-presentation` option preserves the `800 x 600` logical canvas and
uniformly maps it at `2x` to `1600 x 1200`, centered vertically in the
`1600 x 1280` host. Gameplay state, input cadence, recording/playback schema
and determinism, timing, level progression, and transitions are unchanged.

**SCOPE AND FIDELITY BOUNDARY:** This is an accepted physical-size and
viewport-layout decision, not evidence of Atari ROM behavior or arcade/MAME
proportion matching. The separate C# versus arcade/MAME screenshot-proportion
investigation remains deferred; it must not be conflated with or used to
silently retune this accepted uniform enlargement or individual level
geometry.

## Borderless fullscreen and mouse release — manually accepted (2026-12-27)

**NEAL MANUAL ACCEPTANCE — PASS:** F3 produces an excellent proportional
borderless fullscreen presentation with normal gameplay, and a second F3 press
restores the original windowed presentation. F4 makes the cursor visible and
usable outside Tempest; returning focus restores hidden, confined mouse
capture, and normal Blaster movement resumes without an unintended transition
delta.

**PROJECT DECISION — F3 DISPLAY BEHAVIOR:** F3 uses borderless windowed mode,
not exclusive fullscreen. The active host uniformly fits the complete 3:4
portrait presentation and centers any letterbox/pillarbox margins, preserving
tube/HUD geometry and aspect ratio. The original window size and position are
saved and restored.

**PROJECT DECISION — F4 INPUT BEHAVIOR:** F4 explicitly releases mouse capture
while focused. Repeated F4 presses are inert while released. The first
focus-return transition recaptures the mouse; an in-window left click can also
recapture deliberately. Recapture consumes stale mouse movement and suppresses
the first delta and held-input effects so no unintended Blaster movement,
shot, or menu selection occurs.

**PROJECT TRANSLATION / IMPLEMENTATION:** `VisibleHostLayout` derives all
visible cameras and portrait scissors from one aspect-preserving fit.
`VisibleWindowController` owns F3 restoration. `MouseCaptureController`
recaptures through Raylib `DisableCursor()` alone because that selects the
hidden and confined native cursor mode; `HideCursor()` is deliberately not
called after it.

**AUTOMATED EVIDENCE:** Focused regression tests protect accepted-layout
equivalence, responsive geometry, bounded restoration, F4 visibility and
idempotence, focus-based capture, click recapture, and transition delta/control
suppression. These are mechanical contracts; Neal's 2026-12-27 gameplay
acceptance establishes usability and presentation acceptance.

This window/input behavior is a modern project decision and implementation
translation, not Atari arcade-verified behavior. It does not alter gameplay
simulation, deterministic recording/playback, level behavior, or accepted
windowed geometry.

## Keyboard remapping and title-first startup — manually accepted (2026-12-27)

**NEAL MANUAL ACCEPTANCE — PASS:** Neal accepted `1` for the existing game-start
and starting-level-selection path; F3 for borderless fullscreen; F4 for mouse
release; F5 for pause/resume; and F6 for screenshots. F9 and F10 no longer
perform pause or live screenshot capture. Main Enter/Return and keypad Enter no
longer request application exit. Enter remains the accepted confirmation input
during leaderboard initials entry, and normal Escape/Raylib window-close
behavior is preserved.

**PROJECT DECISION / ACCEPTED STARTUP:** Normal interactive launches begin with
the existing Tempest title animation, retain its completed-frame hold, and
then use the existing transition into ordinary attract-mode gameplay. `1`
during the title uses the existing start path. Explicit direct-level, playback,
headless, diagnostic, and offline MP4 launch behavior is unchanged.

These are project-selected controls and presentation behavior, not Atari
arcade-verified behavior. They do not alter gameplay simulation, RNG,
deterministic recording/playback, the adaptive Test Player, or the existing
attract coordinator and title renderer.

## Atari vector gameplay HUD — manually accepted (2026-11-20)

**NEAL MANUAL ACCEPTANCE — PASS:** Neal manually accepted the Atari-presentation
vector gameplay HUD across all currently implemented and tested levels. The
result is assessed as extremely close to the Atari arcade presentation; the
remaining small visual differences are not worth further tuning for this
milestone and must not be reopened.

**ROM/DISASSEMBLY BACKED GLYPHS:** The displayed digits 0-9 and uppercase A
use coordinates documented by the local Atari ROM/disassembly reference.
The reserve-life Blaster geometry uses the documented Atari/disassembly
reserve-life evidence where applicable. Digit 1 is a one-stroke vertical
segment: it has no top stroke or backward-7 stroke.

**PROJECT TRANSLATION — HUD LAYOUT AND PALETTE:** The portrait HUD placement,
scale, spacing, stable field edges, and Raylib RGB choices are project
translations for modern C# rendering. The accepted current-score right edge is
`192.5`, score baseline `75`, and score scale `1.50`; level baseline is `75`,
and reserve-life baseline is `100`. Score and high score/initials are green,
the level is blue, and reserve-life Blasters are yellow.

**DYNAMIC HUD STATE:** Current score and displayed level are live from game
state. Score is fixed at six right-justified positions and grows leftward;
positive values have blank leading positions, while a zero score visibly
renders one rightmost `0`. High score and initials come from the active
leaderboard's first entry. The rightmost visible high-score digit aligns with
the current level number's rightmost digit, and a 10-logical-unit layout gap
separates high score from initials. Single-digit Levels 1-9 render without a
leading zero; Levels 10-99 retain both positions.

**MANUAL ACCEPTANCE — PASS (2026-12-18):** Neal confirmed the corrected dynamic
HUD as perfect: current-score placement, high-score/level alignment, initials
spacing, single-digit-level formatting, and existing HUD functionality are
accepted with no further HUD changes requested.

**PROJECT DECISION — RESERVE-LIFE PRESENTATION:** Reserve-life symbols are
`max(totalLives - 1, 0)`, so the active Blaster is excluded. HUD rendering
caps the number of reserve-life symbols at 25; it never clamps or mutates
`Player.Lives`. Development-only `--hud-*` absolute calibration overrides
remain available outside the portrait viewport and must not alter game state
or narrowing of accepted diagnostic ranges.

**FROZEN BOUNDARY:** No junction-brightness artifact, further visual tuning,
presentation retuning, scoring/lives/gameplay changes, or ROM-backed
promotion of layout and palette choices is authorized by this acceptance.

## Accepted Level 12 closeout - 2026-11-23

**ARCADE VERIFIED — FINAL MANUAL ACCEPTANCE:** Level 12 is closed. No further
issues remain that block its acceptance. Neal accepted genuine Level 12 tube
identity and geometry, corrected enclosed/closed topology, normal gameplay,
spinner behavior, enemy behavior observed in normal play, Flippers, Tankers
and cargo, Spikers, Fuseballs, starting Spikes, firing, Super Zapper,
death/re-entry, wave completion, HUD level 12, Atari presentation, the
accepted Atari-style vector-digit Fuseball bonus popup, and closed-rim Flipper
behavior. Pulsars are not part of Level 12 acceptance.

**ROM/DISASSEMBLY BACKED — LEVEL 12 GEOMETRY:** Displayed Level 12 maps to
shape row 12 and uses the recovered ordered geometry, angle data, closed
topology, and presentation metadata. C# `Continuous = true` yields 16
playable lanes and correct final-to-first wraparound. The bounded topology
validator remains fail-closed.

**PROJECT TRANSLATION — MODEL FRAME:** Atari presentation reuses the
established open-tube model-frame normalization. This is not ROM-backed and
does not claim a Level-12-specific arcade camera.

**PROJECT DECISION — PRESENTATION CALIBRATION:** Level 12's accepted first-pass
default is Y gain `1.3`, tube scale `0.8`, and vertical offset `0`. The
diagnostic tube calibration values remain absolute overrides; accepted
Levels 1-11 and direct Level 15 are unchanged.

**ROM/DISASSEMBLY BACKED + PROJECT TRANSLATION — ENEMY ELIGIBILITY:** Raw
enemy parameter-table values do not automatically establish production
species eligibility or reachability. Although the Level 12 raw table contains
Pulsar parameter values, the production selector does not select Pulsars.
Neal established that Pulsars do not appear before Level 17; Level 12 does not
introduce them. Level 12 was terminal production at that checkpoint until
Level 13 was implemented.

**DEVELOPMENT ONLY — HEADLESS PRODUCTION SOAK:** A seeded Level 12 production
simulation soak bounded to 1,200 ticks checks production admission, enemy
lifecycle, playable lanes, and ledger identity conservation. It supplements,
but does not replace, Neal's manual gameplay acceptance.

**PROJECT TRANSLATION — GLOBAL FUSEBALL BONUS DIGITS:** Atari presentation
renders Fuseball bonus values with the accepted Atari HUD vector-digit
geometry, including the accepted digit `1`. The existing score amount, popup
lifetime and gameplay/tube position are preserved; legacy text rendering
remains unchanged. Scoring semantics, Fuseball animation, and gameplay are
unchanged. This correction applies globally to future levels containing
Fuseballs.

**PROJECT TRANSLATION — OPEN-RIM PURSUIT LATCH:** A forced reversal caused by
missing adjacency at an open endpoint synchronizes live direction with the
rim-pursuit latch, allowing continued travel away from either endpoint.
Below-rim programmed routes and closed-tube behavior remain unchanged. The
latch was introduced earlier; the exact stale-latch oscillation became
possible when open-end fallback was later added without latch synchronization.
It predates current Level 12 work and was only discovered during its testing.

**DEVELOPMENT ONLY — LEVEL 11 TEST CORRECTION:** The terminal-Spiker regression
now tracks the converting original identity and its cargo instead of asserting
that all other legitimate Spikers disappear. This is a test-only correction;
Level 11 production behavior is unchanged.

**PROJECT DECISION — DEFERRED EXITZOOM:** The generic Level 12 ExitZoom is
visually imperfect. A geometry-derived Level-12-specific correction was
implemented and manually judged worse; it was rejected and removed, restoring
the pre-candidate generic path. The presentation-only discrepancy does not
block Level 12 gameplay acceptance. No arcade match is claimed, and no further
ExitZoom correction is part of this closeout.

**PROJECT DECISION — BLASTER-DEATH:** Fidelity experiments were rejected and
the accepted pre-refinement Blaster-death presentation was restored. Preserve
the historical AI-Logs investigation and rejection reports; no experimental
production or test code is included in this closeout.

## Accepted Level 13 production integration - 2026-11-23

**NEAL MANUAL ACCEPTANCE — PASS:** Displayed Level 13 is accepted as a
production level using shape row 14. It follows Level 12 and is available
through both `--level 13` and the production-campaign `--start-level 13`.
Later work extended the chain through Level 15. Manual acceptance covers the gameplay and presentation
items listed in the progression section above; it does not claim broader
arcade fidelity beyond those accepted behaviors.

**ROM-BACKED — GEOMETRY AND PRESENTATION INPUT:** The bounded Rev. 2 K1
extraction anchored the image to the local disassembly and recovered shape-row
14's ordered X bytes
`B0 80 50 47 18 30 18 47 50 80 B0 B9 E8 D4 E8 B9`, ordered Y bytes
`E6 D0 E6 B9 AE 80 52 47 14 30 14 47 52 80 AE B9`, and angles
`0A 06 0C 08 0E 0A 00 0C 02 0E 04 00 06 02 08 04`. Displayed Level 13's
remap is `0E`; its raw presentation metadata is scale `18`, camera height
`20`, signed Y placement `-352`, closed topology, and Flipper scale `0400`.
The C# definition preserves point order. Centering, `25/14` scaling and Y
reflection are PROJECT TRANSLATIONS, not raw arcade geometry.

**ROM/DISASSEMBLY-BACKED — GAMEPLAY PARAMETERS AND REACHABILITY:** The Level 13
table provides ordinary supply `1A` (26), hard supply `1D` (29), six active
enemies/seven physical slots, Flipper min/max `0/5`, Tanker `1/2`, Spiker
`2/3`, Fuseball `1/1`, and Pulsar `0/0`; the Pulsar fire-enable parameter is
also zero. The source picker only tries types whose minimum is nonzero
(`$9A10-$9A1F`, `$9A26-$9A3C`, `$9A61-$9A79`), so the production-reachable
species are Tankers, Spikers and Fuseballs. A Flipper maximum of five does not
make ordinary Flippers eligible when their minimum is zero; Tanker cargo
remains separate. Raw table values do not override the accepted no-Pulsars-
before-Level-17 boundary.

The source-backed Spike parameter is `A0` in the ROM along-coordinate domain.
The project translates it through the established `(F0 - raw) * Depth / 224`
rule to a C# starting height of `400 * 80 / 224` (about `142.857`). Flipper
movement program `$53` matches the existing spike-sensitive implementation
and is reused; Tanker cargo types are `01/01`, with existing `$53` deep
shot-release and `$07` straight-cargo paths selected through the established
`$20` along threshold. The raw shot holdoff is 44 (used as the existing
simulation-tick approximation), and the enemy-shot capacity is two. These
translations do not assert independently observed Level 13 timing or handling.

**PROJECT TRANSLATION — PRESENTATION AND INPUT:** The production definition
uses the ROM-backed closed flag, 16 playable lanes, and final-to-first
wraparound. It reuses the established `25/14` Atari model frame with Y
orientation `-1`, and the transformed polygon determines spinner orientation
under the established clockwise-left physical convention. Level 13's
manually accepted defaults are tube Y gain `1.2`, scale `1.0`, vertical offset
`0`, and depth-Y gain `0.3`. The non-neutral depth-Y value is a manually
accepted PROJECT TRANSLATION, not ROM-backed; raw camera-height metadata and
shape geometry are unchanged.

The presentation comparison did not show the genuine row-14 geometry to be
wrong; the near-rim affine silhouette is structurally preserved. The shared
Atari reciprocal-depth camera-origin term creates the large depth-dependent
vertical drift, a degree of freedom the existing Y-gain, scale, and
vertical-offset controls cannot independently change. The general
development-only depth-Y diagnostic exposes that degree of freedom and Neal
manually calibrated it against MAME. This is a presentation calibration, not
a rewrite of ROM data or a claim that `0.3` is an Atari constant.

**DEFERRED — NON-BLOCKING PRESENTATION DISCREPANCY:** Level 13 ExitZoom is not
arcade-perfect. Neal reports the perspective leaving the tube is not fully
correct, similar in character to the separately deferred Level 12 exit
issue, but not distracting enough to block acceptance. The Blaster should
ideally remain visible throughout the exit. The impression that the camera
moves down the tube faster than the Blaster is an observation/hypothesis, not
a proven simulation defect. Global accepted ExitZoom behavior is preserved;
no Level-13-specific correction was made. A separate future diagnostic may
compare deterministic recorded state with projected motion to distinguish
simulation-state divergence from projection-created apparent motion. This is
not classified as unresolved gameplay.

**DEVELOPMENT ONLY — AUTOMATED VALIDATION:** Geometry, ordered data,
topology, production configuration and picker reachability, cargo programs,
startup/progression, and renderer/HUD behavior are covered by tests. The
deterministic 1,200-tick headless Level 13 production soak **PASSED**. Fresh
closeout validation and full-suite results are recorded in the paired report.
No interactive game was launched for validation.

## Level 14 production - 2026-11-24

**PROJECT DECISION — ACCEPTED PRODUCTION:** Neal accepted Level 14's gameplay
and calibrated presentation after a good first manual pass with minor
presentation adjustments. The accepted scope includes its tube/topology,
spinner, production enemies and cargo, absent Pulsars, starting Spikes, firing,
Super Zapper, death/re-entry, completion and HUD. No new gameplay bugs or
regressions were observed. Level 14 extends the campaign after Level 13 and
now progresses into Level 15.

**ROM/DISASSEMBLY-BACKED — SHAPE AND PRESENTATION INPUT:** The established
displayed-Level-14 mapping selects shape row 15. The bounded read of the
authorized Rev. 2 K1 image, using the table layout in
`Reference/arcade/Tempest Rom Source code.md`, recovered ordered X
`10 1E 21 28 3C 55 66 73 8D 9A AB C4 D8 DF E2 F0`, ordered Y
`7E 6A 51 3A 2C 2C 38 4E 4E 38 2C 2C 3A 51 6A 7E`, and angles
`0E 0C 0D 0E 00 02 02 00 0E 0E 00 02 03 04 02 00`, in source point order.
The remap byte is `0F`. Raw metadata is scale `0C`, camera height `B0`, signed
Y placement `+320` (`40/01`), open flag `FF`, and Flipper scale bytes `50/04`
(the established Flipper-scale translation is `0250`).

**ROM/DISASSEMBLY-BACKED — GAMEPLAY PARAMETERS AND REACHABILITY:** Ordinary
supply is `1C` (28); hard-mode supply is `20` (32) after the ROM's existing
difficulty adjustment. The active limit is 6 with 7 physical slots. Raw
species min/max values are Flippers `0/5`, Tankers `1/2`, Spikers `2/3`,
Fuseballs `1/1`, and Pulsars `0/0`; Pulsar fire-enable is `00`. The picker
requires a nonzero minimum, so normal Level 14 production reaches Tankers,
Spikers, and Fuseballs, not ordinary Flippers or Pulsars. Tanker cargo is a
separate pair of Flippers with raw cargo values `01/01`.

The ordinary Flipper movement-program byte is `$07`, Flipper/Tanker speed is
`A4`, and Spiker speed is `00`. Fuseball movement probability is `DC`; its
speed is derived from the selected Flipper speed by the ROM startup routine,
not a separate per-level speed table. Shared enemy-shot speed is `C0`. Pulsar
speed is initialized globally as `FE:A0`, but its Level 14 minima, maxima and
fire-enable are zero and it is not production-reachable. Spike start is raw
`A0` in the Atari along-coordinate domain. The raw shot holdoff is `29` (41);
the existing C# simulation uses 41 ticks as a PROJECT APPROXIMATION.
Enemy-shot capacity is 2, including Tanker bullets. Level 14 does not
override the accepted no-Pulsars-before-Level-17 rule.

**PROJECT TRANSLATION — GAMEPLAY AND INPUT:** The raw Spike tip is translated
through `(F0 - A0) * Level.Depth / 224` to `400 * 80 / 224`, approximately
`142.857` C# world-height units; the raw byte is not used as a C# length.
Production uses the existing identity ledger, six/seven occupancy limits,
dynamic admission, generic reconstruction, shared Spiker/Fuseball behavior,
and Tanker lifecycle. Level 14's `$07` cargo uses the existing straight route
for release and reconstruction; Level 13's `$53` spike-sensitive route is not
copied. Raw movement and speed values are evidence, not independent timing or
handling acceptance.

**PROJECT TRANSLATION — TUBE, PRESENTATION, AND PROGRESSION:** The open ROM
topology yields 15 playable lanes, no final-to-first wrap, and accepted open
endpoint reversal/pursuit handling. Model-frame centering, `25/14` scaling,
and Y reflection are translations; the established frame mapping is
`(25/14, -1)`, and spinner sign is derived from the translated geometry.
Level 14 uses accepted Atari presentation `(Y gain 1, scale 1.1, vertical
offset 200, depth-Y gain 1)`. It uses the generic Approach, ExitZoom, vector HUD,
calibration guides, and general `--tube-depth-y-gain`; diagnostic CLI values
remain absolute overrides. Production progression
continues `9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15`, with Level 15 terminal
until Level 16 is implemented. `--start-level 14`
is a genuine campaign start, and earlier production starts can reach it.

**PROJECT DECISION — DEFERRED EXITZOOM:** Level 14's exit has a known
non-blocking presentation imperfection similar to the separately deferred
Levels 12 and 13 issues. Neal reports no associated new gameplay problem.
The generic accepted ExitZoom path is retained; this is not a claim of
arcade-perfect exit presentation.

**DEVELOPMENT ONLY — AUTOMATED VALIDATION:** The deterministic 1,200-tick
Level 14 production soak passed. Automated validation supplements Neal's
manual acceptance rather than establishing arcade fidelity.

## Accepted Level 15 campaign promotion - 2026-11-24

**PROJECT DECISION — CAMPAIGN INTEGRATION:** Neal manually accepted the
promotion: Level 14 completes naturally into Level 15, its previously accepted
presentation and configuration activate correctly, and Level 15 otherwise
behaves like the accepted direct-start version. This is campaign-integration
acceptance, not new gameplay-fidelity evidence. No further promotion work is
required.

At this accepted-promotion checkpoint, production progression was
`9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15`. Level 15 was terminal while Level 16
remained unimplemented. Both `--level 15` and
`--start-level 15` use the accepted production configuration. Score and lives
carry, between-level Super Zapper behavior, Approach, the active HUD transition,
and active Level 15 calibration are preserved. The accepted calibration remains
Y gain `1.15`, scale `1.0`, vertical offset `75`, and depth-Y gain `1.0`;
diagnostic overrides remain available.

The ROM-backed raw starting Spike `$A0` and its approximately `142.857` C#
height **PROJECT TRANSLATION**, as well as the accepted terminal-Spiker
conversion **PROJECT TRANSLATION**, remain unchanged. Recording/playback
identity and generic ExitZoom are preserved; the known ExitZoom presentation
imperfection remains non-blocking.

## Level 16 bounded production implementation — 2026-11-24

**IMPLEMENTED; MANUAL GAMEPLAY/PRESENTATION ACCEPTANCE PENDING.** This section
records implementation facts and translations only. Automated validation does
not establish arcade-fidelity acceptance.

- **ROM-BACKED — TUBE:** displayed Level 16 maps to shape row 11, a closed
  16-lane tube. Preserve the ordered ROM X/Y/angle entries, including the
  repeated central coordinate at points 0 and 8. The two ordered lobes meet at
  that point and contribute opposite signed areas, giving zero total polygon
  area.
- **PROJECT TRANSLATION — WINDING:** a single global shoelace sign cannot
  classify this self-touching outline. For winding-dependent endpoint pivots,
  the implementation uses the signed area of the closed lobe containing the
  source lane. The ROM's repeated point divides the ordered cyclic walk into
  those two loops; lane order and final-to-first adjacency remain unchanged.
  Simple nonzero-area outlines retain their global shoelace winding rule.
  Level 16 scalar spinner direction uses lane 0's lobe as its sign; Neal's
  gameplay comparison of spinner handedness remains pending.
- **ROM-BACKED — POLICY:** ordinary original supply is 27 at default/easy and
  30 at hard. Flipper minimum/maximum is 0/5; Pulsar 0/0; Tanker 1/2; Spiker
  2/3; Fuseball 1/1. Zero Flipper minimum excludes ordinary Flipper selection,
  not Tanker cargo. Each Level 16 Tanker load choice is `$01`, a pair of
  Flippers. ROM `max_enm=$06` is an indexed physical-record parameter, not a
  literal six-actor C# cap. The seven-slot active/cargo admission envelope is
  a **PROJECT TRANSLATION**, not an assertion of ROM actor concurrency.
- **ROM-BACKED — MOVEMENT/CARGO:** Level 16 Flipper movement program `$24`
  repeats two lane flips in one direction, reverses, then three in the other
  direction and reverses again. It is wired to the shared repeating-`$24`
  translation for ordinary and Tanker cargo Flippers. The initial direction
  remains a project default, not an established ROM handedness. Tanker cargo
  owns two distinct ledger identities and releases on adjacent sides with
  opposite direction bits.
- **ROM-BACKED — SPIKES:** all 16 playable lanes initialize from raw
  `wave_spikeht=$A0`. **PROJECT TRANSLATION:** map the raw along coordinate to
  C# height with `(0xF0 - raw) * Level.Depth / 224`; at depth 400 this is
  approximately 142.857, not a literal C# height encoded by the ROM.
- **ROM-BACKED / PROJECT TRANSLATION — LIFECYCLE:** Level 16 wires its Spiker
  policy to the shared original-identity-to-Tanker conversion and two-child
  cargo ledger. The existing accepted C# Spiker translation does not add the
  ROM lane hop. The conversion retains the original identity; unresolved
  Tanker/cargo and reconstructed identities remain wave obligations.
- **ROM-BACKED — FIRING:** raw holdoff is `$23`, shot-speed low byte `$C0`,
  and default `enm_shotmax=$02` is the final slot index, scanning 0–2 (three
  C# project slots). Easy uses final index 1 (two slots); hard uses index 3
  (four slots). Level 14 retains its existing separate capacity translation.
  The shared C# shot-speed and raw-holdoff-to-tick conversions are project
  translations, not literal ROM runtime measurements. Eligible Level 16
  species are Flippers, Tankers, and Spikers; no finite Level 16 Tanker
  ammunition parameter was identified.
- **ROM-BACKED — FUSEBALL/PULSAR:** Level 16 raw Fuseball values are
  `fuzz_move_prb=$C0` and `fuzz_move_flg=$00`; Pulsars remain excluded. Existing
  shared C# Fuseball mechanics are reused; this does not assert direct
  equivalence to the ROM routine.
- **ROM-BACKED — PRESENTATION METADATA:** raw Level 16 metadata is shape row 11,
  scale `$0F`, camera height `$80`, signed Y2D `$0000`, closed `$00`, and
  Flipper-scale bytes `$00/$04`. These are ROM metadata, not host-space
  calibration. The Atari-presentation candidate is enabled for manual
  calibration. Its initial `--tube-y-gain`, `--tube-scale`,
  `--tube-vertical-offset`, and `--tube-depth-y-gain` values are the neutral
  `(1, 1, 0, 1)` **PROJECT TRANSLATION**, not Neal's accepted settings. Since
  the ROM camera height `$80` equals the model-frame center, the camera-origin
  drift used by Levels 7–15 is zero; Level 16's depth-Y control instead scales
  projected model-Y displacement relative to the near rim. Manual calibration
  and presentation acceptance remain pending.
- **PROJECT TRANSLATION — BLASTER ORIENTATION:** ordinary simple and open
  tubes retain the accepted projected-rail side rule. For a closed ordered
  walk with exactly one nonadjacent repeated vertex pair and a nondegenerate
  source-lane lobe, the Atari renderer uses that lobe's projected near-rim
  winding to select the outward Blaster normal. This avoids a global
  interior-side assumption at Level 16's two shared-center junctions without
  a level-number branch; if neither the local loop nor projected rails
  determine a side, rendering remains fail-fast. This render-only rule does
  not establish visual acceptance or change geometry, gameplay state, or
  calibration.
- **PROJECT DECISION — CAMPAIGN BOUNDARY:** production progression now ends at
  accepted Level 18. Level 19+ remain unimplemented.
- **MANUAL ACCEPTANCE — LEVEL 17:** Neal reports passing gameplay with no
  defects or noticeable differences from the arcade version. Flipper climb and
  rim pursuit, Tanker and Egg behavior, Pulsars, absent starting Spikes and
  Spikers, Shape 1 production projection, ordinary and transient rails, and
  cycle-1 colors are accepted. Levels 1-16 recorded playback remains accepted
  after the shared corrections.
- **ROM-BACKED / PROJECT TRANSLATION — LEVEL 17:** canonical shape row 0 and
  cycle palette 1 are reused independently. Shape 1 uses Y gain 1.4, tube scale
  0.8, vertical offset 35, and depth-Y gain 1. Medium supply is 20; Flippers
  are 0-3, Tankers 1-1, Spikers 0-0, Pulsars 2-5, and Fuseballs 0-0. Tanker
  cargo is exactly two Flippers; ordinary/cargo below-rim behavior uses ROM
  `$07`, then shared rim pursuit. Enemy-shot holdoff/capacity is 32/3.
- **ARCHITECTURAL REQUIREMENT:** feature eligibility is established before
  parameter application. Enemy core behavior remains shared. Below-rim Flipper
  programs terminate at rim arrival. Palette roles resolve through the active
  16-level cycle, independently of tube shape. Recycled 16-shape geometry
  reuses canonical definitions; gameplay and color remain independently
  resolved.

## Level 16 shared-center Flipper transition translation — 2026-11-24

**IMPLEMENTED; MANUAL GAMEPLAY/PRESENTATION ACCEPTANCE PENDING.** This is a
bounded renderer translation, not a Level 16 gameplay or geometry change.

- **ROM-BACKED:** the generic Atari Flipper transition uses the current lane,
  direction bit, between-segments state, 4-bit angle phase, `tube_angle[]`,
  and a fixed directional-vector lookup. It does not intersect intermediate
  endpoint rays with the tube polygon. For lane 0 -> 15 the ROM moves from
  phase `$0B` to `$03` in increasing modulo-16 order; the opposite transition
  follows the reverse phase direction. At the point-8 junction, lanes 7 -> 8
  use `$05` -> `$0D` in decreasing order, with 8 -> 7 reversing that path.
- **PROJECT TRANSLATION:** C# opts into the phase/vector path only when the
  pivot is a repeated tube vertex, both adjacent lane edges meet there, and
  matching ROM lane-angle metadata is available. The metadata is supplied by
  Level 16's ROM angle row; other transitions continue using the existing
  endpoint-hinge and polygon-boundary behavior. This topology-and-metadata
  rule does not branch on displayed level and does not change accepted
  Levels 1-15.
- **PROJECT TRANSLATION:** continuous C# transition progress maps linearly
  onto the directed ROM phase span. Y-axis conversion reverses angular sign
  in host coordinates; lane 0 -> 15 therefore uses a -180-degree host sweep,
  opposite the former C# half-turn. The existing C# Flipper endpoint radius
  is retained without intermediate polygon-boundary clamping. This preserves
  a nonzero, finite C# glyph but is not a claim that Atari renders eight
  visible frames or that the glyph/handoff visually matches the arcade.
- **ACCEPTANCE STATUS:** deterministic headless production projection tests
  cover the Tanker-cargo `$24` crash path, both directions at both shared
  vertices, and all directed Level 16 lane transitions. Neal's manual review
  of path, handedness, perceived timing and destination handoff remains
  required; no visual acceptance is claimed.

## Level 16 final manual acceptance and closeout — 2026-11-24

**MANUAL ACCEPTANCE — GAMEPLAY AND ATARI PRESENTATION:** This final closeout
supersedes the pending-acceptance status in the implementation-phase entries
above. Neal reports that Level 16 gameplay passes manual testing, the runtime
shared-center Flipper crash is fixed, the Atari-presentation Blaster
interior-side crash is fixed, and final Level 16 play passes with no reported
Level 16 gameplay blocker. Neal has also manually accepted the Level 16 tube
presentation and its calibration.

- **ROM-BACKED — GEOMETRY AND CONFIGURATION:** retain the exact closed ROM
  row-11 geometry, 16-lane ordering, repeated center points 0 and 8, and
  two-lobed/self-touching topology. Preserve the implemented Level 16
  ROM-backed wave configuration and raw presentation metadata described
  above; the accepted presentation calibration is host-space tuning, not ROM
  metadata.
- **PROJECT TRANSLATIONS / DECISIONS:** the existing zero-total-area lobe
  winding handling, ROM-aligned shared-center Flipper path, `$24` 2/3 route,
  Tanker/cargo and identity lifecycle, Spiker terminal conversion, firing,
  and render-only Blaster local-lobe orientation remain as implemented.
  Presentation projection does not change gameplay/model state. No gameplay
  timing or Level 14 behavior is retuned.
- **MANUAL ACCEPTANCE — FLIPPERS AND BLASTER:** the corrected
  ROM-aligned shared-center Flipper transition passed Neal's manual Level 16
  play test. The Blaster interior-side correction passed Neal's final manual
  play test.
- **MANUAL ACCEPTANCE — PRESENTATION DEFAULTS:** Level 16 automatically uses
  Y gain `1.1`, scale `1`, vertical offset `100`, and depth-Y gain `1` when
  Atari presentation is enabled. These values remain individually
  overrideable through `--tube-y-gain`, `--tube-scale`,
  `--tube-vertical-offset`, and `--tube-depth-y-gain`.
- **DEVELOPMENT ONLY — BACKGROUND OPACITY:** `--background-opacity` remains a
  global diagnostic with default `1` (ordinary opaque black). It is not a
  Level-16-specific calibration and its semantics are unchanged.
- **PROJECT DECISION — CAMPAIGN BOUNDARY:** Level 16 is the current completed
  production campaign boundary. Direct `--start-level 16` and natural
  progression into Level 16 remain supported; Level 16 remains terminal.
  Level 17 and later development have not started.
- **DEFERRED WHOLE-GAME EVIDENCE:** the ROM completion byte `$0116` remains
  unexplained, and raw ROM timing/speed parameters do not by themselves prove
  the C# tick or projectile conversions. These evidence limits do not
  represent an unresolved Level 16 gameplay blocker or negate Neal's manual
  acceptance of the implemented production behavior.

## Production Atari-presentation default promotion — 2026-11-25

**PROJECT DECISION — MANUAL ACCEPTANCE:** The already accepted Atari
presentation is the default for ordinary interactive gameplay. Neal reports
that all requested default-promotion manual tests passed and manually played
the complete current production campaign, Levels 1–16, using the promoted
default; all 16 levels passed. The presentation-selection behavior passed
throughout that campaign. This accepts the selection/default promotion, not a
new calibration or visual retuning of any level.

**OPTION BOUNDARIES:** `--atari-presentation` remains a redundant valueless
compatibility alias and passed manual comparison with the default.
`--baseline-portrait-presentation` remains the explicit old-portrait A/B
diagnostic; `--portrait-perspective` remains gated to that mode.
`--legacy-presentation` retains its distinct 4:3 semantics. The requested
representative direct-start, diagnostic, compatibility, and playback paths
also passed manual testing.

**PRESENTATION AND SIMULATION BOUNDARY:** Existing per-level Atari
calibrations for Levels 1–16, geometry, gameplay, recording format, and
deterministic simulation identity are unchanged. Presentation selection
remains outside recording identity. Visible playback uses the production
default; headless playback and input diagnostics remain non-rendering.
`--background-opacity` remains a global development-only diagnostic with
default `1`.

## Level 15 shared Fuseball policy correction — 2026-11-25

**MANUAL ACCEPTANCE — LEVEL 15 SHARED FUSEBALL POLICY CORRECTION:** Neal
manually tested the corrected Level 15 behavior. After generic supply reached
zero, the remaining Fuseball entered the established terminal-rimward
behavior and eventually reached the rim. The previously concerning
indefinite ordinary cycling was not observed, and Level 15 otherwise played
acceptably for this correction milestone. This is acceptance of the project
translation, not independent ROM evidence or arcade timing comparison.

**PROJECT TRANSLATION — SEMANTIC POLICY:** Level 11 continues to use genuine
`UsesLevel11RomWavePolicy`. Level 15 continues to use
`UsesLevel11ParameterDevelopmentBaseline`; it is not relabeled as genuine
Level 11 ROM policy. Both use the derived
`UsesLevel11DerivedGenericPendingSupplyPolicy` for applicable shared Spiker
and Fuseball pending-supply lifecycle decisions. The same shared actors,
ledger, terminal state, reconstruction, collision, and completion behavior
remain in use. No Level-specific actor or lifecycle was added.

**PROJECT ARCHITECTURE — BOUNDED AUDIT:** The Levels 11/15/17 audit found no
separate target-level Flipper or Tanker actors, identity ledger,
death/reconstruction engine, completion system, collision engine, or active
rim-pursuit implementation. Below-rim strategies converge on the shared rim
lifecycle. One Level 15 Fuseball pending-supply policy wiring omission was
found and is corrected; the project does not have three separate
Level 11/15/17 actor engines.

**SEMANTIC LIFECYCLE POLICY REQUIREMENT:** Where configuration flags
represent a shared semantic lifecycle policy, applicable consumers should
use a common semantic predicate/helper rather than reconstruct equivalent
level/policy flag sets independently. Level 15's Spiker path already used
the Level-11-derived pending-supply policy, while its Fuseball path omitted
it. Both actors should ask the same semantic configuration question; the
shared predicate closes this specific synchronization gap.

**ROUTE-SEMANTICS CAUTION:** Movement-strategy identifiers describe their
actual behavior and initialization, not an assumption that a shared ROM byte
implies identical host lifecycle semantics. Distinct initialization may be
legitimate, but every below-rim strategy converges on the applicable shared
lifecycle unless authoritative ROM behavior establishes otherwise. Preserve
the existing `Straight07` / `Level17Straight07` distinction.

**FUTURE-LEVEL REQUIREMENT:** Establish eligibility before applying ROM
parameters; establish configuration; select an existing shared strategy
where behavior matches; add a reusable strategy only for genuinely distinct
behavior; connect it to the shared actor lifecycle; use semantic lifecycle
predicates; and add regressions protecting applicable earlier levels. This
is a development safeguard, not authorization to implement Level 18+.

**DEFERRED FIDELITY QUESTION — NOT A CURRENT DEFECT:** During testing, Neal
waited at least approximately 20 seconds for the terminal Fuseball to reach
the rim and did not observe an obvious hurry-up or acceleration mode. The
test did not establish absolute terminal-traversal timing against the arcade.
Do not infer that Atari necessarily has a hurry-up mode, that C# is wrong,
that traversal is too slow, or that shared terminal speed is incorrect.
Neal explicitly defers this question. Fuseball speed, timers, movement, and
terminal-state behavior remain unchanged.

**AUTOMATED VALIDATION — CLOSEOUT:** The focused Level 11–17 Fuseball
regression matrix passed 190 tests, including the Level 15 seed-1982 soak;
the complete VSTest suite passed 2,075 tests. The Levels 1–16 recording
completed all 35,350 frames and the Level 17 recording completed all 2,609
frames, ending at Level 17 Complete. The Release build completed with zero
warnings and zero errors. Detailed playback telemetry and commands are in the
paired 2026-11-25 final-closeout report.

## Level 18 final closeout - 2026-11-26

**MANUAL ACCEPTANCE - LEVEL 18:** Neal reports that medium/default Level 18
passes manual gameplay and presentation testing. No new problems or regressions
were observed. Acceptance covers canonical Shape 2 presentation, cycle-1
palette and HUD, ordinary and cargo Flippers, Tankers, Pulsars, enemy shooting
pressure, death/re-entry, natural Level 17 to 18 progression, direct startup,
and terminal behavior. Easy/hard variants were not manually accepted.

**ROM-BACKED / PROJECT TRANSLATION - MAPPING:** Level 18 has displayed
identity 18, progression index 17, ROM `curlevel=$11`, effective `lev=$12`,
zero-based remap index 1, ROM shape row 1, board index 1, and palette index
1. It reuses canonical closed 16-lane Level 2 Shape 2 geometry and the
accepted Shape 2 production projection/calibration.

**ROM-BACKED / PROJECT DECISION - WAVE:** medium supply is 21 originals.
The physical envelope is seven slots; initial active Eggs are 4. Eligibility
is Flippers 0-3, Tanker exactly 1, Pulsars 2-5, Spikers 0, and Fuseballs 0.
No starting or dynamic Spikes are eligible. Tankers carry exactly two distinct
Flipper cargo identities.

**PROJECT TRANSLATION - ROUTES AND FIRING:** ordinary and Tanker-cargo
Flippers use shared `EightAdvanceTurn` behavior: eight along/depth advances,
one held-depth lane turn, and repeat until shared rim handoff. Medium
Flipper/Tanker host climb speed is `2.625f`. Medium shot holdoff/capacity is
29/3; Flipper and Tanker firing use existing shared gates, while medium
Pulsar firing remains disabled.

**PROJECT TRANSLATION - PULSAR:** Level 17 preserves its accepted no-threshold,
fixed-1 compatibility. Level 18 supplies ROM-threshold `$14` mapped to
approximately `392.92035f`, fixed speed `1f`, and deep-side toward-rim speed
`21/11`. Away/deep movement is fixed 1 and threshold reversal/crossing follows
the pre-move/updated-height rules documented by the Pulsar authority. The
threshold's overlap with the existing near-rim collision region is an
implementation-boundary project translation, not an exact arcade-equivalence
claim.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** Level 17 to 18 is a
shared production transition through ExitZoom and Approach. Direct
`--level 18` and `--start-level 18` resolve to the same terminal
configuration. Level 19 remains unsupported.

## Level 19 final closeout - 2026-11-26

**MANUAL ACCEPTANCE - LEVEL 19:** Neal independently tested the final Level 19
candidate after the shared Shape 3 projection correction and reports that
Level 19 gameplay and corrected presentation pass. Medium/default acceptance
covers canonical Shape 3 placement, size/perspective, cycle-1 palette, HUD,
Flippers, Tankers, Tanker cargo, Pulsars, firing pressure, absence of
Spikers/Fuseballs/Spikes, death/re-entry, natural Level 18 to 19 progression,
direct startup, and terminal behavior. Easy/hard variants remain unimplemented
and unaccepted.

**MANUAL REGRESSION ACCEPTANCE - LEVEL 3:** after the shared Shape 3
projection-dispatch correction, Neal manually retested Level 3 and reports
that accepted Shape 3 presentation remains correct.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND WAVE:** Level 19 is
displayed identity 19, progression index 18, ROM `curlevel=$12`, effective
`lev=$13`, cycle 2, cycle-local position 3, zero-based remap 2, ROM shape row
2, board index 2, and palette index 1. Medium supply is 22 originals in a
seven-slot physical envelope with 4 initial active Eggs, 4 maximum active
Eggs, 2 maximum approaching Eggs, and a 50-tick hatch interval. Eligibility
is Flippers 0-3, Tanker exactly 1, Pulsars 2-3, Spikers 0, and Fuseballs 0.
No starting or dynamic Spikes are eligible.

**PROJECT TRANSLATION - SHARED ROUTES AND CARGO:** ordinary and Tanker-cargo
Flippers use shared `EightAdvanceTurn`: eight depth advances, one held-depth
lane turn, repeat, then shared rim pursuit. Exactly one Tanker carries two
distinct Flipper cargo identities outside original supply. Cargo release,
shot destruction, Super Zapper, reconstruction, and completion reuse shared
generic systems. Medium Flipper/Tanker host climb speed is `2.71875f`.

**PROJECT TRANSLATION - PULSAR AND FIRING:** Level 19 supplies ROM threshold
`$14`, mapped to approximately `392.92035f`, fixed 1 movement, deep-side
toward-rim `87/55`, pulse beat `$04`, and medium Pulsar firing disabled.
Flipper/Tanker medium firing uses holdoff 29 and three active enemy-shot slots;
shared shot movement remains host 3.

**PROJECT DECISION - SHAPE AND PALETTE:** canonical Shape 3 is owned by
Level 3 and reused by displayed Level 19. Shape-specific projection dispatch
is keyed by canonical ROM shape row 2 rather than the displayed level that
first introduced the shape. Palette index 1 supplies cycle-1 semantic roles
for tube, HUD, player, enemies, and pulses independently of geometry.

**EFFECTIVE-OUTPUT INVARIANT:** reusing a canonical tube shape means reusing
its effective production presentation, not merely resolving the same geometry,
metadata, model frame, or calibration objects. When a supported displayed level
repeats a canonical shape, equivalent canonical model-space tube and
entity/lane inputs must produce equivalent effective production screen-space
coordinates, except for explicitly level/cycle-specific roles such as HUD
identity and palette.

**REGRESSION SEAM:** permanent numerical-equivalence coverage protects
Level 1/17 (Shape 1), Level 2/18 (Shape 2), and Level 3/19 (Shape 3) for
representative near/middle/far tube and entity/lane points, including logical
and portrait-host coordinates. For future second-cycle levels, add the newly
supported pair as a distinct effective-output equivalence case; do not add
fake unsupported configurations.

**PROJECT DECISION - PRIOR-BOUNDARY TERMINATION:** natural Level 18 to Level
19 progression uses the existing ExitZoom and Approach paths. Direct
`--level 19` and `--start-level 19` use the accepted Level 19 terminal-at-that-stage
production configuration.

## Level 20 final closeout - 2026-11-29

**ARCADE VERIFIED - MANUAL ACCEPTANCE - LEVEL 20:** Neal manually tested the
freshly rebuilt Level 20 candidate after automated validation and reports no
regressions and no new bugs. Level 20 gameplay and presentation are accepted
for production closeout. This acceptance does not establish Level 21 behavior.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND WAVE:** Level 20 uses
displayed/effective parameter level 20, canonical Shape 4, ROM shape row 3,
Board 4, and cycle-1 palette. Ordinary supply is 23 identities in a maximum
seven-slot physical enemy envelope. Ordinary original Flippers are not
directly selectable. Tankers are 1-1, Spikers 1-2, Pulsars exactly 2, and
Fuseballs 0-0/absent. One Tanker carries two Flipper identities outside the
ordinary supply. Final live composition remains dynamically selected within
these constraints; no fixed final 23-identity tuple is part of the accepted
behavior.

**PROJECT TRANSLATION - MOVEMENT AND CARGO:** raw Flipper/Tanker speed `$A6`
maps to 2.59375 C# medium host movement. Tanker cargo uses the Straight `$07`
route and the existing Tanker/cargo identity architecture. Raw starting Spike
lane value `$E0` maps to 28.571428 C# lane height.

**PROJECT TRANSLATION - SPIKER:** the 1-2 eligible Spikers use positive ascent,
functional persistent Spike growth, retreat, and ordinary destruction. A Spike
remains below/disconnected from the rim and a Spiker head remains below the rim.
If not destroyed in the applicable ascent cycle, the Spiker retreats down the
tube and completes the shared lifecycle. Raw Spiker speed `$D0` resolves to
1.5 C# host speed; firing is enabled.

**PROJECT TRANSLATION - PULSAR AND FIRING:** the exactly two Pulsars use the
verified raw-$14 threshold mapping and existing Pulsar movement behavior;
medium/default firing is disabled. Medium Level 20 firing uses shot holdoff 23,
three simultaneous enemy shots, and existing accepted enemy-shot host movement
of +3 depth units/tick. Cargo Flipper, Tanker, and Spiker firing are enabled;
Pulsar firing is disabled and Fuseballs are ineligible.

**PROJECT DECISION - SHAPE AND PALETTE:** canonical Shape 4 remains owned by
Level 4 and is reused by displayed Level 20. Shape-specific geometry,
projection, and effective tube/entity/lane presentation dispatch remain
canonical Shape 4 keyed, while displayed Level 20 gameplay and cycle-1 palette
remain separate.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** progression is Level 19 ->
ExitZoom -> Level 20 Approach/Playing. Direct `--level 20` and
`--start-level 20` use the terminal Level 20 production configuration.
Level 20 is terminal for the accepted campaign boundary. Level 21 and later
remain unsupported and unreachable.

## Level 21 final closeout - 2026-11-29

**ARCADE VERIFIED - MANUAL ACCEPTANCE — LEVEL 21:** Neal manually tested Level
21 after correction of the production repeated-shape presentation regression.
Level 21 gameplay and corrected tube presentation pass manual testing and are
accepted for production closeout. No remaining Level 21 blocker was reported.
Easy/hard variants are not part of this acceptance.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND WAVE:** Level 21 uses
displayed/effective level 21, canonical Shape 5/Level 5 geometry, Board 4,
and cycle-1 palette. Medium supply is 24 identities in a seven-slot physical
envelope. Admission is 4 initial active Eggs, 4 maximum active Eggs, 2 maximum
approaching Eggs, and 50-tick reserve/hatch timing. Flippers are 0-4,
Tankers 1-1, Spikers 1-2, Pulsars 2-3, and Fuseballs absent. Exactly two
Flipper cargo identities remain Tanker-owned outside ordinary supply.

**PROJECT TRANSLATION - MOVEMENT, SPIKES, AND FIRING:** starting Spikes use
raw `$D8`; the Flipper program is `$53`; raw Flipper/Tanker speed `$94` maps
through the accepted C# 3.375 movement translation; raw Spiker speed `$D0`
uses the shared accepted 1.5 C# movement translation. Pulsar threshold/pulse/
flip fields use the existing Level 21 project translations, with fixed and
deep-side movement of 1 and 3.375 C# units. Medium firing uses the accepted
20-tick holdoff, three active enemy-shot slots, and the stable high-level
shared enemy-shot project translation of +5 host units/update. Medium Pulsar
firing remains disabled. These mappings are project
translations, not claims of literal ROM numeric equivalence.

**PRESENTATION AND REPEATED-SHAPE SAFEGUARD:** Level 21 reuses canonical Shape
5 and the Level 5 owned production transform, placement, scale,
projection/perspective, calibration, and local offsets. The corrected generic
safeguard dispatches repeated shapes by canonical shape ownership and compares
final tube-line output through the actual renderer and portrait camera.
Supported repeated-shape pairs are enrolled dynamically. Cycle-specific colors
may differ; effective tube geometry and placement may not.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** natural progression is
Level 21 -> ExitZoom -> Level 22 Approach -> Level 22 Playing. Level 22 is
terminal accepted production; direct startup accepts Level 22. Level 23+ remains
unsupported.

## Level 22 final closeout - 2026-11-30

**PROJECT DECISION - MANUAL ACCEPTANCE:** **LEVEL 22 MANUAL ACCEPTANCE — PASS.**
Neal manually play-tested and accepts Level 22 gameplay and presentation. Enemy
composition, Tanker cargo, Spikers, Pulsars, Fuseballs, and wave
completion/playability pass; no Level 22 blocker is reported.

**ROM-BACKED / PROJECT TRANSLATION - IDENTITY AND WAVE:** displayed/effective
Level 22 is canonical Shape 6 / Level 6, ROM shape row 5, Board 5, and cycle-1
palette. No Level-22-specific presentation calibration exists; canonical Shape
6 presentation is shared across every level using Shape 6. Ordinary supply is
25 with a seven-record physical envelope. Flippers are 0-4, Tankers 1-2,
Spikers 1-2, Pulsars 1-3, and Fuseballs 1-1. Fixed minima and variable
remaining selection produce mixed fixed/variable composition.

**ROM-BACKED - TANKER CARGO:** the effective `$16` cargo vector is
`tanker_load = [$01,$01,$01,$01]`; Level 22 Tankers carry two Flippers.
Reusable cargo-group semantics are `$01` -> two Flippers, `$02` -> two
Pulsars, and `$03` -> two Fuseballs (ROM Fuzzballs). The selected group
produces a homogeneous pair from one Tanker. This records group meanings, not
which later levels select them. Level 22 ordinary Fuseballs are independent
ordinary enemies, not Tanker cargo.

**PROJECT TRANSLATIONS / SHARED ACTORS:** starting Spike raw `$D4` maps to
approximately 28.571428 host units. Flipper movement program `$0B` is
`EightAdvanceTurn`; raw Flipper/Tanker speed `$94` maps to 3.375 host units.
Spikers are 1-2 with raw speed `$D8` and use the accepted shared Spiker
lifecycle. Pulsars are 1-3 with threshold `$A0`, beat `$04`, flip rate `$14`,
and medium/default firing disabled. Fuseballs are 1-1 with movement flag
`$40` and probability `$C0`, using the accepted shared Fuseball lifecycle.
Medium/default firing uses raw holdoff `$14` as a 20-tick project cadence,
three active enemy-shot slots from last-slot raw `$02`, and the stable
high-level shared enemy-shot project translation of +5 host units/update.
These host values are project
translations, not literal ROM numeric equivalence.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** natural progression is
Level 21 -> ExitZoom -> Level 22 Approach -> Level 22 Playing. Level 22 is
the terminal accepted production level; direct startup accepts Level 22 and
Level 23+ remains unsupported.

## Level 23 final closeout - 2026-11-30

**PROJECT DECISION - MANUAL ACCEPTANCE:** **LEVEL 23 MANUAL ACCEPTANCE — PASS.**
Neal reports all manual tests pass: gameplay and presentation, Level 22 -> 23
progression, enemy composition and Tanker/two-Flipper cargo, Spikers/Spikes,
Pulsars, ordinary Fuseball behavior, firing, playability, and completion. No
remaining Level 23 blocker is reported.

**ROM-BACKED / PROJECT TRANSLATION - CONFIGURATION:** displayed Level 23 uses
effective parameter level `$17`, Shape 7 / Level 7, ROM shape row 6, Board 6,
and cycle-1 palette. Canonical Shape 7 geometry and presentation are shared by
all levels using that shape; Level 23 has no specific tube calibration.
Ordinary supply is 26 with physical envelope 7. Bounds are Flippers 0-4,
Tankers 1-1, Spikers 1-2, Pulsars 2-2, and Fuseballs 1-1; zero-minimum
ordinary Flippers are not admitted. Composition remains mixed fixed/variable.
The cargo vector is `tanker_load = [$01,$01,$01,$01]`: every Level 23 Tanker
carries two Flippers, with no Pulsar, Fuseball, or mixed cargo.

Starting Spike raw `$D0` maps to 57.142857 host units. Flipper/Tanker raw
speed `$9D` has ROM magnitude 3.09375 and the accepted 3.09375 host
translation. Spikers use raw `$D0`, accepted 1.5 host speed, and shared
fundamental behavior. Pulsars use bounds 2-2, threshold `$A0`, pulse beat
`$04`, flip rate `$14`, and disabled medium/default firing under the shared
Pulsar policy. The ordinary Fuseball uses flag `$00`, probability `$C0`, and
the shared Fuseball lifecycle; the exact semantics of raw flag `$00` remain
unresolved and are not promoted to a new behavior claim.

Medium/default firing translates raw holdoff `$14` to 20 ticks, capacity
`$02` to three active enemy-shot slots, and shot speed `$C0` to the stable
high-level shared +5 host units/update project translation. Other eligible
actors retain shared firing policy. These are
accepted project translations, not claims of literal ROM/host numeric
equivalence.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** natural progression is
Level 22 -> ExitZoom -> Level 23 Approach -> Level 23 Playing. Level 23 is
accepted production; direct startup accepts Level 23. Level 24 is accepted
production as recorded below.

## Accepted production Level 24

**PROJECT DECISION - MANUAL ACCEPTANCE:** **LEVEL 24 MANUAL ACCEPTANCE — PASS.**
Manual testing passes for gameplay and presentation, Level 23 -> 24
progression, enemy composition and Tanker/two-Flipper cargo, Spiker, Pulsar,
Fuseball, firing, playability, and completion. No regressions or new bugs
were observed; no Level 24 blocker is reported. Visible playback of
`lvl1-16.json` was historically observed and is retained only as historical
context, not as an active regression oracle. Level 25 is not accepted.

**ROM-BACKED / PROJECT TRANSLATION - CONFIGURATION:** displayed Level 24 uses
effective parameter level `$18`, canonical Shape 8 / Level 8, ROM shape row 7,
Board 7, and palette cycle 1. It has no Level-24-specific tube calibration;
canonical Shape 8 presentation is shared across every displayed level using
Shape 8. Ordinary supply is 27 with physical envelope 7. Bounds are Flippers
0-5, Tankers 1-1, Spikers 1-2, Pulsars 2-2, and Fuseballs 1-1. Zero-minimum
ordinary Flippers are excluded, and composition remains mixed fixed/variable.
The cargo vector is `tanker_load = [$01,$01,$01,$01]`: every Tanker carries
two Flippers, not Pulsars, Fuseballs, or mixed cargo. Cargo Flippers use
accepted Tanker cargo behavior.

Starting Spike raw `$C8` maps to approximately 71.42857 host units. The
ordinary Flipper movement selector is `$19`, but ordinary Flippers are
ineligible. Raw Flipper/Tanker speed `$9A` has ROM magnitude 3.1875 and the
accepted host translation is 3.1875. Spikers are 1-2 with raw speed `$D0`,
accepted 1.5 host speed, and shared fundamental behavior. Pulsars are 2-2
with threshold `$A0`, pulse beat `$04`, flip rate `$28`, and disabled
medium/default firing; their shared accepted project movement mapping is
preserved. The ordinary Fuseball is 1-1 with movement flag `$40`, probability
`$C0`, and shared Fuseball behavior. Exact observable mapping of the raw
Fuseball values remains a non-blocking project-translation uncertainty, not a
new behavior claim.

Medium/default firing translates raw holdoff `$14` to 20 ticks, capacity
`$02` to three simultaneous enemy-shot slots, and shot speed `$C0` to the stable
high-level shared +5 host units/update project translation. Pulsar firing is
disabled; other eligible actors retain shared
firing policy. These host values are accepted project translations, not
literal ROM/host numeric equivalence.

**PROJECT DECISION - PROGRESSION AND TERMINATION:** natural progression is
Level 23 -> ExitZoom -> Level 24 Approach -> Level 24 Playing. Level 24 is
terminal accepted production; Level 25+ remains unsupported under the
established terminal-boundary advancement rule.

## Accepted production Level 25

**ARCADE VERIFIED — MANUAL ACCEPTANCE:** **LEVEL 25 MANUAL ACCEPTANCE — PASS.**
Neal reports Level 25 gameplay and presentation pass manual testing; Level
24 -> 25 progression, enemy behavior, Tanker cargo, Flippers, Spikers,
Pulsars, Fuseballs, firing/playability/completion, and recorded playback all
pass. No remaining Level 25 blocker is reported. This acceptance is not Level
26 evidence.

**ROM-BACKED / PROJECT TRANSLATION — CONFIGURATION:** displayed/effective
Level 25 uses canonical owner Level 9, canonical Shape 14 / ROM shape row 13,
Board 13, and palette cycle 1. It has no Level-25-specific calibration.
Ordinary enemy supply is 28 with seven physical enemy slots. Bounds are
Flippers 0-4 with ordinary selection disabled, Tankers 1-1, Spikers 1-2,
Pulsars 2-2, and Fuseballs 1-1. Starting Spike raw `$C0` translates to
accepted host height 85.714.

The ordinary Flipper route uses ROM `$53` translated to the existing
`Level9SpikeSensitive` C# strategy: post-advance current-lane Spike gate,
existing-direction flip, continuation, resumed movement, and shared rim
handoff. This is an accepted PROJECT TRANSLATION, not a claim of C# route
equivalence at unrelated levels. Tanker cargo is separate: straight `$07`
Flipper cargo, with no mixed cargo.

Accepted host speeds are Flipper/Tanker 3.28125, Spiker 1.5, and fixed Pulsar
1.375. Pulsar threshold `$A0`, pulse `$04`, and flip rate `$14` use the shared
Pulsar seam; medium/default Pulsar firing remains disabled. Fuseballs use
`$00/$C0` and shared behavior. Medium/default firing uses 20-tick holdoff,
three active enemy-shot slots, and the stable high-level shared +5 host
enemy-shot project translation. Raw values remain ROM provenance rather than
host numeric identity.

**PROJECT DECISION — PRESENTATION AND PROGRESSION:** Level 25 reuses canonical
Level 9 geometry and accepted calibration through the shared canonical owner
lookup. Natural progression is `Level 24 -> ExitZoom -> Level 25 Approach ->
Level 25 Playing`.

**LEVEL 26 — MANUAL ACCEPTANCE:** `LEVEL 26 MANUAL ACCEPTANCE — PASS`.
Neal manually accepted composition, Tanker-cargo Flipper behavior,
post-Blaster-death reconstruction, presentation, playability, and completion.
Ordinary original Flippers are disabled. Visible Flippers arise from Tanker
cargo or the accepted cargo-lifecycle representation. All Eggs remain visually
identical tiny red dots: there is no individual Flipper entering independently
from the bottom and no Egg that materializes an individual Flipper after
accepted reconstruction.

The accepted Tanker cargo is two Flippers. ROM movement program `$87` maps to
the reusable C# semantic strategy `PlayerRelativeFlipAwayFourAdvance`: cargo
repeatedly flips while climbing, advances four steps after the flip,
recalculates relative to the player, and repeats until rim arrival or
destruction where depth permits. This is a **PROJECT TRANSLATION**; it is not
permanent `Straight07` or a Level-26-only actor engine.

Level 26 uses `UsesGenericRomDeathReconstruction`. Unresolved cargo obligations
are reconstructed generically after Blaster death rather than re-entering by
individual cargo Egg/bottom Flipper. Later visible Flippers arise through
Tanker release. This generic ledger translation is **PROJECT TRANSLATION /
PROJECT DECISION**, not literal Atari identity bookkeeping.

Displayed Level 26 reuses canonical first-cycle owner Level 10 presentation.
There is no Level-26-specific calibration. Natural progression is
`Level 25 -> ExitZoom -> Level 26 Approach -> Level 26 Playing`. Level 26 is
terminal accepted production; Level 27+ remains unsupported.

**TANKER-SHOT — MANUAL ACCEPTANCE:** `TANKER-SHOT STABLE LEVELS 17-32
TRANSLATION MANUAL ACCEPTANCE — PASS`. Level 20 and Level 21 MAME runtime
measurements establish a sustained approximately 2-unit Tanker/projectile lead
in the high-level region. The accepted C# translation preserves existing Tanker
movement and routes one shared projectile movement through the enemy-projectile
path: effective Levels 1-20 retain 3 host units/update, while effective Levels
21-32 use 5 host units/update. The value `5` is a practical
**PROJECT TRANSLATION**, not a literal ROM conversion. It keeps projectiles
ahead of Tankers and preserves coherent Tanker, Spiker, and Flipper firing.

**DEVELOPMENT ONLY — GLOBAL INVINCIBILITY:** the `--invincible` diagnostic is
accepted for the shared supported-level path. It suppresses Blaster destruction
and life/death/re-entry consequences while leaving enemies, firing, targeting,
collision evaluation, and wave obligations active. It automatically covers all
supported current/future levels but does not expand supported levels. This is
not arcade behavior.

## Level 27 final closeout

**ARCADE VERIFIED — MANUAL ACCEPTANCE:** Level 27 gameplay, playability and
completion, Flipper behavior, and presentation/tube alignment pass manual
testing. Record `LEVEL 27 MANUAL ACCEPTANCE — PASS`. Levels 1-27 are accepted
production; Level 27 is terminal and Level 28+ is unsupported.

**PROJECT DECISION / ROM-BACKED CONFIGURATION:** Level 27 is effective
progression index 26 and displayed/effective level 27. It reuses canonical
presentation owner Level 11, with no Level-27-specific tube geometry,
projection, calibration, placement, or entity compensation. Ordinary original
supply is 27 in a seven-record physical envelope. Ordinary Flippers are
ineligible and disabled. Tanker, Spiker, Pulsar, and Fuseball minima/maxima
are 1/1, 1/2, 2/2, and 1/1. Tanker cargo is one homogeneous pair of two
Flipper identities. Flipper/Tanker host speed is 3.09375, Spiker host speed is
1.5, starting Spike host translation is approximately 114.286, enemy-shot
holdoff is 20 ticks, and active enemy-shot slots are 3.

**PROJECT DECISION — FLIPPER REUSE:** Level 27 reuses the accepted Level 11
semantic Flipper behavior and `BelowRimFlipperProgram.Level11Repeating24`; it
does not add a Level-27 Flipper movement strategy. This relationship is
accepted through manual gameplay testing, not established as a separate ROM
investigation.

**PROJECT WORKING ASSUMPTION — LEVELS 27-32:** fundamental enemy behavior is
treated as stable through the game unless Neal's manual gameplay testing
demonstrates a concrete discrepancy. Levels 27-32 reuse the accepted enemy
fundamentals and corresponding Levels 11-16 Flipper patterns for the matching
tube-pattern behavior. This is a project working assumption and manual
validation strategy, not a whole-game ROM-proven invariance.

**PROJECT TRANSLATION — PROJECTILES:** effective Levels 21-32 retain the
shared 5 host units/update enemy-projectile translation. It applies to Level
27 through the shared Tanker, Spiker, and Flipper firing path and preserves
Tanker-projectile lead. It is not a Level-27-specific projectile tuning.

**DEFERRED / NON-BLOCKING — SHARED RIM-ENTITY RENDERING:** MAME comparison
found that rim Flippers on Levels 11 and 27 and Level 27 Pulsars appear
vertically stretched/taller and narrower relative to arcade rendering. Pulsar
pulsing makes the apparent distortion more noticeable. The tube aligns
extremely closely and this is not a tube geometry or projection defect. It is
deferred without gameplay or rendering changes. Future investigation is
limited to shared entity rendering and Incitti engineering comparison, not ROM
vector drawing or MAME vector-renderer research.

**PULSAR BEHAVIOR STATUS:** the earlier deferral is superseded for Levels
17-32 by the manually accepted shared-policy promotion documented above.
Levels 33+ remain unchanged/deferred. The visual aspect issue is separate from
the Pulsar gameplay behavior promotion.

## Level 28 final closeout

**ARCADE VERIFIED — MANUAL ACCEPTANCE:** overall Level 28 gameplay passes
manual testing. Record `LEVEL 28 MANUAL ACCEPTANCE — PASS`. Neal's manual MAME
verification and play-testing also pass the corrected Fuseball maximum 1.
Record `LEVEL 28 FUSEBALL MAXIMUM CORRECTION: MANUAL ACCEPTANCE — PASS`.
Evidence classification:
`NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE CORRECTION`. Levels 1-28
are accepted production; Level 28 is terminal and Level 29+ is unsupported.

**PROJECT DECISION / ROM-BACKED CONFIGURATION:** Level 28 is effective
progression index 27 and displayed/effective level 28. It reuses canonical
presentation owner Level 12, with no Level-28-specific tube geometry,
projection, calibration, placement, or ExitZoom correction. Ordinary original
supply is 29 in a seven-record physical envelope. Ordinary Flipper selection
is disabled; Flipper bounds are 0-5. Tanker, Spiker, Pulsar, and Fuseball
minima/maxima are 1-2, 1-1, 1-3, and 1-1. The accepted Fuseball bounds are
1-1 after the manually verified maximum correction.

Tanker cargo types are raw $03 and $01. Flipper/Tanker host speed is 3.5,
Spiker host speed is 1.5625, starting Spike raw is $A8, Pulsar threshold is
$A0, Pulsar flip rate is $14, Fuseball movement is $40/$C0, shot holdoff is
20 ticks, and enemy-shot capacity is 3.

**PROJECT DECISION — FLIPPER AND PRESENTATION REUSE:** Level 28 reuses the
accepted Level 12 `BelowRimFlipperProgram.Level12ConstantFlip` semantics and
canonical Level 12 presentation. It does not add a Level-28-specific Flipper
strategy or presentation/calibration correction.

**PROJECT WORKING ASSUMPTION — LEVELS 27-32:** fundamental enemy behavior
remains stable until Neal's manual gameplay identifies a concrete discrepancy.
Levels 27-32 reuse corresponding Levels 11-16 Flipper patterns. No additional
Level 28 behavior change was established.

**PROJECT TRANSLATION — PROJECTILES:** effective Levels 21-32 retain the
shared 5 host units/update enemy-projectile translation. Level 28 inherits the
stable translation through the shared firing path; no Level-28-specific
projectile tuning was added.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 27 -> ExitZoom -> Level 28 Approach -> Level 28 Playing`. Level 28 is
terminal; direct startup for Level 29 and later production levels remains
unsupported.

**DEFERRED:** broader Pulsar gameplay behavior remains deferred until after
Level 32 unless explicitly reopened. The shared Level 11/27 rim-entity
rendering discrepancy remains deferred and is not a Level 28 blocker.

## Level 29 final closeout

**MANUAL ACCEPTANCE — PASS:** Neal manually accepted Level 29 gameplay.
Accepted production is Levels 1-29; Level 29 is terminal and Level 30+ is
unsupported.

**PROJECT DECISION / ROM-BACKED CONFIGURATION:** Level 29 is displayed and
effective level 29, progression index 28, Board 12, canonical presentation
owner Level 13, and second-cycle palette 1. Ordinary original supply is 27
within seven physical enemy-record slots. Ordinary Flipper selection is
disabled with bounds 0-5. Tanker, Spiker, Pulsar, and Fuseball bounds are
1-1, 1-2, 2-2, and 1-1. Tanker cargo raw types are `$01`, `$01`.

Flipper/Tanker host speed is 3.375; Spiker host speed is 1.5. Starting Spike
raw is `$A0`, translated to approximately 142.857 host units. Pulsar threshold
is `$A0`, pulse beat `$04`, flip rate `$14`, and firing is disabled. Fuseball
movement inputs are `$00` / `$C0`. Enemy-shot holdoff is 20 ticks, active
enemy-shot capacity is 3, and the shared enemy-projectile translation is 5
host units/update for effective Levels 21-32.

**PULSAR BOUNDS / EVIDENCE CONFLICT:** accepted Level 29 bounds are 2-2 from
the explicit Level 29 table bytes. An older prose summary says Levels 17-32
maximum 3, while the frozen accepted Level 28 translation is 1-3. Preserve
Level 28 and do not reopen this conflict during closeout. The candidate
shared-behavior promotion for Levels 17-32 does not alter or resolve this
per-level bounds conflict; Levels 33+ remain unchanged/deferred.

**PROJECT DECISION — FLIPPER AND PRESENTATION REUSE:** Level 29 reuses
accepted Level 13 `BelowRimFlipperProgram.Level9SpikeSensitive` semantics and
canonical Level 13 presentation. No Level-29-specific geometry, projection,
calibration, placement, or ExitZoom correction was added.

**PROJECT TRANSLATION — PROJECTILES:** Level 29 inherits the shared 5 host
units/update enemy-projectile translation for effective Levels 21-32. This is
the accepted practical C# translation, not a claim of exact fractional ROM
equivalence.

**WORKING ASSUMPTION — LEVELS 27-32:** fundamental enemy behavior remains
stable unless Neal's manual gameplay identifies a concrete discrepancy.
Corresponding Levels 11-16 Flipper patterns are reused. Manual gameplay is
the acceptance authority; investigate only concrete discrepancies.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 28 -> ExitZoom -> Level 29 Approach -> Level 29 Playing`. Level 29 is
terminal; direct startup for Level 30 and later production levels remains
unsupported. Global `--invincible` remains DEVELOPMENT-ONLY and uses shared
supported-level handling.

**PULSAR BEHAVIOR STATUS:** the earlier deferral is superseded for Levels
17-32 by the manually accepted shared-policy promotion documented above.
Levels 33+ remain unchanged/deferred. The shared Level 11/27 rim-entity
rendering discrepancy remains deferred/non-blocking.

## Level 30 final closeout

**MANUAL ACCEPTANCE — PASS:** Neal reported `LEVEL 30 MANUAL ACCEPTANCE —
PASS`. Accepted production is Levels 1-30; Level 30 is terminal and Level 31+
is unsupported. No additional Level 30 gameplay correction was requested.

**PROJECT DECISION / CONFIGURATION:** displayed/effective Level 30 uses
progression index 29, Board 13, canonical presentation owner Level 14, and
second-cycle palette 1. Ordinary original supply is 29 in seven physical
enemy slots. Ordinary Flipper selection is disabled with bounds 0-5. Tanker,
Spiker, Pulsar, and Fuseball bounds are 1-2, 1-1, 1-3, and 1-1. Tanker cargo
raw types are `$02`, `$03`. Starting Spike raw is `$A0`, translated to about
142.857 host units. Flipper/Tanker speed is 3.09375 and Spiker speed is
1.5625. Pulsar threshold is `$A0`, pulse beat `$04`, flip rate `$14`, and
firing is disabled. Fuseball movement inputs are `$40` / `$C0`. Shot holdoff
is 20 ticks and active enemy-shot capacity is 3.

**MANUAL CONFIGURATION AUTHORITY:** `MaximumPulsars = 3` and
`MaximumFuseballs = 1` are accepted as `NEAL MANUAL MAME VERIFICATION /
PROJECT ACCEPTANCE INPUT`. They are no longer investigation questions; older
conflicting table/prose interpretations are not reopened here.

**PROJECT DECISION — FLIPPER AND PRESENTATION REUSE:** Level 30 reuses
accepted Level 14 Flipper behavior and canonical Level 14 presentation. No
Level-30-specific movement or presentation adjustment was introduced.

**PROJECT TRANSLATION — PROJECTILES:** effective Levels 21-32 retain the
accepted 5 host units/update enemy-projectile translation. This is the
accepted practical C# translation, not a claim of exact fractional ROM
equivalence.

**PROJECT WORKING ASSUMPTION — LEVELS 27-32:** fundamental enemy behavior is
assumed stable unless Neal's manual gameplay identifies a concrete
discrepancy. Corresponding Levels 11-16 Flipper behavior is reused. Manual
gameplay remains the acceptance authority; investigate only concrete observed
discrepancies.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 29 -> ExitZoom -> Level 30 Approach -> Level 30 Playing`. Level 30 is
terminal; direct startup for Level 31 and later production levels remains
unsupported. Global `--invincible` remains DEVELOPMENT-ONLY and uses shared
supported-level handling.

**PULSAR BEHAVIOR STATUS:** the earlier deferral is superseded for Levels
17-32 by the manually accepted shared-policy promotion documented above.
Levels 33+ remain unchanged/deferred. The shared Level 11/27 rim-entity
rendering discrepancy remains deferred/non-blocking.

## Level 31 final closeout

**MANUAL ACCEPTANCE — PASS:** Neal reported `LEVEL 31 MANUAL ACCEPTANCE —
PASS` after retesting the selector-dispatch and Flipper/Tanker speed
corrections. Accepted production is Levels 1-31; Level 31 is terminal and
Level 32+ is unsupported. Manual acceptance covers mixed-species admission,
non-serialized Spiker admission, practical Tanker/Flipper climbing, clear
Tanker projectile lead, accepted Level 15 Flipper behavior, Pulsar maximum
four, Fuseball maximum one, Spiker maximum one, normal Tanker/two-Flipper
cargo, wave completion, and terminal behavior.

**PROJECT DECISION / CONFIGURATION:** displayed/effective Level 31 uses
progression index 30, Board 14, canonical presentation owner Level 15, and
second-cycle palette 1. Ordinary supply is 31 in seven physical enemy slots.
Flippers are 0-5 with ordinary selection disabled; Tankers are 1-3, Spikers
1-1, Pulsars 1-4, and Fuseballs 1-1. Tanker cargo contains two Flipper
identities. `MaximumPulsars = 4` and `MaximumFuseballs = 1` were manually
verified against MAME before implementation and are accepted configuration;
`MaximumSpikers = 1` is retained. These caps are not reopened as research
questions.

**SELECTOR DISPATCH CORRECTION:** Level 31 enabled both
`UsesLevel11ParameterDevelopmentBaseline` and
`UsesLevel31RomWavePolicy`, while production `CreateLevel3MixedEnemy`
checked the Level 11 baseline first. The resulting `Level11WaveSelection`
dispatch serialized Spiker admission, producing a repeated one-Spiker-at-a-
time wave. Accepted production checks `UsesLevel31RomWavePolicy` first and
dispatches to `Level31WaveSelection`; the Level 11 parameter baseline remains
enabled for its other shared consumers. The production-path regression
requires a real Level 31 Egg to admit one Spiker alongside a valid non-Spiker.
Separate ownership regressions preserve the accepted Level 11, Level 15, and
Level 30 selectors.

**PROJECT TRANSLATION — SPEED AND PROJECTILE LEAD:** raw Level 31 Flipper
speed remains `$60`; accepted practical Flipper/Tanker host speed is
3.09375. This translation is not literal raw-speed equality. Enemy projectile
speed remains 5 host units/update, yielding positive relative movement of
1.90625 against the Level 31 Tanker/Flipper speed. The production regression
protects sustained projectile lead. The Level 31 Pulsar deep-side speed is
explicitly preserved at 5.0 and is independent of the corrected
Flipper/Tanker constant. Do not reinterpret Pulsar behavior. The accepted
effective Levels 21-32 projectile translation is a project translation, not
literal ROM-speed equality.

**PROJECT DECISION — FLIPPER AND PRESENTATION REUSE:** Level 31 uses accepted
Level 15 Flipper behavior and canonical Level 15 presentation, as verified
within the Levels 27-32 repeated-tube pattern. No Level-31-specific movement
strategy, geometry, projection, calibration, or placement is introduced.

**PROJECT WORKING ASSUMPTION — LEVELS 27-32:** fundamental enemy behavior is
assumed stable unless Neal observes a concrete discrepancy during manual
gameplay. Level 32's intended Flipper relationship is accepted Level 16
behavior, but Level 32 remains unsupported and is not implemented.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 30 -> ExitZoom -> Level 31 Approach -> Level 31 Playing`. Level 31 is
terminal; Level 32+ remains unsupported.

**DEFERRED:** broader Pulsar gameplay investigation remains deferred until
after Level 32. The shared Level 11/27 rim-entity rendering discrepancy
remains deferred/non-blocking.

## Level 32 final closeout

**MANUAL ACCEPTANCE — PASS:** Neal manually retested the corrected Level 32
candidate and reported `LEVEL 32 MANUAL ACCEPTANCE — PASS`. Accepted
production is Levels 1-32; Level 32 is terminal and Level 33+ is unsupported.

**PROJECT DECISION / ROM-BACKED CONFIGURATION:** displayed/effective Level 32
uses progression index 31, Board 15, canonical presentation owner Level 16,
and second-cycle palette 1. Ordinary original supply is 27 in seven physical
enemy-record slots. Ordinary Flipper selection is disabled with bounds 0-5;
Tanker, Spiker, Pulsar, and Fuseball bounds are 1-1, 1-2, 2-2, and 1-1.
Tanker cargo uses raw `$01`/`$01` and two Flipper identities.

Raw Flipper/Tanker speed remains `$8B`; accepted practical C# host speed is
3.09375. This is a PROJECT TRANSLATION, not literal raw-byte equality.
Spiker host speed is 1.5, starting Spike raw is `$A8`, Pulsar threshold/pulse
beat/flip rate are `$A0`/`$04`/`$28`, fixed Pulsar movement is 1.375, and
deep-side Pulsar speed is independently 5.0. Fuseball movement inputs are
`$40`/`$C0`. Shot holdoff is 20 ticks, active enemy-shot capacity is 3, and
enemy projectile movement is 5 host units/update with positive Tanker
projectile lead.

**SELECTOR AND MIXED ADMISSION:** real production dispatch gives a distinct
Level 32 ROM-configuration selector ownership ahead of the shared Level 11
baseline. Permanent coverage protects required species, maxima, the
seven-record envelope, variable remaining selection, Tanker cargo, and
production mixed admission. No exact whole-wave species sequence is claimed.

**SHARED-CENTER RUNTIME CORRECTION:** the initial candidate reused Level 16
geometry, pivot mode, and below-rim/cargo policy but omitted
`RomFlipperLaneAngles`. The missing metadata entered generic spatial
endpoint calculation and could throw on polygon intersection. Accepted
production restores `Level16Production.RomFlipperLaneAngles`; the exception
and generic fallback remain invalid and unchanged. Dynamic shared-center
contracts cover canonical Level 16 repetitions including Level 32, real
Tanker-cargo projection, and production draw callbacks.

**FLIPPER AND PRESENTATION REUSE:** Level 32 reuses accepted Level 16
Flipper/cargo behavior and canonical Level 16 presentation. No
Level-32-specific geometry, calibration, projection, or movement strategy was
added.

**PROGRESSION AND TERMINATION:** natural progression is
`Level 31 -> ExitZoom -> Level 32 Approach -> Level 32 Playing`. Level 32 is
terminal; Level 33+ is unsupported.

**DEFERRED AND FOLLOW-UP:** broader Pulsar gameplay and the Level 11/27
rim-entity rendering discrepancy remain deferred. The post-Level-32
architecture concern is that separately assignable semantic configuration
fields can permit incomplete reuse; this closeout records it only and
authorizes no architecture refactoring.

## Accepted production Level 33

**LEVEL 33 MANUAL GAMEPLAY ACCEPTANCE — PASS:** Neal accepted normal Level 33 play,
including its enemy composition and caps, Tanker cargo and marker, Fuseball
cargo release and placement, Straight07 death/re-entry, practical speed,
positive Tanker projectile lead, presentation, wave completion, and terminal
behavior. This records the accepted gameplay outcome, not a claim that every
implementation detail was arcade-observed.

**ROM-LISTING-BACKED CONFIGURATION:** displayed Level 33 uses progression index 32,
effective gameplay parameter 33 (`$21`), and ordinary supply 33. Its species
bounds are ordinary Flippers 0-5, Tankers 1-2, Spikers 0-0, Pulsars 1-3, and
Fuseballs 1-5. Ordinary Flipper admission is disabled and there are no
starting Spikes. The Tanker cargo vector is `$01, $01, $03, $01`.

**PROJECT TRANSLATION / PROJECT DECISION:** Level 33 uses canonical Level 1
tube presentation and palette cycle 2. Tanker cargo is represented by two
typed identities that retain original owner, child ordinal, species, and
lifecycle. Allowed pairs are two Flippers or two Fuseballs; Pulsar and mixed
cargo are excluded. Latent Fuseball cargo participates in the five-Fuseball
species cap, and releasing it materializes those existing identities.

**ARCADE VERIFIED / MANUAL ACCEPTANCE:** Flipper- and Fuseball-carrying
Tankers release two children in adjacent lanes at the Tanker's release depth
on Blaster destruction and natural rim/top arrival. Fuseball children retain
existing Fuseball behavior. A Fuseball-carrying Tanker has the accepted
small multicolor center marker; it is presentation only.

**PROJECT TRANSLATION:** Fresh Straight07 and Level17Straight07 cargo
re-entry begins on the straight-climb leg without a carrier-release
transition. A newly released child continues to use its actual Tanker
release transition. Practical Flipper/Tanker host speed 3.09375 and enemy
projectile speed 5 are host mappings, not literal ROM byte conversions.
The cycle-2 host palette follows MAME visual evidence; its RGB values are not
recovered Atari palette bytes.

**PROJECT DECISION / DEFERRED:** player-shot geometry is shared and its two
colors are selected by 16-level presentation cycle. Cycles 0 (Levels 1-16),
1 (17-32), and 2 (33-48) currently use equal existing project-translated
colors. Per-cycle arcade Blaster-shot color fidelity remains deferred; future
cycle corrections belong in the shared cycle palette seam. Level 32
progresses through ExitZoom to Level 33 Approach and Playing. Level 33 is
terminal; Level 34+ is unsupported.

## Accepted production Level 34

**LEVEL 34 MANUAL GAMEPLAY ACCEPTANCE — PASS:** Neal reports
`LEVEL 34 MANUAL GAMEPLAY ACCEPTANCE — PASS` for the complete Level 34
candidate. No additional manual gameplay run is required solely for closeout.

**ARCADE-OBSERVED / SUPPLIED BY NEAL:** Level 34 has no starting Spikes and no
Spikers. Maximum Tankers is 2, maximum Pulsars is 3, and maximum Fuseballs is
5.

**ROM-BACKED DATA:** displayed Level 34 uses progression index 33 and effective
gameplay parameter 34 (`$22`). Medium/default ordinary original supply is 27
from the ROM hexadecimal `$1B-$27` constant range. The applicable parameter
and cargo rows establish the settled Level 34 bounds and homogeneous
Flipper/Fuseball Tanker cargo.

**ACCEPTED REPEATED BEHAVIOR:** canonical Shape 2 is reused through the Level 2
presentation owner, shape row 1, and Board 1. Persistent colors use cycle 2,
independently of tube shape. Level 34 reuse of the shared
`EightAdvanceTurn` / `$0B` Flipper program and rim handoff preserves the
established actor lifecycle.

**PROJECT TRANSLATION:** the seven-unit physical/project envelope, 3.09375
practical Flipper/Tanker host speed, projectile speed 5, positive Tanker
projectile lead, typed cargo lifecycle, and cycle-2 palette reuse are host
mappings rather than byte-for-byte ROM representations.

**PROJECT DECISION:** accepted Level 33 supply remains frozen at 33 despite
the supply-provenance correction establishing 27 for Level 34. Variable
admission is represented with availability and minima rather than a brittle
fixed whole-wave species sequence. Tanker cargo is exactly two homogeneous
Flipper identities or exactly two homogeneous Fuseball identities; Pulsar and
mixed cargo are excluded.

Level 33 naturally progresses through ExitZoom to Level 34 Approach and Playing.
Level 34 is direct-startable and terminal. Level 35+ remains unsupported.

## Accepted production Level 35

**LEVEL 35 MANUAL GAMEPLAY ACCEPTANCE — PASS:** Neal reports
`LEVEL 35 MANUAL GAMEPLAY ACCEPTANCE — PASS` for the complete Level 35
candidate. He observed no new bugs or regressions. No additional manual
gameplay run is required solely for closeout.

**ARCADE-OBSERVED / SUPPLIED BY NEAL:** Level 35 has no starting Spikes and no
Spikers. Maximum Tankers is 2, maximum Pulsars is 3, maximum Fuseballs is 5,
practical enemy speed is equivalent to accepted Level 34, and no manually
detectable fundamental gameplay difference was reported.

**ROM-BACKED DATA:** displayed Level 35 uses progression index 34 and effective
gameplay parameter 35 (`$23`). Medium/default ordinary original supply is 27.
The applicable parameter and cargo rows establish the settled Level 35 bounds
and homogeneous Flipper/Fuseball Tanker cargo.

**ACCEPTED REPEATED BEHAVIOR:** canonical Shape 3 is reused through the Level 3
presentation owner, shape row 2, and Board 2. Persistent colors use cycle 2,
independently of tube shape. Level 35 reuses the shared
`EightAdvanceTurn` / `$0B` Flipper program and rim handoff.

**PROJECT TRANSLATION:** the seven-unit physical/project envelope, 3.09375
practical Flipper/Tanker host speed, projectile speed 5, positive Tanker
projectile lead, typed cargo lifecycle, and cycle-2 palette reuse are host
mappings rather than byte-for-byte ROM representations.

**PROJECT DECISION:** variable admission is represented with availability and
minima rather than a brittle fixed whole-wave species sequence. Tanker cargo
is exactly two homogeneous Flipper identities or exactly two homogeneous
Fuseball identities; Pulsar and mixed cargo are excluded.

Level 34 naturally progresses through ExitZoom to Level 35 Approach and Playing.
Level 35 is direct-startable and progresses naturally to Level 36.

## Accepted production Levels 36-38

**MANUAL ACCEPTANCE — PASS:** Neal reports
`LEVEL 36 MANUAL GAMEPLAY ACCEPTANCE — PASS`,
`LEVEL 37 MANUAL GAMEPLAY ACCEPTANCE — PASS`, and
`LEVEL 38 MANUAL GAMEPLAY ACCEPTANCE — PASS` for the complete manually
accepted candidates.

**ARCADE-OBSERVED / SUPPLIED BY NEAL:** Levels 36-38 begin with short starting
Spikes at 5% of maximum Spike height (20 host units at depth 400). They contain
no Spikers, so normal play has no Spiker-driven Spike growth. The maximum
Flippers, Tankers, Pulsars, and Fuseballs are 3, 2, 3, and 5.

**ROM-BACKED DATA:** displayed/progression/effective identities are 36/35/36
(`$24`), 37/36/37 (`$25`), and 38/37/38 (`$26`). Each level has ordinary supply
31 and the cargo vector `[0x01, 0x01, 0x02, 0x03]`, whose identities are
Flipper, Pulsar, and Fuseball in homogeneous two-cargo pairs.

**ACCEPTED REPEATED BEHAVIOR:** canonical Levels 4, 5, and 6 presentation
owners are reused for Levels 36, 37, and 38. The repeated Flipper movement
families are Levels 4/20, 5/21, and 6/22. Persistent gameplay colors use cycle
2 independently of tube shape.

**PROJECT TRANSLATION:** seven-unit physical/project envelope, 20-unit
starting-Spike mapping, practical 3.09375 Flipper/Tanker speed, projectile
speed 5, positive Tanker projectile lead, typed cargo identity/lifecycle,
canonical presentation reuse, and cycle-2 palette reuse are host mappings.
Pulsar cargo remains ROM-backed where the cargo vector establishes it, but
Pulsar-cargo rarity is UNKNOWN. The project has no occupancy, rarity,
weighting, or forced-cargo rule.

**PROJECT DECISION:** variable admission uses the existing availability/minima
architecture rather than fixed whole-wave species totals. Cargo is homogeneous;
mixed Tanker cargo is not permitted.

Level 35 naturally progresses through ExitZoom to Level 36. Level 36 progresses
to Level 37 and Level 37 progresses to Level 38. Level 38 is direct-startable
and naturally progresses to Level 39.

## Accepted production Levels 39-43

**MANUAL ACCEPTANCE — PASS:** Neal reports final Level 43 gameplay acceptance
after the continuous-growth and lane-selection corrections. Levels 39-42 and
the remaining Level 43 gameplay had already passed manual testing. Levels
1-43 are accepted production. Level 43 is terminal; Level 44+ remains
unsupported.

**IDENTITY AND PRESENTATION:** Displayed/progression/effective identities are
39/38/39 through 43/42/43. Canonical presentation owners are Levels 7-11
(shape rows 6-10; Boards 6-10); persistent gameplay colors use palette cycle 2.
This repeated presentation does not imply shared level identity or wave data.

**SUPPLY AND CONFIGURATION:** ROM-backed ordinary original supply is 31 for
Levels 39-40 and 35 for Levels 41-43. The physical/project envelope is seven.
Each level uses the accepted default 20-host-unit starting Spikes. Maximum
Tankers are 2 throughout. Maximum Spikers are 0 on Levels 39-42 and 1 on
Level 43. Maximum Pulsars are 3 on Level 39 and 5 on Levels 40-43; maximum
Fuseballs are 5 on Level 39 and 3 on Levels 40-43. Level 43's accepted
configuration is MaximumTankers = 2, default Spikes, MaximumSpikers = 1,
MaximumPulsars = 5, and MaximumFuseballs = 3.

**CARGO AND COMPOSITION:** The Level 39 cargo vector is
`[0x01, 0x01, 0x03, 0x03]`; Levels 40-43 use
`[0x01, 0x01, 0x02, 0x03]`. Tankers own two typed identities of a permitted
homogeneous species pair. Availability/minima drive variable admission rather
than a fixed whole-wave species tuple. Pulsar-cargo rarity and exact final
variable species totals remain UNKNOWN; they are not inferred from visible
actors or invented as configuration rules.

**LEVEL 43 SPIKER — ARCADE-OBSERVED / SUPPLIED BY NEAL:** At most one Spiker
is present at a time. A Spiker that begins growing continues toward maximum
height unless a Blaster shot destroys it first; it does not make voluntary
shorter growth attempts. After a surviving Spiker returns to the bottom, it
selects a new lane for its next climb instead of repeatedly cycling in the
same lane. The accepted C# PROJECT TRANSLATION tracks selected lanes for that
Spiker identity and avoids reuse until all playable lanes have been visited,
then starts another cycle. This exact 16-lane cycle is the accepted host
implementation; the arcade observation establishes the changed lane on
re-entry, not ROM storage or a byte-for-byte lane-selection algorithm.

## Accepted production Levels 44-48

**MANUAL ACCEPTANCE - PASS:** Neal reports final gameplay acceptance for
Levels 44, 45, 46, 47, and 48, with no new bugs and no regressions. Levels
1-48 are accepted production; Level 48 is terminal and Level 49+ remains
unsupported.

**CONFIGURATION:** Medium/default ordinary supply is 33, 34, 35, 36, and 37
for Levels 44-48; hard supply is 37, 38, 39, 41, and 42. Maximum Tankers
are 2 on Level 44 and 3 on Levels 45-48. Maximum Flippers is 5, Maximum
Pulsars is 3, Maximum Fuseballs is 3, and Maximum Spikers is 1 on all five
levels. Configuration values are ROM-BACKED except MaximumPulsars and the
practical Spiker-speed mapping are Neal's settled implementation decisions.

**SPIKER POLICY AND SPEED:** Levels 44-48 reuse the accepted Level 43 Spiker
growth and lane-reentry policies: continuous growth toward maximum height
unless destroyed, no voluntary shorter-growth sequence, and selection of a
new lane after surviving return to the bottom. The Level 43 speed/path remains
distinct and unchanged. Levels 44-48 use the existing `$D8 -> 1.5625f`
PROJECT TRANSLATION rather than Level 43's accepted `$D0 -> 1.5f` path.

**PRESENTATION:** Levels 44-48 reuse the established 16-shape production
presentation cycle and independent cycle palette/HUD behavior.

Spinner control is accepted as correct. The earlier suspected reversed-spinner
concern was withdrawn and is not an accepted behavior or production change.

## Accepted production Levels 49-64

**MANUAL ACCEPTANCE - PASS:** Neal reports that all 16 Levels 49-64 passed
manual gameplay testing with no new bugs and no regressions. The cycle-four
color scheme matches perfectly. Level 64 is the current terminal production
level; Level 65+ is unsupported. This milestone acceptance is not a claim that
every individual level parameter has been compared against MAME.

**ROM-BACKED CONFIGURATION:** Medium/default ordinary supply is 31 through 46,
increasing by one per level from 49 through 64. Hard supply is
35/36/37/38/39/41/42/43/44/45/46/47/48/50/51/52 respectively. Every level
uses maxima of 3 Tankers, 5 Flippers, 3 Pulsars, 3 Fuseballs, and 1 Spiker;
minimum/admission parameters are 1 Tanker, 0 Flippers, 1 Pulsar, 1 Fuseball,
and 1 Spiker. These parameters are not fixed whole-wave species totals.

The composition investigation was **PARTIALLY VERIFIED**: the requested
supply and species parameters are established, while fixed whole-wave
composition and every exceptional cargo/identity path were not established.
The implementation preserves the typed cargo selector, identity accounting,
species caps, aggregate admission, and existing safeguards without claiming
exact whole-wave ROM composition equivalence.

**SPIKER:** Levels 49-64 use ROM raw speed `$D0` and the existing C#
`1.5f` PROJECT TRANSLATION. They reuse the accepted continuous-growth,
Blaster-shot destruction interruption, surviving return/new-lane, and
lane-cycle policies. Level 43 remains unchanged; Levels 44-48 retain their
distinct `$D8 -> 1.5625f` translation.

**REPEATING SHAPES AND COLORS:** The complete recurring 16-shape tube and
Flipper cycle is reused, including the corresponding first-cycle definitions,
shape identities, lane/player setup, spawn lanes, pivot metadata, and
below-rim Flipper programs. Cycle-four presentation uses cyan tube, blue lane
highlight, green Flippers, magenta Pulsars, red Tankers, red score, cyan level
HUD, blue reserve lives, and yellow Eggs; Pulsars render white while pulsing.
These colors are Neal-supplied screenshot evidence / PROJECT TRANSLATION, not
ROM-backed palette evidence. Existing player/Blaster-shot and enemy-shot
colors are preserved.

**DEFERRED NON-BLOCKING FIDELITY FINE-TUNING:** Exhaustive level-by-level MAME
comparison has not yet been performed. Later detailed comparison may motivate
minor per-level configuration tuning. This does not invalidate current manual
acceptance and is not a current bug, regression, or blocker.

## Accepted production Levels 65-80

**QUALIFIED MANUAL ACCEPTANCE - PASS:** Neal play-tested Levels 65-80 and
accepted the combined milestone for overall playability and production
progression. At that milestone's closeout, Level 80 was terminal and Level 81+
was unsupported; the later Levels 81-99 closeout below advances that boundary.
The ordinary tube is invisible while model geometry, lane
topology, player movement, enemy paths, Spike data, shots, and special
vectors remain rendered or retained as applicable. The cycle-five presentation
uses the accepted first-cycle color-role translation. This acceptance does not
claim complete arcade timing fidelity.

**CONFIGURATION:** Medium/default supply is 35 through 50, increasing by one
per level; Hard supply is 39, 41, 42, 43, 44, 45, 46, 47, 48, 50, 51, 52,
53, 54, 55, and 56 respectively. Every level uses maxima of 3 Tankers,
5 Flippers, 3 Pulsars, 3 Fuseballs, and 1 Spiker. Minimum/admission values are
1 Tanker, 0 Flippers, 1 Pulsar, 1 Fuseball, and 1 Spiker. These values are
not fixed whole-wave species totals.

**COMPOSITION QUALIFICATION:** The implementation retains the existing typed
cargo and identity architecture, aggregate admission, and species caps. Exact
whole-wave composition and exceptional cargo equivalence remain partially
verified rather than claimed as fully arcade-equivalent.

**DEFERRED FLIPPER SPEED/TIMING FIDELITY:** Across Levels 65-80, Flipper flip
cadence remains a separate uncorrected fidelity concern. The former Pulsar
excessive-frequency concern is superseded by the accepted 2026-12-20
production timing correction documented below. The two mechanisms are not a
single unresolved timing translation.

## Accepted production Levels 81-99 — qualified final closeout (2026-12-08)

**QUALIFIED MANUAL ACCEPTANCE - PASS:** Neal manually tested Levels 81-99
after the enemy-admission and Blaster-presentation runtime corrections. The
reported runtime errors are gone, no regressions were observed, and gameplay
and progression are accepted with the explicit deferred fidelity qualifications
below. This advances the current production gameplay-level range to Levels
1-99. It does not claim that the entire project is feature-complete or
arcade-fidelity complete.

**LEVELS 81-96:** These levels use one shared late-range gameplay/configuration
family. Medium/default ordinary supply is 43 and the current Hard supply
translation is 48. Species minima/maxima and mixed fixed/variable composition
semantics are retained; they are not fixed whole-wave species totals. The
composition result remains **PARTIALLY VERIFIED - NON-BLOCKING**. Canonical
16-shape reuse is preserved, and ordinary tube wireframes are visible beginning
at Level 81. Current late-game speed/timing values remain provisional
PROJECT TRANSLATIONS, not arcade-fidelity acceptance.

**LEVELS 97-98:** Level 97 reuses Level 81 gameplay/configuration and canonical
shape semantics; Level 98 reuses Level 82. The repeated shape uses the
canonical first-cycle presentation owner while cycle palette and gameplay
identity remain separate.

**LEVEL 99 — PROJECT DECISION:** Displayed Level 99 remains fixed. Each wave
selects gameplay/configuration identity from Levels 81-96 and independently
selects one of the 16 canonical tubes. Repeats are allowed. Completing a wave
starts another displayed Level 99 wave; score, remaining Blasters/lives, and
normal Super Zapper reset/recharge behavior carry through normal setup. Normal
life exhaustion and Game Over remain in effect. There is no displayed or
implemented Level 100.

Neal's direct MAME evidence and accepted decision use the 81-96 Level 99
parameter pool. The historical ROM-derived 65-96 selector finding is retained
as conflicting ROM evidence; it is not relabeled as arcade-verified 81-96
behavior and does not override this accepted project decision.

**RUNTIME CORRECTIONS:** The enemy-admission correction extended the late-level
species/supply/cargo dispatch and added bounded production-path hatching,
Tanker, and cargo coverage after the first candidate tests had failed to
exercise ordinary Egg hatching adequately. The Blaster-presentation correction
uses the independently selected Level 99 canonical tube as presentation owner
for topology, projection, rails, and player rendering. Final manual testing
reports both former runtime blockers cleared.

**KNOWN DEFERRED LATE-GAME FLIPPER TIMING-FIDELITY WORK:** Flippers still flip
too slowly on Levels 81-99. The former Pulsar concern is superseded by the
accepted 2026-12-20 correction and is not part of this remaining qualification.

**UNRESOLVED POST-LEVEL-99 CORRECTION WORK:** Effective late-game Tanker
movement remains unverified: the configuration contains faster values, while
the production constructor path appeared to use development speed 1.75.
Physical-slot semantics remain unresolved between the candidate's aggregate
value of six and shared admission/cargo helpers using a seven-slot constant.
Cargo re-entry/factory reachability also needs bounded investigation: the
aggregate Fuseball factory appears to precede a Levels 65-80-specific factory,
with implications for accepted Levels 65-80 and the late range. These findings,
along with Flipper timing, are explicitly carried into a later post-Level-99
correction phase and are not resolved by overall manual acceptance.

See the final closeout and the linked investigation/correction reports under
`AI-Logs/Reports/2026-12-07-level81-99-*` for validation and evidence
provenance.

## Starting-level selection, global controls, and score presentation

**ROM-BACKED / ACCEPTED STARTING-LEVEL CATALOG:** ordinary Start presents the
28 ROM-defined choices and completion bonuses implemented in
`StartingLevelCatalog`: displayed Levels 1, 3, 5, 7, 9, 11, 13, 15, 17, 20, 22,
24, 26, 28, 31, 33, 36, 40, 44, 47, 49, 52, 56, 60, 63, 65, 73, and 81.
The catalog and bonus values are mechanically covered and were manually
accepted by Neal.

**PROJECT DECISION / ACCEPTED SELECTION PRESENTATION:** four complete
fixed-width choice columns are visible in the portrait viewport. Spinner
movement is clamped, the four-choice window scrolls one selection at a time,
and Fire confirms the highlighted level. The retained ten-second fixed-update
countdown is disabled and hidden by default; explicit enabled construction is
preserved only as a reactivation seam.

**PROJECT DECISION / ACCEPTED BONUS LIFECYCLE:** a selected-level bonus is
additive and available only for the selected starting level's first
successful completion. Completion points increase the score but do not award
score-threshold lives, do not retroactively award skipped thresholds, and
advance the threshold baseline. Death, Game Over, direct-level startup,
recording/playback, and diagnostic startup do not award the points.

**PROJECT DECISION / ACCEPTED GLOBAL CONTROL:** F5 toggles application-level
pause/resume and F6 requests the existing screenshot path throughout visible
attract, title, selection, gameplay, Game Over, and leaderboard phases. F9 and
F10 are retired. Paused state freezes simulation and presentation without
catch-up, while F6 remains available.

**PROJECT TRANSLATION / ACCEPTED HUD GEOMETRY:** the active gameplay score is
right-anchored using actual visible glyph bounds, so additional digits extend
leftward without moving the stable right edge. Production `ScoreSize`
multiplier is `0.75`; the `--ScoreSize` diagnostic remains supported from
`0.5` through `1.5` and an explicit value overrides production default.
This geometry affects only the active gameplay score.

**PROJECT TRANSLATION / ACCEPTED LEADERBOARD GEOMETRY:** leaderboard rows
derive a shared score right edge, shift the column rightward, preserve initials
separation, and display six-digit accepted scores correctly. Ranking,
qualification, score storage, and persistence formats are unchanged.

**DEVELOPMENT-ONLY / ACCEPTED DIAGNOSTIC:** `--StartingScore` accepts an initial
direct-game score from `0` through `999999`, composes with existing direct
diagnostic options, applies it once, and leaves omitted ordinary startup
unchanged.

**ACCEPTED SCORE BEHAVIOR:** live gameplay score arithmetic continues above
`999999` without rollover or clamp, and the active HUD renders the full decimal
score. The existing leaderboard maximum remains `999999`; larger scores are
not accepted by leaderboard qualification or persistence. Configurable
score-threshold bonus lives are documented separately below.

**NEAL MANUAL ACCEPTANCE - COMPLETE (2026-12-20):** Neal accepted all starting
levels, the exact bonuses, four-column presentation, disabled countdown, Fire
startup, one-time bonus behavior, then-global F9/F10 integration, the `0.75` score
scale, leaderboard right justification, six-digit display, live scores above
`999999`, and rejection of those scores by the leaderboard. No further manual
testing is required for this closeout.

## Bonus-life scoring, sound, and animation (manually accepted 2026-12-21)

**ARCADE-OBSERVED / ACCEPTED TIMING RELATIONSHIP:** a score-threshold bonus life
is available before the next simulation tick's death processing. This preserves
Neal's arcade observation that an earned life can prevent Game Over when the
Blaster is lost on the immediately following tick.

**PROJECT DECISION / ACCEPTED CONFIGURATION:** `--BonusLives` accepts exactly
`0`, `5000`, `10000`, `15000`, and `20000`, with `20000` as the normal production
default. `0` means no score-based bonus lives. All five configurations remain
leaderboard-eligible; these supported values are project-selected policy rather
than literal ROM behavior.

**PROJECT TRANSLATION / ACCEPTED LIFE AWARD:** one ordinary score addition
synchronously processes every newly crossed threshold, including exact
threshold equality and multiple thresholds crossed by one event, and immediately
updates the logical player-life count. Starting-level completion bonus points
are excluded: they award no threshold lives, do not apply skipped thresholds
retroactively, and establish the next threshold strictly above the resulting
score.

**PROJECT DECISION / ACCEPTED COMPLETION LIFE:** after a selected starting level
above Level 1 completes successfully, its exit awards one separate life once
after the Blaster leaves the tube. Selected Level 1 awards none. The reward is
independent of score thresholds, remains available with `--BonusLives 0`, and
is not duplicated by death, transition, re-entry, pause, or rendering.

**DEVELOPMENT-ONLY / ACCEPTED STARTING SCORE:** `--StartingScore` seeds the score
without retroactive life awards. Later normal score additions award only newly
crossed thresholds. The existing HUD presentation displays up to 25 reserve-life
symbols, while the underlying logical count retains every earned life.

**PROJECT TRANSLATION / ACCEPTED LEADERBOARD AND RECORDING:** the established
cyan centered leaderboard footer is configuration-driven: `NO BONUS LIVES` for
`0`, otherwise `BONUS EVERY 5000`, `BONUS EVERY 10000`, `BONUS EVERY 15000`, or
`BONUS EVERY 20000`. Its size, placement, rows, score alignment, ranking,
persistence, and qualification behavior remain unchanged. New recordings store
the effective interval. Legacy recordings lacking the metadata load with bonus
lives disabled; accepted attract demonstrations remain isolated on that
legacy-compatible path.

**ROM-BACKED / PROJECT TRANSLATION / ACCEPTED AUDIO:** each qualifying
ordinary-threshold award event plays one deterministic managed-POKEY
`BonusLife` sound, even if that event awards multiple lives. The separate
starting-level completion life plays the sound once. The accepted ROM-informed
register program, PCM output, duration, and gain are the production source;
there is no runtime dependency on `sfx/bonus.wav`.

**ARCADE-OBSERVED / PROJECT TRANSLATION — ACCEPTED TUBE PRESENTATION:** ordinary
threshold awards run a deterministic 68-tick, seven-color, per-lane tube
program with approximately two-tick states. Geometry and gameplay remain
unchanged, player-lane highlighting is preserved, Super Zapper flashing has
temporary precedence, and the normal palette returns at expiry. The special
completion life does not start the animation.

**NEAL MANUAL ACCEPTANCE — PASS (2026-12-21):** Neal confirmed the scoring
correction, special completion life, synthesized sound, tube-color animation,
continuous gameplay, expected behavior, and absence of new bugs or regressions.

**DEFERRED / POKEY AUDIO FIDELITY:** bonus life uses the accepted bounded
managed-POKEY implementation. Further Pulsar synthesis fidelity remains deferred;
normal production Pulsar playback is the separately accepted MAME recording
documented below.

## MAME Pulsar recording and Blaster lane-change tick (manually accepted 2026-12-21)

**PROJECT DECISION / ACCEPTED PRODUCTION PULSAR AUDIO:** normal Pulsar playback
uses `sfx/MAME-Pulse.wav`. A legitimate safe-phase start event with at least
one Pulsar plays one shared, one-shot recording. It has no loop, rate change,
time stretch, resynthesis, or automatic restart after natural completion.
Destructive-phase entry, final-Pulsar disappearance, death, exit, wave
replacement, and Game Over preserve the mandatory cancellation behavior.

**PROJECT TRANSLATION / ACCEPTED MP3-IN-WAV LOADING:** the protected MAME file is
a RIFF/WAVE container carrying MP3-compressed audio. The loader extracts its
encoded data chunk for Raylib MP3 decoding while ordinary PCM WAV assets keep
the normal Raylib decoder. The source recording is not converted or modified.

**PROJECT TRANSLATION / ACCEPTED BLASTER TICK:** `tick.wav` plays once for each
actual player-controlled lane transition. This includes sustained keyboard or
spinner/controller movement, multiple crossings, closed-tube wrapping, exit,
approach, and visible recorded-input playback. Blocked open-tube movement,
same-lane input, initial/automatic placement, reconstruction positioning, and
internal normalization produce no event. A bounded four-voice pool handles
rapid input without dropping logical lane-transition events or allowing
unbounded overlap.

**ACCEPTED PRESERVATION / DEVELOPMENT-ONLY:** the ROM-informed bonus-life
program remains unchanged. Managed POKEY Pulsar synthesis and the
`--modulation` and `--sound-duration` diagnostics remain available for future
development, but they do not affect the normal MAME recording. The Pulsar
oscillator, phase timing, movement, collision, supply, scoring, and lifecycle
remain independent of audio playback.

**VALIDATION:** focused audio/movement validation passed 66 tests. The broader
affected selection, which includes those focused tests, passed 322 tests with
zero failures or skips. The fresh non-incremental Release build passed with
zero warnings and errors, and `git diff --check` passed.

**NEAL MANUAL ACCEPTANCE — PASS (2026-12-21):** Neal confirmed the recording
plays correctly, lane-change ticks work, gameplay behaves as expected, and no
new bugs or regressions were observed. The known non-zero ending segment of the
recording was not a closeout blocker.

## Production Pulsar timing correction (manually accepted 2026-12-20)

**ROM-BACKED:** production Pulsar state is a signed accumulator initialized at
`$FF`/`-1`; the direction reverses at positive `$0F` and negative `$C1`; the
active sign controls the destructive phase. ROM pulse beats are `$04` for
Levels 1-48, `$06` for Levels 49-64, and `$08` for Levels 65-99.

**PROJECT TRANSLATION:** Levels 33-99 use one centralized fixed-point
oscillator. Levels 33-48 select `$04`, Levels 49-64 select `$06`, and Levels
65-99 select `$08`. The nominal 27.34375 Hz ROM state-update cadence is
translated as 175/384 ROM passes per deterministic 60 Hz C# update, retaining
the remainder so cadence does not drift. Destructive state is derived from the
signed oscillator rather than an independent 39-update countdown.

| levels | nominal cycle | nominal destructive | nominal safe | destructive duty |
|---|---:|---:|---:|---:|
| 33-48 | 1462.857 ms | 256.000 ms | 1206.857 ms | 17.5% |
| 49-64 | 1024.000 ms | 182.857 ms | 841.143 ms | 17.9% |
| 65-99 | 731.429 ms | 109.714 ms | 621.714 ms | 15.0% |

**PROJECT DECISION / PRESERVED ACCEPTED BEHAVIOR:** Levels 17-32 retain the
configured 120-update cycle, 16-update destructive phase, and 104-update safe
phase. Diagnostic Level 200 retains its 120/16 configuration and existing
audio, override, synchronization, and death/reconstruction behavior. Pulsar
counts, movement, collision, damage, admission, cargo, reconstruction, and Super
Zapper interaction are unchanged. The accepted audio relationship is documented
in the separate MAME recording and lane-tick closeout above.

**MANUALLY ACCEPTED:** Neal reports significantly improved timing, playable
higher levels, and removal of the prior Level 65+ excessive difficulty. The
correction is accepted for production Levels 33-99.

**UNMEASURED:** the elapsed conversion is a nominal ROM-derived project
translation, not direct MAME or arcade measurement. Exact elapsed-time
equivalence remains unknown, and the original arcade's higher-level difficulty
limits reliable subjective timing comparison.

**VALIDATION:** 27 new correction tests, 446 existing Pulsar/lifecycle tests,
and 64 affected production-level tests passed (537 total, 0 failed). A fresh
non-incremental Release build passed with 0 warnings and 0 errors, and
`git diff --check` passed.

## Gameplay observation controls (manually accepted 2026-12-26)

**PROJECT DECISION / DEVELOPMENT AND DIAGNOSTIC SPEED CONTROL:** Up Arrow
increases presentation speed by one percentage point and Down Arrow decreases
it by one percentage point. The first response is immediate; holding a key
repeats after 400 ms and then every 80 ms. Speed remains between 25% and 400%.
Normal gameplay, visible adaptive Test Player gameplay, and recorded playback
share this control.

**PROJECT TRANSLATION / FIXED-STEP SEMANTICS:** speed adjustment changes only
real-time presentation pacing. It does not alter the deterministic fixed-step
simulation, enemy behavior, adaptive policy decisions, RNG consumption, or
recording/playback outcomes.

**ACCEPTED DIAGNOSTIC PRESENTATION:** the far-left development diagnostic area
renders `Lives: N` above `Speed: N%` using the shared vector font, including
lowercase text, colon, and percent. The lives label follows actual active-game
state through death, bonus-life awards, and configured starting lives. It does
not replace or change the existing in-game lives presentation.

**PROJECT DECISION / PAUSED LIVE STEPPING:** F5 now pauses normal live gameplay and
visible adaptive Test Player gameplay. Right Arrow while paused runs exactly
one ordinary simulation tick and keeps pause latched; holding Right repeats one
tick per repeat event. Paused live Right input is excluded from normal Blaster
movement. Adaptive stepping uses the normal controller decision path.

**ACCEPTED RECORDED PLAYBACK PRESERVATION:** paused forward stepping, grouped
forward navigation, reverse stepping, Shift+Left five-frame reverse
navigation, completion, and reconstruction remain unchanged. Live reverse
stepping is intentionally deferred and is not implied by these controls.

**MANUAL ACCEPTANCE: PASSED BY NEAL (2026-12-26).** No further manual test is
required for this accepted milestone.

## Accepted project diagnostics: Game Time and Level Time (2026-12-30)

**PROJECT FUNCTIONALITY / MANUALLY ACCEPTED:** Neal accepted both deterministic
timers and authorized combined closeout. They are C# project functionality,
not claims about original arcade gameplay presentation or behavior.

- **GAME TIME:** `GAME TIME: HH:MM:SS`, entirely green, uses completed seconds
  from the 60 Hz fixed-step simulation. It begins at zero for a new game,
  continues across levels, deaths, reconstruction, exits, and approaches,
  stops at Game Over, and resets for a new game.
- **LEVEL TIME:** `LEVEL TIME: HH:MM:SS`, entirely blue, starts at zero when a
  level begins and continues through ordinary play, death, reconstruction,
  exit delay, and Blaster exit movement. The `CompleteSuccessfulExit` update
  is included, then the value remains frozen through approach. The
  `UpdateLevelApproach` transition to `Playing` resets it for the next level.
- Hours do not wrap at 24. Pause advances neither timer. `--speed` changes only
  how quickly simulation updates execute in real time, not their represented
  duration.
- Both labels start at the same far-left diagnostic X. Both values start at
  one shared measured column using `VectorFont.GetCursorAdvance`; Level Time
  appears immediately below Game Time, and Speed follows below. Existing
  vector styling is preserved and the main Atari gameplay HUD is unchanged.

The historical implementation validation is preserved in the paired
2026-12-30 reports. The Game Time full-suite run timed out after 911 passing
tests in an unrelated adaptive telemetry test and is not classified as a
completed full-suite PASS. Neal's manual acceptance closed both timer
milestones.

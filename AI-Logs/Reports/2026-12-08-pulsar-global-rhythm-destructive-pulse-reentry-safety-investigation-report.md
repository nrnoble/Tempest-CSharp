# Pulsar Global Rhythm, Destructive-Pulse Synchronization, and Post-Death Re-Entry Safety Investigation

Date: 2026-12-08
Task class: READ-ONLY investigation
Result: FINDINGS ESTABLISHED; later correction authorization required

## Executive result

Current C# has one shared `PulsePhase` and one shared `Pulsing` flag, and
that global synchronization should be preserved. It does not implement the
Neal-observed Level 17-32 rule that every lane flip is followed by a shared
pulse. The lane-flip state machines decide independently; the pulse clock has
no flip/completion input.

The source trace does **not** support the premise that current C# explicitly
creates visible harmless pulse events in alternating order. `Pulsing` is the
single boolean used by both Pulsar rendering eligibility and
`Pulsar.CheckPlayerCollision`; therefore every C# phase with `Pulsing == true`
is destructive in each eligible climbing/descending Pulsar lane. The
`pulsePhase % 90` expression changes glyph amplitude only. It does not gate
destruction. `PulsePhase % 8` changes lane-overlay color during a pulse; it
does not gate destruction.

The exact observed "every other" result is therefore not mechanically
established by the current source. The precise source defects established are:

1. Pulse timing is decoupled from lane flips.
2. The 181-call reset/strict `71-109` window is a literal implementation
   translation, not established as a Level 17-32 arcade pulse cadence.
3. Phase reset and timing freeze can place re-entry at the same or adjacent
   hazardous state without a C# safety grace mechanism.
4. The ROM/local disassembly is not sufficient here to prove a post-death
   safety mechanism or an exact Level 17-32 pulse-window width.

No production source, test, Level 200 configuration, rendering, player death,
or durable document was changed.

## Starting repository state

- Branch: `master`; upstream: `origin/master`.
- HEAD at investigation start: `f9ed24d`.
- The worktree already contained tracked modifications and untracked files
  listed in the Level 200 post-death correction report and was preserved.
- Required substantive prompt saved at
  `AI-Logs/Prompts/2026-12-08-pulsar-global-rhythm-destructive-pulse-reentry-safety-investigation-prompt.md`.
- No staging, commit, push, interactive-game launch, MAME launch, protected
  screenshot/video/recording inspection, or private-scratchpad access occurred.

## Evidence and freshness

Current source was treated as the implementation authority for C# behavior.
The local ROM-derived disassembly was used only for ROM-backed interpretation.
Historical sources were re-evaluated rather than copied forward:

- `AI-Logs/Reports/2026-12-08-level200-pulsar-only-death-reconstruction-correction-report.md`
  remains current for the 25-Pulsar/MaximumPulsars=3 identity correction.
- `AI-Logs/Reports/2026-10-30-pulsar-implementation-report.md` is historical
  provenance. Its 181-call oscillator, phase-window, modulo-amplitude, and
  death-freeze claims were rechecked against current source and remain
  implementation translations, not arcade facts.
- The ROM evidence was rechecked at its local disassembly locations; no raw
  ROM copy was opened, hashed, or modified.

## Neal's exact arcade observations

The following are direct Neal-supplied ARCADE-OBSERVED requirements:

- All active Pulsars share one global rhythm.
- A Level 17-32 lane flip is followed by one shared synchronized pulse.
- Every applicable visible Level 200 pulse is destructive.
- No extra harmless pulse or additional pulse occurs between flip-associated
  pulses.
- MAME does not place the returning Blaster in an unavoidable immediate
  Pulsar death scenario.

Neal's exact visual observations do not establish hidden ROM counters, exact
pulse-width update counts, or a hidden re-entry grace mechanism.

## Current Level 200 baseline

Level 200 is a development-only diagnostic that reuses Level 17:

- Effective presentation and gameplay parameter level: 17.
- 25 Pulsar identities.
- `MaximumPulsars = 3`.
- One Pulsar-only production ledger and no Tanker/cargo/other species.
- `PulseAccumulatorStep = 1`.
- `PulsarLaneFlipIntervalTicks = 50`.
- Direct startup through `--start-level 200`.

The Level 200 lane-flip interval is therefore C# 50 ticks plus its 18-tick
lane pause or 14-tick rim pause state, not the ROM-backed pulse relationship
established by the prompt.

## C# global pulse findings

`AdvancePulseClock` increments `pulsePhase` once per active-play fixed update
by `PulseAccumulatorStep`, resets to 0 whenever the value exceeds 180, and
sets `Pulsing = pulsePhase > 70 && pulsePhase < 110`.

Consequences:

- The oscillator is shared and independent of individual Pulsars.
- The default cycle is 181 calls: a reset occurs after phase 180.
- No Pulsar can own or offset a phase.
- Adding a Pulsar or hatching/re-entering a Pulsar does not reset the clock.
- The strict window is phases 71-109.
- No ROM Level 17-32 evidence establishes 71/109 or 181 as arcade boundaries.

The 181-call reset is the historical implementation's literal behavior:
phases 1-180 are normal, and phase 181 resets to 0. It is not a 180-update
cycle.

### Visual and destructive use

The destructive predicate is:

`Pulsing && inPulseRegion && State is Climbing or Descending`.

The visual renderer uses the same `Pulsing` flag for:

- Pulsar glyph white coloring.
- Lane radial overlays.
- Near-rim connection suppression.

Thus visible glyph/pulsing-lane presentation and destructive C# lane
predicate cannot diverge merely because of the 181/reset or `% 90` logic.
The only additional C# gates are lane, height, and vertical state.

The `% 90` expression computes glyph amplitude, and the `% 8` expression
chooses alternating overlay color. Neither expression changes destruction.
The historical claim that they create alternate destructive and harmless
pulses is not supported by current source.

## Why the every-other-pulse defect is not established

Current C#:

- enters `Pulsing` for one continuous phase segment, 71-109;
- leaves `Pulsing` for the remaining 142 phase positions/reset positions;
- has no second window in a normal 181-call cycle;
- does not test every-other pulse in the source trace;
- does not hide a destructive window from rendering or render a visible
  window with a false collision bit.

Therefore the report does not claim that C# currently has an invisible
destructive pulse or a visible harmless pulse. The only confirmed mismatch
is that C# has the wrong global timing relationship and may present or
perceive pulses differently than the arcade. A later instrumented
flip/pulse timeline is required to map the user's observed every-other
result to lane/phase state.

Most likely C# presentation confusion is that `PulsePhase % 8` and
`PulsePhase % 90` make the active pulse visually vary continuously in
color/amplitude within one pulse window, while an independent Pulsar state
can make a particular Blaster lane collision eligible or ineligible. These
are not alternate destructive pulse events in the current collision
predicate.

## Pulse semantics table

| Mechanism | ROM Level 17-32 | Current C# Level 200 | Match/conflict | Evidence/confidence |
|---|---|---|---|---|
| Global/shared clock | $0148/pulsing and $0147 pulse_beat are shared global variables; ROM disassembly updates once after enemy movement | One `TempestGame.pulsePhase` and one `Pulsing` flag | Shared concept matches; numeric cadence differs/unresolved | ROM-BACKED global storage; C# source exact; ROM width HIGH/MEDIUM, C# cadence no arcade equivalence |
| Pulse wrap/reset | Signed/triangular or bounce behavior controlled by $0147 and reversal around $0f/$c1; exact 17-32 bounds need bounded emulator-style verification | Resets after 180 to 0; strict cycle of 181 calls | Conflict candidate | ROM-BACKED mechanism, exact 17-32 mapping MEDIUM/UNRESOLVED |
| Visual pulse start/end | $0148/pulsing and enemy draw code consume the shared pulse state | `Pulsing = phase > 70 && phase < 110` | Unproven and likely translation mismatch | Historical PROJECT TRANSLATION; LOW arcade confidence |
| Destructive pulse start/end | $9ce4 checks pulsing and same lane/height/player conditions | Same C# `Pulsing` flag used in `CheckPlayerCollision` | Coherence is clear; shared-width mapping unknown | ROM-BACKED collision concept; PROJECT TRANSLATION width |
| Pulse amplitude | Pulsar draw consumes pulse-derived values in the local disassembly | `Abs((phase % 90) - 45) / 4`, capped at 12 | Direct legacy translation, arcade equivalence unknown | REFERENCE-DERIVED/PROJECT TRANSLATION |
| Lane flip cadence | $9568 table: Level 17 raw flip rate $28; later Level 18+ mixed $14/$28 values | Fixed 50 ticks in Level 200 before adjacent lane pause/resume | Not established as shared flip→pulse cadence | ROM-BACKED raw table; C# Lane 200 baseline PROJECT DECISION |
| Flip→pulse relationship | Prompt states Neal-observed every flip is followed by one shared pulse for Levels 17-32 | Independent 50-tick Pulsar timers and independent random decisions | Conflict; C# does not couple events | ARCADE-OBSERVED requirement; C# exact conflict |
| Synchronization across Pulsars | Active Pulsars share global pulse state | One shared flag visible to every Pulsar | Match | ARCADE-OBSERVED; C# exact |
| Newly admitted Pulsars | ROM needs direct state admission/update verification | New Pulsars do not alter or reset `PulsePhase` | Likely match for rhythm only | INFERENCE; population/admission MEDIUM |

## ROM Level 17-32 flip/pulse relationship

The ROM table establishes Level 17 raw `PulsarFlipRateRaw = 0x28`, pulse
accumulator raw $04, and the same $04 pulse beat is selected for the Level
17-32 family in project wave files. The disassembly's global $0148/$0147
system is post-enemy-movement and is shared, while lane motion is per enemy.

For Level 17-32, the exact flip interval, completed-flip-to-pulse delay,
single-pulse-per-flip event boundary, and all-Pulsar flip synchronization are
not fully established by this bounded trace. No disassembly consumer proves
that every completed lane flip generates exactly one global pulse. The
Neal-observed requirement therefore remains ARCADE-OBSERVED and is stronger
than the local C# implementation but is not claimed to be a complete ROM
disassembly proof.

The C# 50-tick timer is used for both climbing and descending decisions and
is independent of the global pulse clock. It increments once per Pulsar update,
starts a lane pause or rim pause, and only changes EdgeIndex after the pause
expires. It has no pulse generation call.

## Later 16-level timing families

The ROM/disassembly and project constants show later blocks have distinct
timing inputs:

- Levels 17-32 use pulse beat $04 and mixed flip-rate rows.
- Level 31 uses a family-distinct pulse beat $06.
- Levels 33+ use pulse beat $06 then $04 plus mixed flip-rate values.
- Levels 65-80 and 81-99 use pulse accumulator step $08 and even/odd
  lane-flip intervals of 20/10 in C#.

These families must remain separately configurable. The known deferred Level
81-99 timing issue is compatible with this distinction and is not flattened
into the Level 17-32 model.

## Consecutive C# pulse timeline

| Pulse/window sample | Global phase/range | Visual pulse | Destructive | Flip relationship | Notes |
|---|---:|---|---|---|---|
| 71 start | 71 | true | true for eligible Climbing/Descending Pulsar lane | none | Phase 71 starts the only window in the 181-call cycle |
| 90 middle | 90 | true | true for eligible lane | none | `phase % 90 = 0`, amplitude 11.25 |
| 109 end | 109 | true | true for eligible lane | none | Final strict-window phase |
| 110 off | 110 | false | false | none | Window ends; glyph/lanes return normal |
| 180 off | 180 | false | false | none | 181st update will reset first; no second pulse |
| 181 reset | 0 | false | false | none | Reset does not represent a pulse |
| Next 71 | 71 | true | true for eligible lane | none | 181 updates after prior phase 71, if uninterrupted |

At no row does C# `Pulsing == true` fail to imply the destructive predicate.
At no row does C# have an invisible destructive state. Individual lane
eligibility can make a player unaffected by a pulse, but that is part of lane
and movement-state collision semantics, not alternate destructive pulse state.

## ROM post-death findings

The disassembly initializes `pulsing` to $ff and updates $0148/$0147 during
the enemy/game-loop pulse code after enemy movement. The disassembly contains
no clearly bounded player-death reset of `pulsing` in the inspected code.
It also contains no local proof that a lane excludes the returning player or
that a separate post-death collision gate exists.

The pulse variable is shared, so the ROM path appears to avoid per-Pulsar
phase reset by architecture. Whether it continues, freezes, resets, or is
masked during the complete player-death lifecycle requires bounded ROM state
execution; this investigation did not establish that state transition.
Accordingly:

- `pulse clock continues during death`: UNKNOWN
- `pulse clock freezes during death`: UNKNOWN
- `pulse clock resets during death`: not established
- `Pulsars destroy only through shared pulse state`: ROM-BACKED for same
  lane collision; exact post-death gate UNKNOWN
- `lane exclusion at re-entry`: UNKNOWN
- `temporary vulnerability gate`: UNKNOWN
- `pulse damage suppression during re-entry`: UNKNOWN

No claim is made that Incitti's or the C# historical freeze is ROM-backed.

## Current C# post-death ordering

| Stage | ROM behavior | Current C# behavior | Match/conflict | Confidence |
|---|---|---|---|---|
| Death begins | $013b pieces_death or $80/$81 state encodes death path | `KillPlayer` sets 60 ticks and `PlayerDying`; shots clear | Narrow C# death entry matches some source categories only | MEDIUM |
| Pulse clock during death | Unknown in bounded disassembly trace | Freezes completely: no `AdvancePulseClock` call | Conflict only if ROM advances/freezes differently; unknown | C# exact/HIGH; ROM UNKNOWN |
| Pulsar state during death | Active enemy death-state behavior not bounded here | Active entities are retained while 60 ticks are presented; no Pulsar updates | Conflict candidate | C# exact/HIGH; ROM UNKNOWN |
| Reconstruction | ROM identity/re-entry behavior not established here | Clears runtime actors, rebuilds unresolved ledger entries, creates fresh Eggs | Level 200 identity correction remains Pulsar-only | C# exact/HIGH |
| Admission resumes | Unknown exact ROM enemy-entry gate | Normal Egg release/admission resumes as `Playing` | Conflict candidate | C# exact/HIGH; ROM UNKNOWN |
| Blaster becomes visible | ROM presentation/death sequencing unknown | ResetPlayerPosition is called at the final death tick and state becomes Playing | C# exact/HIGH; ROM UNKNOWN |
| Player control returns | Unknown exact restoration update | Controls use same `Playing` update immediately; no dedicated grace | C# exact/HIGH; ROM UNKNOWN |
| Vulnerability returns | Unknown exact ROM invulnerability gate | Ordinary collision checks begin on the next active update unless `invincible` | C# exact/HIGH; ROM UNKNOWN |
| Pulse collision resumes | Unknown whether damage is suppressed independently | Same phase and `Pulsing` flag resume immediately; no pulse suppression | C# exact/HIGH; ROM UNKNOWN |

## No-win-state analysis

The current C# re-entry can be hazardous at a destroyed/re-entered lane:

- If the Blaster re-enters in a lane occupied by a Climbing/Descending Pulsar
  and the same next active update is inside `Pulsing`, `PulsingLane` collision
  can start death immediately.
- Immediate left/right adjacent lanes do not kill through lane-wide pulse
  collision unless a Pulsar shares the Blaster lane. The adjacent lane can
  remain a meaningful escape route.
- Farther lanes are not direct same-update threats unless the player moves
  through several lanes or the enemy has a rim/flipping kill relation.
- With 1-3 Pulsars, the three-active-actor cap makes same-lane overlap
  possible but not guaranteed.
- If one or more Pulsars are in Flipping, LanePause, RimPause, or Terminal,
  lane collision may be suppressed even while the lane is globally pulsating.
- The 60-tick freeze preserves `PulsePhase`, `Pulsing`, and pulse amplitude
  throughout death. Re-entry immediately resumes at the frozen phase.
- Admission can produce an Egg/Pulsar in the Blaster lane after
  reconstruction, but the first phase of the next active tick, not merely
  the death interval, determines whether it is eligible for pulse collision.

This is a real C# risk description, not a claim that it is a no-win ROM
state. It becomes potentially unavoidable only if an arriving Pulsar occupies
the same lane, remains in Climbing/Descending, and the phase is already
Pulsing. A lane-flip or player movement opportunity can avoid an existing
separate rim kill, but the bounded prompt's safety invariant requires a
meaningful opportunity at/after re-entry.

Several representative risk combinations should be tested later:

- Death phases 70,71,109,110 and 180.
- Vulnerability phases 70,71,109,110 and 180.
- Blaster lane, left adjacent, right adjacent, and random farther lanes.
- One, two, and three Pulsars.
- Climbing, descending, flipping, lane-pause, and rim-pause states.
- Repeated death/re-entry cycles.

## Safety mechanism and candidates

No local ROM evidence establishes an exact arcade re-entry safety mechanism.
The safe implementation recommendation is therefore a bounded PROJECT
TRANSLATION, not a ROM-backed mechanism.

Ranked candidates:

1. **Short post-re-entry collision grace** — A fixed 10-20 update collision
   gate for ordinary Pulsar lane pulse and rim collisions after re-entry.
   Preserves the global rhythm, population, identity, and Pulsar strength.
   It does not suppress active gameplay or reset Pulsars. It is narrow,
   deterministic, and testable.
2. **Short post-re-entry admission gate** — Prevent Pulsar Egg/actor admission
   for a bounded window after re-entry. Preserves ordinary active Pulsars and
   rhythm but has weaker safety for already active same-lane Pulsars.
3. **Returning-Blaster lane exclusion** — Exclude the initial player lane and
   adjacent lanes for immediate Pulsar admission. Preserves rhythm and avoids
   the clearest state but introduces lane-selection policy not established
   by ROM evidence and does not protect against already active Pulsars.
4. **Pulse-phase continuation instead of freeze** — Advance the shared clock
   during death. It changes no phase reset or population but is only justified
   if ROM evidence establishes it. It is not supported by current C# or local
   ROM observations here and is less narrow than a collision grace.

The recommended first correction is candidate 1, as a short
`PulsarReentryCollisionGraceTicks` consumed only in the same Pulsar
collision path. It must not create invulnerability against Flippers, enemy
bullets, or Spikes unless separate evidence requires it.

## Implementation recommendation

### Pulse-synchronization correction

The smallest likely C# layer is a shared pulse-synchronization policy owned by
`TempestGame`, with lane-flip completion/pulse association supplied
semantically by level configuration and no per-Pulsar clock.

Before implementation, establish the Level 17-32 pulse beat and flip cadence
in direct ROM execution or another stronger accepted arcade/ROM observation.
Do not merely change `Pulsing`, `% 90`, or `% 8`. Those expressions are
presentation/amplitude and not the lane-flip relationship.

Both the pulse window and destructive state should come from one shared pulse
state. The correction should remain separate from Pulsar movement state,
except that rim/pause lanes retain their own collision rules.

This and the re-entry correction should be implemented separately and manually
validated separately:

- Pulse correction: flip→shared pulse cadence and destructive coherence.
- Re-entry correction: meaningful post-re-entry opportunity.

### Re-entry-safety correction

The smallest likely C# layer is the existing `CheckPulsarsAgainstPlayer`
collision gate. If a later correction is authorized, add a narrow re-entry
grace state/timer and require that timer to expire before Pulsar collision
starts. Keep pulse rendering, pulse rhythm, population, lane flips, and pulse
hazard unchanged during the grace.

## Future deterministic test recommendations

Add tests only after separate manual acceptance/authorization:

- All active Pulsars remain on one shared phase and no per-Pulsar reset occurs.
- Level 200 level-17 family completes a lane flip and produces exactly one
  shared pulse; no extra pulse exists between expected pulses.
- Every C# visible pulse window is destructive for each eligible lane Pulsar.
- No destructive state exists outside the corresponding visible pulse state.
- The oscillator remains coherent across hundreds of fixed updates.
- Player death at phases 70,71,109,110 and 180, repeated twice, gives a
  bounded opportunity before Pulsar collision resumes.
- Re-entry in the same lane, adjacent left/right lanes, and farther lanes
  remains mechanically characterized.
- 1/2/3 Pulsar populations and Climbing/Descending/Flipping states do not
  create an unavoidable immediate death.
- 25 Level 200 identities remain Pulsars and the active maximum stays 3.
- Later 16-level pulse accumulator/flip cadence configurations remain
  independently covered.

## Evidence classifications and confidence

- **ARCADE-OBSERVED:** all active Pulsars share a rhythm; Level 17-32
  flip→pulse requirement; every applicable pulse is destructive; MAME avoids
  unavoidable re-entry death.
- **ROM-BACKED:** global $0148/pulsing and $0147/pulse_beat variables;
  pulse update after enemy movement; Pulsar collision uses pulsing state.
- **PROJECT TRANSLATION:** C# 71-109 window, 181-call reset,
  181-call historical freeze, phase `% 90` amplitude, and phase `% 8`
  presentation are not arcade facts.
- **INFERENCE:** admission joins the existing shared phase without resetting
  it, based on current C#; new ROM admission behavior remains incomplete.
- **UNKNOWN:** exact ROM Level 17-32 pulse width and flip-to-pulse delay;
  ROM pulse/death freeze/reset behavior; exact arcade re-entry gate.

Overall confidence:

- Global C# synchronization: HIGH.
- C# visible/destructive shared flag coherence: HIGH.
- C# not connected to lane-flip completion: HIGH.
- C# exact 181-cycle arcade equivalence: LOW.
- ROM exact Level 17-32 cadence: MEDIUM/UNRESOLVED.
- ROM exact re-entry safety mechanism: LOW/UNKNOWN.
- Recommended collision-grace translation: MEDIUM as a later bounded candidate,
  not as a current arcade behavior claim.

## Required no changes confirmation

No production source, tests, Level 200 behavior, Pulsar behavior, player
death/re-entry behavior, renderer, or durable accepted documentation changed.
No test was run and no interactive game was launched because this task was
read-only.

## Final Git/worktree state

Final state retained all pre-existing tracked/untracked work. The only new
repository file for this task is the paired prompt below the report work;
the required report is also created. No staging, commit, push, or protected
asset modification occurred.

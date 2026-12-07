# Tempest Levels 65-80 ROM Configuration, Speed, and Invisible-Tube Investigation

Date: 2026-12-07

## Executive result

**ROM configuration and timing fields requested: ESTABLISHED.** The local
disassembly directly covers effective parameter levels `$41-$50` (displayed
Levels 65-80). Medium/default supply, Hard supply, five species' minimum and
maximum parameters, Flipper/Tanker/Fuseball/Spiker movement speed inputs,
Pulsar movement split and pulse/flip timing, enemy-shot speed, shot holdoff,
and the aggregate admission parameter are decoded below.

The core speed changes at Level 65 are significant and ROM-backed:

- Flipper/Tanker speed input changes from Level 64 raw `$79` (cracked
  `$FBD8`, magnitude 4.21875) to Level 65 raw `$60` (cracked `$FB00`,
  magnitude 5.0), then alternates with raw `$41` (cracked `$FA08`, magnitude
  5.96875) on even Levels 66, 68, ... 80.
- Fuseball/Fuzzball speed is derived as twice the Flipper speed.
- Enemy/Tanker projectile speed is derived from the Flipper byte plus `$C0`;
  it remains exactly 2.0 ROM along-units/update faster than the Tanker in
  Medium/default. The raw ROM relation supports Neal's supplied requirement
  that Tanker shots always outrun their Tanker.
- Spiker speed stays raw `$D0` / cracked `$FE80`, with the existing C#
  **PROJECT TRANSLATION** of `1.5f`.
- Pulsar fixed/retreat speed remains `$FEA0` / `1.375`; its other movement
  leg follows Flipper speed, and the threshold changes from `$A0` to `$C0`.
- Pulsar pulse accumulator step changes `$06` to `$08`; its separate
  lane-flip interval alternates between 10 and 20 ticks, beginning at 10 on
  Level 65.
- Enemy shot holdoff drops from 20 to 10 ticks at Level 65. The normal
  enemy-shot slot index increases from 2 to 3 (three to four simultaneous
  slots).

**Implementation readiness: READY AFTER NEAL DECISIONS.** No requested ROM
configuration value remains unknown. Host translations for Levels 65-80 are
not yet established; the same raw `$60` has a distinct existing C# practical
translation at Level 31, so raw bytes must not be copied directly into host
speed values without an explicit decision. Neal should also confirm the
visible transient lane/Zapper vectors and the practical pulsar timing
translation. These are bounded decisions, not a reason to split the 16-level
milestone. This is not implementation authorization or arcade acceptance.

## Scope and exclusions

- Investigation only: Levels 65-80 configuration, movement/timing, requested
  shot-speed relationship, supplied invisible-tube/color observations, and
  the rendering-only implementation strategy.
- Levels 1-64 were treated as accepted frozen behavior; Level 81+ was not
  investigated.
- Did not edit production code, tests, level configuration, rendering,
  accepted durable behavior documentation, README, or build configuration.
- Did not investigate whole-wave composition, cargo probabilities or
  lifecycle, new enemy strategies, movement programs, scoring, Super Zapper
  mechanics, audio, geometry, projection, or HUD placement.
- Did not launch Tempest or MAME. No internet or raw ROM copy was used.
- Inspected only Neal's four expressly authorized Level 65 MAME screenshots.
  No other visual asset, screenshot, recording, or video was inspected.
- No build or test was required for this read-only ROM/architecture
  investigation.

## Starting state, authority, and freshness

- Repository: `C:\Users\nrnob\source\repos\Tempest`
- Branch: `master`; HEAD: `b2bed7e81c20a9ffbf1c5dd983a50e966fca5b14`;
  upstream: `origin/master`; starting branch was even with upstream.
- Starting index was clean. Pre-existing unrelated state was preserved:
  modified `.gitignore`; untracked `.cursor/`; the
  `2026-12-04-workspace-normalization` prompt and two reports; and
  `tests/Tempest.Game.Tests/TestResults/` XML/dump diagnostics. No unrelated
  state was read beyond the Git listing or modified.
- Current accepted checkpoint: Levels 1-64 accepted, Level 64 terminal,
  Level 65+ unsupported. The current development notes and the
  [Levels 49-64 final closeout](2026-12-07-level49-64-final-closeout-report.md)
  confirm it.
- The [Levels 49-64 ROM configuration investigation](2026-12-07-level49-64-rom-configuration-investigation-report.md)
  is current for the immediately preceding supply/minimum/maximum/Spiker
  ranges and the established table-decoding convention. It did not investigate
  Flipper/Tanker/Fuseball speed, Pulsar cadence, or tube invisibility.
- The accepted Levels 49-64 closeout is current for frozen behavior. Its
  palette findings are not ROM-backed and do not establish cycle-five colors.
- Primary source: local ROM-derived
  [Tempest disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md),
  principally its `$9607` parameter table, dispatch at `$92D6-$931D`, and
  consumers identified below.
- Current C# was consulted only for existing translations and renderer
  structure. No Level 65-80 production configuration exists.

## Parameter-level mapping and interpretation

The accepted Levels 49-64 investigation establishes the displayed-level
mapping used here: the parameter loader's level byte is the displayed level
represented in hexadecimal. Its `$92C5-$92D4` setup increments `curlevel`
into the parameter level in `$2B`; the relevant next range is therefore
displayed 65-80 / effective `$41-$50`. The loader's table dispatcher reads
the pointer vector beginning at `$9607`.

The shared ROM `crack_speed` at `$93E0-$93FA` shifts the raw byte three places
into a signed 8.8 value. The ROM values below are shown as signed cracked
pairs; their positive magnitudes are the practical movement magnitudes for
comparison. This arithmetic is **ROM-BACKED**. It does not by itself
establish an equal numeric mapping to C# world units or simulation updates.

## Per-level supply and independent species parameters

Hard supply applies the same decoded difficulty operation established for the
preceding range:

`Hard(n) = n + floor(n / 8) + bit2(n)`

Here `n` is the medium/default `wave_enemies` value. Species maxima are
independent ROM creation/availability caps; they are not additive and do not
describe fixed whole-wave totals.

| Displayed level | Effective ROM level | Base/medium supply | Hard supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs (ROM Fuzzballs) | Max Spikers | Evidence |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 65 | `$41` | 35 | 39 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 66 | `$42` | 36 | 41 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 67 | `$43` | 37 | 42 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 68 | `$44` | 38 | 43 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 69 | `$45` | 39 | 44 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 70 | `$46` | 40 | 45 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 71 | `$47` | 41 | 46 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 72 | `$48` | 42 | 47 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 73 | `$49` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 74 | `$4A` | 44 | 50 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 75 | `$4B` | 45 | 51 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 76 | `$4C` | 46 | 52 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 77 | `$4D` | 47 | 53 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 78 | `$4E` | 48 | 54 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 79 | `$4F` | 49 | 55 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |
| 80 | `$50` | 50 | 56 | 3 | 5 | 3 | 3 | 1 | ROM-BACKED; HIGH |

Minimum/admission values are constant across all effective levels `$41-$50`:

| Parameter | ROM row | Value | Meaning/qualification |
|---|---|---:|---|
| Minimum Tankers | `$94FE`, range `$28-$63` | 1 | Minimum/admission parameter, not final wave total |
| Minimum Flippers | `$94D1`, range `$05-$63` | 0 | No Flipper minimum obligation; does not alone establish ineligibility |
| Minimum Pulsars | `$9524`, range `$21-$63` | 1 | Minimum/admission parameter |
| Minimum Fuseballs | `$9549`, range `$1B-$63` | 1 | ROM name is Fuzzball; project name is Fuseball |
| Minimum Spikers | `$94A0`, range `$2C-$63` | 1 | Minimum/admission parameter |
| Aggregate `max_enm` | `$9607_4B`, range `$01-$63` | 6 | Separate aggregate admission gate at `$98A7-$98B7`; actor records are indexed through 6 (seven slots) |

The maxima are read from the active rows `$951B`, `$94E6`, `$953C`,
`$955E`, and `$94C8`. These requested fields are directly established for
every target level. The broader fixed/variable whole-wave composition,
complete exceptional identity accounting, cargo selection, and full selection
algorithm were not investigated, as directed.

## Enemy Composition Verification

This section is deliberately limited to the requested active supply,
minimum/maximum parameters, and aggregate admission value. The target ROM
rows show positive maxima for each requested species; minimum/admission
values are listed above. A positive maximum or minimum is not, on its own,
a complete proof of every species' ordinary-selection eligibility.

- Ordinary supply and Hard transformation: directly established for all
  `$41-$50`.
- Physical aggregate envelope: `max_enm = 6`, with seven indexed records;
  the aggregate gate is distinct from per-species maxima.
- Species minimum/maximum rows: directly established for all five requested
  species; no sum of maxima or fixed whole-wave total is claimed.
- Cargo identities, exceptional identity sources, complete selection/RNG
  behavior, and fixed-versus-variable composition: **UNRESOLVED / OUT OF
  SCOPE**, not inferred from parameter values.
- Existing C# 65-80 equivalence: not applicable; these levels are unsupported.

**Result: PARTIALLY VERIFIED.** The requested supply and species configuration
is established, but this report is not a full composition/cargo-equivalence
audit. Any later production implementation must complete the remaining
project-required composition verification without changing the findings above.

## Practical ROM speed and timing matrix

All rows show Medium/default ROM parameter results. The ROM mode is important:
`spd_tanker` is assigned the cracked Flipper speed; Fuseball speed is formed
by doubling that cracked 16-bit value; Pulsar has its own constant retreat
speed and a Flipper-speed leg; and enemy-shot speed is formed from the
Flipper raw byte plus `$C0`. These mechanisms must remain distinct.

`flip-top ×3` is the direct ROM multiplier for Flipper flips at the tube top
relative to flips in the tube; the disassembly does not give a single
in-tube lane-change interval. `pulse beat 8` is the accumulator step, not
Pulsar lane-flip cadence. Pulsar flip interval is listed separately.

| Level | Flipper/Tanker raw → cracked magnitude | Flipper flip timing | Pulsar movement | Pulsar flip interval / pulse beat | Fuseball speed | Spiker speed | Enemy/Tanker shot raw → cracked magnitude | Shot holdoff |
|---:|---|---|---|---|---|---|---|---:|
| 65 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 66 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 67 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 68 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 69 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 70 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 71 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 72 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 73 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 74 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 75 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 76 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 77 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 78 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |
| 79 | `$60` → `$FB00`, 5.0 | Top ×3; in-tube interval not specified | Flipper leg 5.0; fixed leg 1.375; threshold `$C0` | 10 ticks / `$08` | 10.0 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$20` → `$F900`, 7.0 | 10 |
| 80 | `$41` → `$FA08`, 5.96875 | Top ×3; in-tube interval not specified | Flipper leg 5.96875; fixed leg 1.375; threshold `$C0` | 20 ticks / `$08` | 11.9375 (2× Flipper) | `$D0` → `$FE80`, 1.5 | `$01` → `$F808`, 7.96875 | 10 |

**Existing C# / host translation status:** no Level 65-80 production values
exist. The table's decoded magnitudes are ROM fixed-point results, not
accepted host values.

- The existing C# Spiker translation `$D0 -> 1.5f` is in use before this
  range and matches the unchanged target raw value.
- The existing shared enemy-bullet host translation is `5f` for effective
  Levels 21-64. It is not a Level 65-80 translation. In particular, reusing
  fixed `5f` unconditionally would fail to stay faster than a 5.96875 host
  Tanker if the Flipper/Tanker candidate mapping used the decoded ROM
  magnitude.
- The accepted Level 31 C# row assigns raw `$60` host speed `3.09375f`.
  This is a **PROJECT TRANSLATION**, not the output magnitude of the ROM
  `$93E0` crack routine. It proves that equal raw bytes do not automatically
  mandate equal host speeds across accepted contexts.
- C# has a reusable two-speed `PulsarMovementConfiguration` and an existing
  1.375 fixed Pulsar-speed translation. Its current Pulsar actor uses a fixed
  50-update decision interval; the existing C# pulse animation also uses a
  generic phase, not the Level 65-80 ROM raw cadence. No target cadence
  translation is established.
- Existing high-level C# Flipper timing values and Level 49-64 configuration
  are accepted project behavior, not proof of target values. Do not silently
  modify them during implementation.

## Speed/timing transitions

| Parameter | Level 64 | Level 65 onward | Changes inside 65-80 |
|---|---|---|---|
| Base/medium supply | 46 | 35 at 65; then +1 per level | Each level |
| Hard supply | 52 | 39 at 65 | Each level, with ROM shift/carry increments |
| Tanker/Flipper movement | Raw `$79`, cracked magnitude 4.21875 | `$60`, magnitude 5.0 | Alternates `$60` / `$41` each level; `$41` magnitude 5.96875 |
| Fuseball movement | Twice its Flipper-derived speed | 10.0 at 65 | Alternates 10.0 / 11.9375 |
| Spiker movement | `$D0`, `$FE80`, magnitude 1.5 | Unchanged | None |
| Enemy/Tanker shot | `$39`, cracked magnitude 6.21875 | `$20`, magnitude 7.0 | Alternates with Flipper input; remains 2.0 faster in Medium/default |
| Pulsar fixed movement | 1.375 | Unchanged | None |
| Pulsar Flipper-speed leg | Threshold `$A0`; prior Flipper-derived amount | Threshold `$C0`; follows Flipper amount | Alternates with Flipper amount |
| Pulsar threshold | `$A0` | `$C0` | None |
| Pulsar pulse accumulator step | `$06` | `$08` | None |
| Pulsar lane-flip interval | 20 ticks | 10 ticks at 65 | Alternates 10 / 20 |
| Flipper top-flip multiplier | 3 | 3 | None |
| Enemy shot holdoff | 20 ticks | 10 ticks | None |
| Medium enemy-shot last-slot index | 2 (three slots) | 3 (four slots) | None |
| Per-species min/max | 1/0/1/1/1 and 3/5/3/3/1 | Same | None |

The medium/default ROM speed increase begins at Level 65, with the largest
Flipper/Tanker value at Level 66. It then alternates rather than increasing
monotonically. The unchanged Spiker speed and fixed Pulsar leg must not be
collapsed into the Flipper/Tanker speed family. The supply falls at Level 65
because the new ROM row restarts its base value at 35; it then rises one unit
per displayed level.

### Difficulty qualification

The matrix is Medium/default. The difficulty code at `$9328-$937F` adjusts
Flipper/Tanker speed on Easy or Hard and derives Fuseball speed after that
adjustment. For Hard, the raw Flipper byte is updated by the ROM's
shift/OR/add operation: `$60 -> $4C` and `$41 -> $29`, yielding magnitudes
5.625 and 6.71875. Enemy-shot speed has already been computed from the
unmodified raw Flipper byte plus `$C0`; it remains 7.0 / 7.96875. Thus the
shot remains faster in Hard by 1.375 / 1.25. For Easy, the respective Flipper
bytes become `$74` / `$59`, magnitudes 4.375 / 5.21875, with the shot still
faster. These are ROM computations, not host implementation recommendations.

## Supporting ROM evidence

- **Displayed/effective indexing:** `$92C5-$92D4` sets the parameter level;
  `$92D6` begins dispatch through the table pointers at `$9607`. The Levels
  49-64 report establishes the preceding displayed/parameter mapping.
- **Supply:** `$9607_4F` points to `wave_enemies`; `$95D9` is
  `08 41 50 23 01`, giving 35 at `$41` and +1 per parameter level. Hard
  shift/carry adjustment is `$936E-$9377`.
- **Species rows:** minimums at `$94FE/$94D1/$9524/$9549/$94A0`;
  maximums at `$951B/$94E6/$953C/$955E/$94C8`. Their active ranges cover
  `$41-$50`.
- **Aggregate gate:** `max_enm` is `$9607_4B = 6`; admission comparison is
  `$98A7-$98B7`. The distinct seven-slot/index interpretation is already
  established by the preceding ROM investigation.
- **Flipper/Tanker raw speed:** `$9607_67` points to `spd_flipper_lsb`.
  `$943F` selects `$88` at `$31-$40`, decrementing by one; `$9444` is
  `0C 41 63 60 41`. Opcode `$0C` selects `b[(level-ltmin)&1]`, so `$41`
  yields `$60`, `$42` `$41`, and so forth. `$93A8-$93AE` assigns the cracked
  Flipper pair to the Tanker speed fields.
- **Cracking:** `$93E0-$93FA` shifts the raw byte three places into the
  signed fixed-point representation. `$60 -> $FB00`; `$41 -> $FA08`.
- **Fuseball:** `$93BA-$93C5` doubles the cracked Flipper speed into the
  Fuseball speed fields.
- **Pulsar:** initialization `$93CD-$93D4` assigns fixed `$FEA0` (magnitude
  1.375). The Pulsar action uses the threshold `$0157` to select the
  Flipper-speed leg versus fixed leg; `$9461` gives `$A0` through `$40`,
  `$9465` gives `$C0` from `$41` onward. This is speed-path evidence only;
  lifecycle/route behavior was not re-investigated.
- **Pulsar cadence:** `pulse_beat` table `$9607_3F`: `$946D` gives `$06`
  for `$31-$40`; `$9471` gives `$08` for `$41-$63`. Its consumer at
  `$9B56-$9B97` updates the pulse accumulator once per enemy-update cycle.
  The separate `pulsar_fliprate` row `$9607_57` uses alternating opcode
  `$0C` at `$9572` (`$14/$0A`) for `$28-$63`; the label at `$0112` defines
  this as movement ticks between Pulsar flips.
- **Flipper top timing:** `$9607_07`, `$95EB` gives `flip_top_accel = 3`
  for `$21-$63`. The RAM-field comment defines its relative top-of-tube
  acceleration. No direct in-tube flip interval was identified.
- **Spiker:** `$9607_5F`, `$9459` gives `$D0` for `$31-$63`; `$9382-$938B`
  cracks it to `$FE80`.
- **Enemy/Tanker shot:** `$9607_63` is `0A 01 63 C0`, adding `$C0` to the
  Flipper raw byte. `$9391-$939A` cracks the result; `$A1C0-$A1CD` advances
  enemy shots by that speed. Medium/default pairs are `$20/$F900` and
  `$01/$F808`.
- **Firing cadence/slots:** `$9607_0B`, `$9403` sets shot holdoff `$0A`
  for `$41-$63` (prior `$93FF` supplies `$14` through `$40`). `$9607_0F`,
  `$9417` sets enemy-shot last-slot index 3 from `$41`; `$9351-$935D`
  applies Hard's cap. Pulsar firing enable `$9607_03` is already `$40`
  from `$3C`, so it does not change at 65.

## Tanker projectile / Tanker speed relationship

ROM data and consumers establish a faster projectile throughout this range:

| Flipper/Tanker raw | Tanker magnitude | Shot raw (`+ $C0`) | Shot magnitude | ROM lead per update |
|---:|---:|---:|---:|---:|
| `$60` | 5.0 | `$20` | 7.0 | +2.0 |
| `$41` | 5.96875 | `$01` | 7.96875 | +2.0 |

Both use the same `crack_speed` conversion; comparing absolute signed
fixed-point magnitudes gives the same direction and a 2.0-unit speed lead.
The Hard/Easy calculations above also retain a positive lead. This agrees
with Neal's supplied **ARCADE-OBSERVED / SUPPLIED BY NEAL** invariant.

The existing C# fixed projectile speed of 5f covers only accepted
Levels 21-64. It must not be extended blindly to Level 66 if the Tanker
candidate host value is 5.96875. **PATTERN-BASED CANDIDATE:** preserve the
ROM's +2.0 relative gap when translating the new movement family, or otherwise
assert the positive relative speed per target level/difficulty. The decoded
5.0/5.96875 Tanker and 7.0/7.96875 shot magnitudes are a direct-ROM candidate,
not an accepted host calibration.

## Unresolved values and pattern-based candidates

1. **Host Flipper/Tanker/Fuseball speed scale — UNRESOLVED.** ROM raw and
   cracked values are direct. C# has no target configuration. The accepted
   Level 31 row maps the same raw `$60` to `3.09375f`, unlike the ROM crack
   magnitude 5.0, so there is no safe universal raw-to-host rule.
   **PATTERN-BASED CANDIDATE:** start from the direct cracked magnitudes
   (Flipper/Tanker 5.0 / 5.96875; Fuseball 10.0 / 11.9375) and obtain Neal's
   manual comparison before accepting them as host units.
2. **Pulsar practical movement threshold/approach mapping — PARTIALLY
   ESTABLISHED.** ROM uses fixed 1.375 plus a Flipper-speed leg at threshold
   `$C0`. C# already has a split-speed `PulsarMovementConfiguration` and a
   raw-coordinate-to-height helper, but the Level 65-80 use and resulting
   gameplay translation have not been accepted. **PATTERN-BASED CANDIDATE:**
   retain the existing fixed 1.375 translation, map `$C0` through the
   established threshold helper, and use the level-selected Flipper host
   speed for the other leg.
3. **Practical Pulsar lane-flip/pulse cadence — UNRESOLVED.** ROM values
   are clear (`$0A/$14` flip ticks, pulse accumulator `$08`), but current C#
   Pulsar flip decisions and pulse animation do not consume these exact
   target-level parameters. **PATTERN-BASED CANDIDATE:** add no new
   behavioral mode; translate only the established rates if Neal accepts a
   bounded timing change and corresponding timing tests.
4. **In-tube Flipper lane-change interval — UNRESOLVED.** ROM establishes
   the top-of-tube multiplier 3, not an absolute general interval in the
   requested table. Directional/sequential movement programs are excluded.
   No candidate is proposed.
5. **Exact role of visible radial strokes in the four screenshots —
   UNRESOLVED.** Ordinary tube rails/rims are absent, but radial/vector
   strokes remain. Static images do not uniquely identify every lane,
   transient, or Zapper-associated stroke.
6. **Full Level 65-80 species palette equivalence — PARTIALLY VERIFIED.**
   The screenshots show HUD colors consistent with the C# first-cycle HUD
   mapping, but four Level 65 images cannot establish all 16 levels or all
   species-role colors.

## Authorized screenshot and color findings

Inspected only:

- `TEMP\Screenshots\Level-65 MAME\MAME-lvl-65-0034.png`
- `TEMP\Screenshots\Level-65 MAME\MAME-lvl-65-0035.png`
- `TEMP\Screenshots\Level-65 MAME\MAME-lvl-65-0036.png`
- `TEMP\Screenshots\Level-65 MAME\MAME-lvl-65-0037.png`

In all four frames, the ordinary tube perimeter/rail wireframe is not
player-visible. The black field is not empty: colored radial strokes, lane-
or transient-looking vectors, the Blaster, enemies, shots/effects, and HUD
vectors remain visible. This supports Neal's supplied distinction between
invisible tube presentation and retained gameplay geometry. The images do
not establish that every topology-related or transient vector should vanish.

The HUD shows green score/high-score text, a blue Level 65 marker, and yellow
reserve-life icons. Those match the existing C# first-cycle HUD mappings in
`AtariHudVector`. The visible gameplay strokes use several colors, but static
frames do not reliably assign every stroke to a species/role. The evidence is
therefore **consistent with Neal's supplied first-cycle color observation**;
it is not proof of full Levels 1-16 color equivalence. No ROM palette lookup
was performed.

The architecture uses per-cycle palette roles, but `CyclePaletteResolver`
explicitly rejects displayed levels above 64. If that guard were extended
without a cycle-five policy, the existing cycle calculation would produce
index 4, for which the role switches have no entry. Reusing the first-cycle
palette is a reasonable later **PROJECT TRANSLATION** if Neal accepts it; it
is not already wired for Levels 65-80.

## Invisible-tube rendering recommendation

**Recommendation: keep all model/tube geometry and suppress only ordinary
tube-wireframe strokes through a rendering-only visibility policy.** Separate
the base rails/rims from special lane/player/Zapper strokes in the rendering
path, then gate only the base strokes for Levels 65-80. Keep the existing
geometry, projection, lane topology, collision, spinner, spawn lanes,
movement, shots, spikes, progression, and shape reuse untouched.

Why this is the safest fit:

- `VectorRenderer.DrawTube` derives its rails/rims from
  `CurrentLevel.Definition.Points`; it also mixes ordinary tube strokes with
  player-lane highlighting and Super Zapper rail colors. A blanket skip of
  the entire method would hide those special strokes too.
- `DrawPulsingLaneBoundaries` is a separate draw path. It can remain available
  independently of the ordinary wireframe.
- A rendering-role gate preserves gameplay geometry and avoids changing
  lane/edge queries or the geometry shared with enemy/player rendering.
- It avoids black-on-black draws. Black strokes cost work, can overdraw
  previously drawn vectors, and would suppress the same highlights if
  applied indiscriminately.
- Transition stars are drawn before `DrawTube`; suppressing only ordinary
  tube lines leaves those transitions intact. Special overlay behavior should
  remain separate and explicit.
- Levels 1-64 remain unchanged if the new visibility policy defaults to
  visible and is enabled only for the new range.

The screenshots do not uniquely identify whether each remaining radial stroke
is a player-lane highlight, Pulsar lane boundary, Super Zapper effect, or
another transient. Neal should confirm which of these remain visible during
normal play and during a Super Zapper before implementation. This investigation
does not prescribe deleting or recoloring any such stroke.

## Manual MAME follow-up

No manual observation is needed to settle the ROM table bytes. The following
observations settle only practical host/presentation decisions:

| Target | Exact follow-up |
|---|---|
| Flipper/Tanker/Fuseball host speed | On Levels 65 and 66, record the same Tanker and Flipper along-coordinate at a known start update and after a fixed 60 gameplay updates in Medium. Compare the observed delta with candidate 5.0 / 5.96875 per update; repeat Hard only if its practical translation is uncertain. |
| Tanker shot lead | On Levels 65 and 66, arrange/observe one Tanker shot and record Tanker and projectile along-coordinates at the same start update and after fixed update counts (for example 8 and 16). Confirm the projectile's lead strictly increases; do not infer this from apparent screen-space speed. |
| Pulsar movement and cadence | At Levels 65 and 66, record fixed-update along-coordinate deltas above and below the `$C0` threshold, count updates between lane flips, and note the pulsing-state transitions. This resolves practical translation, not the raw bytes. |
| Flipper top acceleration | Compare update counts between flips for one Flipper inside the tube and at the top; the ROM's 3× multiplier is known, but current host mapping is not. |
| Remaining tube-related strokes | Capture normal, Pulsar-pulsing, and Super Zapper states on Level 65 and identify whether radial strokes persist and which role they serve. |
| Full palette comparison | Compare Level 65 MAME against Neal's known Level 1 appearance by HUD and species role; the four supplied Level 65 screenshots establish HUD consistency only. No additional images were inspected for this report. |

## Implementation-readiness assessment

**READY AFTER NEAL DECISIONS.** Levels 65-80 can remain one 16-level
milestone: their requested configuration has a compact supply progression,
constant species parameters, stable/alternating ROM speed families, and one
rendering-only invisible-tube policy. There is no evidence-based reason to
split the bundle.

Before implementation, obtain Neal's decision on:

1. practical host speed mapping and the requirement to preserve positive
   Tanker-shot lead at every target level/difficulty;
2. whether to translate the ROM Pulsar pulse/flip cadence into C# timing;
3. which player/lane/Zapper vectors remain visible over an invisible base
   tube; and
4. whether the first-cycle palette is accepted for the full new range.

The broader composition/cargo verification is **PARTIALLY VERIFIED** and was
explicitly outside this bounded task. It must be completed as a separate
pre-implementation requirement; this report does not imply exact whole-wave
composition equivalence.

## Disposition and final Git/worktree state

- **No implementation occurred.** No production code, tests, durable
  accepted-behavior documents, README, or configuration changed.
- No game or MAME was launched; no tests/build were run.
- `git diff --check` on the tracked worktree: **PASS**. A targeted scan found
  no trailing whitespace in either new record; each record contains exactly
  one standalone completion token.
- No files were staged, committed, or pushed.
- The only files created for this task are the paired prompt and report:
  `AI-Logs/Prompts/2026-12-07-level65-80-rom-configuration-speed-investigation-prompt.md`
  and this report.
- Branch and HEAD remain `master` /
  `b2bed7e81c20a9ffbf1c5dd983a50e966fca5b14`, tracking `origin/master`.
- The pre-existing `.gitignore` change, `.cursor/`, workspace-normalization
  records, and `TestResults/` diagnostics remain untouched.
- Levels 1-64 remain frozen; Levels 65-80 remain unsupported and
  unimplemented; Level 81+ was not started.

TEMPEST-END-LEVEL65-80-ROM-CONFIGURATION-SPEED-INVESTIGATION-COMPLETE

# Tempest POKEY Bonus/Pulsar Audio Fidelity Investigation

## Disposition

**Read-only investigation: COMPLETE - BOUNDED MAME VERIFICATION UNCERTAINTY**

No production or test files were modified. No gameplay was launched. No dependencies,
binaries, Git staging, commits, or pushes were created. The paired prompt is
[2026-12-21-pokey-bonus-pulsar-audio-investigation-prompt.md](../Prompts/2026-12-21-pokey-bonus-pulsar-audio-investigation-prompt.md).

Completion token: `TEMPEST-END-POKEY-BONUS-PULSAR-AUDIO-INVESTIGATION`

## A. Executive conclusion

Recommend **Option B: a small, reusable, register-driven managed C# POKEY-inspired
synthesizer**, specialized initially to the subset proved necessary by Tempest.
A complete POKEY emulator is not necessary for these effects.

The smallest useful core needs:

- the Tempest 1.512 MHz chip clock;
- 8-bit `AUDF` channel dividers and the normal 28-clock prescaler;
- pure-square generation for the bonus sound;
- 5-bit and 17-bit polynomial generation for the Pulsar sound;
- `AUDC` distortion, volume, and `NOTPOLY5` controls;
- deterministic advancement and PCM generation;
- a simple common mix/DC-removal path for output buffers.

Channel linking, high-pass filtering, volume-only operation, fast clocks, serial
logic, pot logic, and a full second-chip device model are not used by the two
ROM programs found here. They can remain out of the first implementation.

The expected fidelity improvement is substantial:

- the bonus sound can use the actual POKEY #1 channel-4 register program rather
  than six hand-fitted linear chirps;
- the Pulsar sound can use the actual POKEY #2 channel-2 17-bit-noise volume
  program and the ROM's global phase relationship;
- both can be precomputed as deterministic in-memory PCM, retaining the current
  Raylib playback architecture and avoiding an audio thread or external runtime.

The main remaining uncertainty is direct elapsed-audio capture from original
hardware/MAME. The ROM establishes register values and update order. The
246.09375 Hz IRQ rate is independently corroborated by the named Tempest-specific
references, but this investigation intentionally did not perform a new MAME
capture.

Evidence classes:

- local ROM/disassembly findings: **ROM-BACKED**;
- arithmetic conversions from those values and corroborated chip behavior:
  **REFERENCE-DERIVED** or **INFERENCE** as identified below;
- current C# behavior and project calibration: **PROJECT TRANSLATION**.

## Starting state and authority

- Starting commit: `1ed4bee33052ad6508c170afa7cfef4039934875`
- Branch/tracking: `master` / `origin/master`
- Current accepted production checkpoint: Levels 1-99; Level 99 terminal;
  Level 100+ unsupported.
- The task is a read-only investigation. Production, tests, assets, gameplay
  timing, dependency state, and Git state were protected.
- The relevant durable authority was checked in `TEMPEST-BEHAVIOR-SPEC.md` and
  `TEMPEST-DEVELOPMENT-NOTES.md`. Those documents explicitly classify the
  current bonus synthesis and Pulsar preparation as accepted approximations,
  not POKEY-faithful behavior.
- The starting worktree already contained substantial tracked and untracked
  changes. They were preserved and are not attributed to this task.

## B. Bonus-life sound

### ROM activation path - ROM-BACKED

`inc_score` begins at ROM `$CA6C`. A qualifying bonus-life threshold reaches
`$CADC`, increments `p1_lives` at `$CAE4`, and calls `$CCB9` at `$CAE6`.
The separate starting-level bonus path also calls `$CCB9` at `$C9A9`.

`$CCB9` selects sound-table block 4. The common launcher at `$CCC3-$CCE9` copies
the selected 16-byte block into sound-state RAM `$00C0-$00CF` and initializes the
two per-register counters.

Block 4 at `$CB41-$CB50` contains nonzero initial pointers only for:

| POKEY register | address | initial pointer |
|---|---:|---:|
| POKEY 1 `AUDF4` | `$60C6` | `$21` |
| POKEY 1 `AUDC4` | `$60C7` | `$32` |

This is a single POKEY #1 channel-4 effect. No second POKEY or multi-channel
interaction is programmed by this block.

### ROM program - ROM-BACKED, with timing interpretation

The IRQ handler at `$D703-$D7DB` calls the sound sequencer at `$CD0A` from
`$D7A2`. The Tempest-specific hardware references identify the free-running IRQ
as `1.512 MHz / 6144 = 246.09375 Hz`; qarl also identifies that rate directly.
One sequencer update is therefore approximately 4.0635 ms.

The decoded block-4 stream produces:

- first `$60C7` write: `$A8`
  - `NOTPOLY5=1`;
  - `PURE=1`;
  - `VOLUME_ONLY=0`;
  - volume 8.
- first `$60C6` write: `$40`.
- subsequent `$60C6` descending runs, one AUDF decrement per IRQ:
  - `$40` to `$01` (64 updates);
  - `$30` to `$01` (48);
  - `$20` to `$01` (32);
  - `$18` to `$01` (24);
  - `$14` to `$01` (20);
  - `$12` to `$01` (18);
  - `$10` to `$01` (16).
- `$60C7` remains `$A8` for the program; it is finally zeroed after the second
  long `$60C7` countdown.

The sequencer state ends around IRQ update 295, approximately **1.199 s** at
246.09375 Hz. The AUDF descent itself finishes around update 223, approximately
906 ms; the final divider/power state then remains until the AUDC state
terminates.

### POKEY synthesis interpretation

With Tempest's normal 64 kHz-equivalent prescale (`1.512 MHz / 28 = 54 kHz`),
the pure-square output frequency is approximately:

`frequency = 54,000 / (2 * (AUDF + 1))`

This converts the ROM divider sequence from approximately:

- 415 Hz at `$40`;
- 551 Hz at `$30`;
- 818 Hz at `$20`;
- 1.08 kHz at `$18`;
- 1.29 kHz at `$14`;
- 1.42 kHz at `$12`;
- 1.59 kHz at `$10`;
- increasing toward 13.5 kHz as each run reaches AUDF 1.

The conversion and effective audible spectrum are **REFERENCE-DERIVED /
INFERENCE**. No target-specific `$60C8/$60D8` AUDCTL write was found in the
disassembly, so the normal/default control state is assumed from the hardware
references and POKEY initialization. The board's analog filtering and output
sample rate determine how much of the very high divider tail remains audible.

### Current C# comparison

`BonusLifeAudioSynthesis` currently creates 20,496 mono PCM16 frames at
22,050 Hz, exactly 929.524 ms. It uses six linear frequency contours:

- 441 -> 2,200 Hz;
- 565 -> 2,205 Hz;
- 760 -> 3,150 Hz;
- 1,300 -> 2,450 Hz;
- 760 -> 2,450 Hz;
- 1,838 -> 2,450 Hz.

The waveform is `sign(sin(phase)) * 0.68 + sin(3*phase) * 0.20`, with per-segment
attack/release and rhythm modulation. The peak scale is 0.112. It is loaded as
an in-memory WAV by `AudioSystem.LoadSynthesized`.

The authorized `sfx/bonus.wav` reference measured:

| property | value |
|---|---:|
| format | mono PCM16, 22,050 Hz |
| frames | 20,496 |
| duration | 929.524 ms |
| peak amplitude | 0.1139 |
| RMS | 0.0609 |
| SHA-256 | `0687B393BA22871C855FEA7739AE73ED304E45721AB618EF95782D6221C8810A` |

The C# contour is a perceptually calibrated approximation of this supplied WAV.
It matches its frame count, duration, and broad level, but it is not driven by
the ROM's reciprocal divider progression, IRQ-held updates, or POKEY square
generator. It also keeps segment amplitudes nearly constant where a literal
POKEY program has a fixed volume nibble and relies on waveform/divider behavior.

## C. Pulsar sound

### ROM activation and gameplay relationship - ROM-BACKED

Pulsar phase update occurs in `move_enemies` at `$9B56-$9B97`. The code:

1. adds `pulse_beat` to the signed `pulsing` accumulator;
2. stores the new accumulator;
3. detects a sign transition;
4. reverses direction at the positive and negative limits.

On a transition to the **negative / destructive** accumulator:

- `$9B69` calls `sound_pulsar` at `$CD06`;
- `$CD06` selects block 12 (`$CBC1-$CBD0`);
- that block holds pointers `$6D,$6D` for POKEY 2 `AUDF2` and `AUDC2`;
- the decoded command writes `$C0` to `$60D2` and `$60D3` then terminates by
  writing zero on the next sequencer update.

`AUDC2=$C0` has volume 0, so this path is best understood as a **mute/terminate
action at destructive-phase entry**. The routine label is not evidence that
the resulting register state is audible.

On a transition back to the **positive / safe** accumulator:

- `$9B6F-$9B79` checks `n_pulsars`;
- if at least one Pulsar exists and the game is active, `$9B79` calls `$CD02`;
- `$CD02` selects block 3 (`$CB31-$CB40`);
- block 3 holds pointers `$65,$68`, again targeting POKEY 2 `AUDF2/$60D2` and
  `AUDC2/$60D3`.

Therefore the ROM-backed relationship is global, phase-driven sound:

- **safe-phase entry starts the audible POKEY 2 channel-2 program;**
- **destructive-phase entry terminates/mutes it;**
- the check is based on the global Pulsar count, not each individual Pulsar;
- one phase transition produces one channel program regardless of overlapping
  Pulsars.

### Audible POKEY program - ROM-BACKED

The decoded safe-phase command stream produces:

- `$60D2 AUDF2 = $02`, held while the command repeats;
- `$60D3 AUDC2 = $01` initially;
- then the low volume nibble increments by 2 every IRQ while the upper control
  nibble is preserved: `$01,$03,$05,...,$0F,$01,...`;
- the upper nibble is zero, selecting 17-bit polynomial distortion with 5-bit
  polynomial gating;
- the command is long-lived and is expected to be replaced/muted by the next
  destructive transition.

The amplitude therefore pulses through the 1,3,5,7,9,11,13,15 sequence at
about 30.8 Hz (`246.09375 / 8`), while the channel divider remains AUDF 2.
This is a noise-like POKEY program, not a pure tone.

No evidence was found for one independent sound per Pulsar. Overlapping Pulsars
share the global accumulator and one POKEY channel program.

### Current C# comparison

`TempestGame` emits `AudioEvent.PulsarPulse` on entry into the destructive
`Pulsing` state, and `AudioSystem` plays the authoritative `pulse.wav`.
This current clip measured:

| property | value |
|---|---:|
| format | mono PCM16, 22,050 Hz |
| frames | 5,880 |
| duration | 266.667 ms |
| peak amplitude | 0.2206 |
| RMS | 0.0873 |
| SHA-256 | `7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16` |

`PulsarAudioPreparation` preserves pitch with SoundTouch when the accepted
destructive duration changes. It remains a one-shot duration-stretched asset;
it does not synthesize POKEY registers.

Important conflict:

- **ROM-BACKED:** audible phase programming starts when the accumulator returns
  to safe and is muted at destructive entry;
- **PROJECT TRANSLATION:** current C# starts a 266.667 ms WAV when destructive
  starts and naturally lets it finish.

The current global one-sound behavior is consistent with the ROM's global
relationship, but trigger phase, waveform source, duration, and stop semantics
are not POKEY-faithful. This is a fidelity contradiction, not an authorization
to reopen accepted gameplay or timing.

## D. GitHub reference evaluation

These are secondary implementation references only. No code was copied, cloned,
translated, vendored, or imported.

| repository and source | useful characteristics | limitations | license/reuse |
|---|---|---|---|
| `qarl/arcade-js` — `games/tempest/audio/synth.js`, `games/tempest/audio/sounds.js`, `games/tempest/machine.js` | Strongest Tempest-specific software reference. Models both 1.512 MHz POKEYs, native-cycle stepping, 28/114 prescalers, pure/poly modes, linking, high-pass, volume-only, sample averaging, DC blocking. Its machine model confirms 6,144-cycle/246.09 Hz IRQ. It describes a MAME WAV/register-tape validation suite. | JavaScript; its own comments classify it as a MAME DSP port; still a secondary oracle, not stronger than the local ROM. | GPL-3.0-only. Reference-only unless the project intentionally accepts copyleft consequences. |
| `Videodr0me/Arcade-Tempest_MiSTer` — `rtl/pokey.vhd`, `rtl/tempest_core.sv` | Useful hardware integration and Tempest 12.096 MHz / 1.512 MHz clocks, dual POKEY wiring, polynomial/high-pass structure, analog output summing/filtering. | FPGA HDL rather than a software playback model; its POKEY is hardware-oriented and has revision history/fidelity caveats. | Repository `LICENSE` is GPLv2 text; `pokey.vhd` retains a BSD-style MikeJ/fpgaarcade notice plus local changes. Treat exact adaptation as GPL/mixed-provenance review. |
| `blahm1dplays/Arcade-Tempest_MiSTer` — `rtl/pokey.vhd`, `rtl/tempest.vhd` | Confirms the two-chip Tempest integration and 3 kHz/12 (~250 Hz) IRQ path. Compact reference for mapping both POKEY outputs. | Its POKEY source explicitly calls itself Beta and marks some polynomial details "not correct". | `COPYING`/repository notice says GPLv3, with per-file third-party attribution. Reference-only for now. |
| `mrk-its/web-pokey` — `pokey.js`, `README.md` | Implements four channels, 15 kHz/64 kHz/fast clocks, 4/5/9/17 polynomials, linking, high-pass, volume-only, a second POKEY, FIR/downsampling, timestamped register writes. Clearest permissively licensed general design. | Web Audio/JavaScript; comments and constants target a 1.7784 MHz computer clock; fixed supported sample rates and several implementation approximations. | MIT. Adaptation is permitted with notice, but a clean C# implementation should still be independently written. |
| `ivop/pokeysynth` — `src/mzpokey.cpp`, `src/mzpokey.h` | Mature full POKEY audio library with all polynomial lengths, linked/fast clocks, high-pass and volume-only paths, nonlinear multi-voice mixing, queued filtering, integer/float sample APIs. Best illustration of a more complete managed-emulator scope. | C, instrument/plugin-oriented, much broader and more DSP-heavy than the two effects require. | GPL-2.0-or-later. Reference-only unless copyleft acceptance is explicit. |
| `nmikstas/atari_pokey` — `HDL/Verilog/Pokey_Cores/poly_core.v`, `freq_control.v` | Detailed gate-level frequency/polynomial recreation; useful for checking divider/LFSR structure and linked-channel timing. | README says work in progress; HDL is not a playback-ready implementation. No repository `LICENSE` was identifiable during this inspection. | Licensing unclear. Reference-only pending clarification. |

No inspected implementation is authoritative over the Tempest ROM. `qarl` is
most relevant because it is Tempest-specific and MAME-validated; `web-pokey`
is the cleanest permissive algorithm reference; the FPGA projects are useful
for board integration and clocking rather than direct C# architecture.

## E. Architecture recommendation

### Option A - improve existing procedural synthesis

**Fidelity:** moderate for bonus, poor for the actual Pulsar relationship.

Advantages:

- smallest immediate code change;
- can retain the current C# and Raylib one-shot path;
- no new emulator state.

Limitations:

- remains hand-fitted rather than register-driven;
- cannot naturally express POKEY dividers, 5/17-bit noise, or global
  safe-to-destructive replacement semantics without becoming ad hoc;
- would duplicate separate bonus and Pulsar algorithms rather than share one
  small model.

Not recommended as the main path.

### Option B - small reusable C# POKEY-inspired synthesizer

**Recommended.**

Implement a pure managed component with:

1. a fixed 1.512 MHz `PokeyClock`;
2. 8-bit `AUDF` counters;
3. pure output toggling;
4. 4/5/9/17-bit LFSR primitives, using only 5/17 in the first effect programs;
5. per-channel `AUDC` control decoding;
6. deterministic `RegisterWrite(address, value, sourceTick)` application;
7. PCM16 rendering at the existing 22,050 Hz output rate;
8. an optional gain/DC-removal policy after POKEY mixing.

Recommended data-flow:

`gameplay phase/event`
-> `TempestSoundProgram` register updates
-> `PokeySynthesisState`
-> bounded in-memory PCM16 buffer
-> existing `AudioSystem` / Raylib voice.

Both target sounds can be precomputed:

- bonus: one immutable buffer at audio-system construction;
- Pulsar: one deterministic buffer for each effective safe duration, prepared
  once when the current level is configured and reused across cycles.

No continuously running audio callback is necessary. Exact gameplay remains in
the 60 Hz simulation. The ROM sound sequencer can be represented in fixed POKEY
IRQ units and converted independently for sample generation.

For a ROM-faithful Pulsar event, the future gameplay seam should distinguish
safe-entry start from destructive-entry stop. The existing accepted timing and
collision state must remain unchanged; only the semantic audio event should
change in a separately authorized milestone.

Expected runtime cost is low: roughly 1.5 million scalar chip-clock steps per
second of rendered PCM for a direct native-step implementation. Bonus is a
single precomputed buffer, and Pulsar can be cached per configured safe
duration. Oversampling can be replaced later with a tested fractional-clock
stepper if profiling proves necessary.

Likely affected future components:

- `src/Tempest.Game/Systems/PokeyAudioSynthesis.cs` (new);
- `src/Tempest.Game/Systems/TempestAudioPrograms.cs` (new);
- `src/Tempest.Game/Systems/BonusLifeAudioSynthesis.cs` (use/replacement);
- `src/Tempest.Game/Systems/PulsarAudioPreparation.cs` (specialized replacement
  or adaptation, with SoundTouch retained only if a calibration mode still
  needs it);
- `src/Tempest.Game/Systems/AudioSystem.cs`;
- `src/Tempest.Game/Systems/AudioEvents.cs`;
- `src/Tempest.Game/TempestGame.cs` at the semantic phase transition seam;
- focused tests near `AudioEventTests`, `BonusLifeTests`, and
  `PulsarAudioPreparationTests`.

No new package or native dependency is required.

### Option C - complete managed C# POKEY emulation

Not recommended now.

It would add:

- all AUDCTL combinations;
- linked 16-bit channels;
- fast clocks;
- high-pass filters;
- serial/pot/random behavior;
- chip reset and state continuity;
- nonlinear board mixing and analog filtering.

None is required to model the proven target register programs except the base
clock, one pure channel, and one 5/17-bit noise channel. A full device emulator
would increase correctness obligations, tests, and maintenance without
establishing better fidelity for these two effects.

## F. Proposed focused validation

A future implementation should add only focused tests:

1. **POKEY clock/divider**
   - verify normal 1.512 MHz / 28 prescaling;
   - verify AUDF 0, 1, 2, `$40`, `$FF` divisor transitions;
   - verify pure toggle frequency independent of sample rate.

2. **Distortion modes**
   - lock short 5-bit and 17-bit LFSR output sequences;
   - verify `AUDC $A8` selects the bonus pure tone;
   - verify `AUDC low-nibble-only` selects the Pulsar 17-bit/poly5 path.

3. **Bonus ROM program**
   - lock POKEY 1 channel-4 start at `AUDF=$40`, `AUDC=$A8`;
   - lock the 64/48/32/24/20/18/16 descents;
   - lock the 295-IRQ termination and resulting PCM length;
   - assert deterministic PCM hash after gain policy is finalized.

4. **Pulsar ROM program**
   - lock AUDF2 `$02`;
   - lock the odd volume sequence `$01,$03,...,$0F`;
   - lock one global program despite multiple active Pulsars;
   - verify destructive entry terminates/zeros it;
   - verify safe entry starts only after at least one Pulsar is present.

5. **Sample generation/mixing**
   - bounded non-silent PCM;
   - no clipping;
   - correct zeroing/tail;
   - deterministic behavior for repeated rendering;
   - bounded overlap and Raylib voice reuse.

6. **Existing regressions**
   - retain existing semantic audio-event tests;
   - retain accepted sound resource/disposal behavior;
   - verify the Pulsar gameplay oscillator, collision state, cycle, and hazard
     timing are byte/field-equivalent before and after the audio-only change;
   - add a production-path test for phase-entry audio semantics rather than
     testing only a helper.

7. **Optional oracle protection**
   - if a direct MAME tape is later authorized, compare short register streams
     and waveform correlation. Do not require broad MAME MCP development for
     the initial C# implementation.

## G. Manual acceptance plan

Neal remains the final audio-fidelity authority.

Recommended listening comparisons:

1. **Bonus isolated**
   - trigger one ordinary threshold award;
   - compare against the supplied `sfx/bonus.wav` and an original MAME bonus
     award;
   - evaluate attack, seven divider sweeps, high-frequency tail, loudness,
     duration, and repeated award behavior.

2. **Bonus integrated**
   - verify the sound remains clear with tube-color animation and active
     enemies;
   - confirm no level, scoring, life, animation, or event-timing regression.

3. **Pulsar isolated with one actor**
   - listen through safe -> destructive -> safe;
   - determine whether the ROM-shaped noise begins in safe as implemented;
   - assess volume pulsing, noise character, termination click, and cycle
     alignment.

4. **Pulsar overlap**
   - compare one Pulsar with several Pulsars;
   - verify that audible output remains one global program rather than a stack
     of independent sounds.

5. **Integrated campaign**
   - compare Levels 33-48, 49-64, and 65-99 because accepted ROM pulse beats
     differ while gameplay timing remains frozen;
   - verify no audio completion affects hazard timing or collision.

No manual acceptance or game launch occurred in this investigation.

## H. Repository status and completion boundary

The only repository creations for this task are:

- `AI-Logs/Prompts/2026-12-21-pokey-bonus-pulsar-audio-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-21-pokey-bonus-pulsar-audio-investigation-report.md`

Confirmed:

- no production files modified;
- no tests modified;
- no dependencies added;
- no external binaries introduced;
- no Git staging, commit, or push;
- pre-existing tracked and untracked changes preserved;
- no interactive game launch;
- no MAME MCP session started.

No implementation follows automatically. The findings are an investigation
candidate only. A separate authorized task is required to implement, validate,
and manually accept POKEY-informed audio.

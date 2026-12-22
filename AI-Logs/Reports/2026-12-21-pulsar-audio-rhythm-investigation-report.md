# Tempest Pulsar Audio Rhythm Investigation

## Disposition

**Read-only investigation: COMPLETE - ROOT CAUSE ESTABLISHED**

Completion token: `TEMPEST-END-PULSAR-AUDIO-RHYTHM-INVESTIGATION`

Supersedes:
- [2026-12-21-pokey-bonus-pulsar-audio-investigation-report.md](2026-12-21-pokey-bonus-pulsar-audio-investigation-report.md)
  - its Pulsar register decoding, 17-bit/5-bit-noise conclusion, and resulting
    `$01,$03,...,$0F` synthesis recommendation only.

Does not supersede:
- the accepted bonus-life ROM program and bonus-audio implementation findings;
- the ROM-backed safe-entry start/destructive-entry mute relationship;
- the one-global-Pulsar-program finding;
- unrelated register, gameplay, and architecture findings in the superseded report.

## A. Executive conclusion

The static-like C# sound is caused by an established ROM translation defect,
not primarily by the shared filters or Raylib playback.

The C# Pulsar program writes:

- `AUDF2=$02`;
- `AUDC2=$01,$03,$05,$07,$09,$0B,$0D,$0F`.

`AUDC` values with bit 6 clear select the polynomial/noise path. The synthesizer
therefore continuously produces 5-bit-gated 17-bit noise. `AUDF2` does not
govern that path in the current implementation; the LFSR outputs are read
directly on every native chip clock and averaged to PCM, which naturally
sounds like static.

The ROM sound command decoder instead resolves the safe-phase Block 3 program
to volume-only POKEY register values:

- `AUDF2` starts at `$B0` and is subsequently decremented by the ROM command;
- `AUDC2` advances through the audible volume values
  `$D8,$DA,$DC,$DE,$D0,$D2,$D4,$D6`;
- every `$Dx` value has `VOLUME_ONLY` set, bit 6, and therefore bypasses the
  polynomial noise generators;
- the low volume nibble is `8,10,12,14,0,2,4,6`;
- one eight-step cycle repeats every `8 / 246.09375 = 32.5118 ms`, or
  **30.76 Hz**.

That result matches the MAME recording's visible and measured stepped amplitude
envelope. A temporary 350 ms render using the existing box averaging,
20 Hz DC removal, edge envelope, and gain policy with the ROM volume sequence
removed the broadband/static component and concentrated energy in the stepped
low-frequency rhythm. No production source was changed.

Recommended next action: in a separately authorized implementation milestone,
change only the Pulsar register program to emit the decoded volume-only stream.
Preserve the shared synthesizer, accepted bonus-life output, safe-start/
destructive-stop integration, gameplay oscillator, and Raylib path.

## B. Starting state and authority

- Starting commit: `1ed4bee33052ad6508c170afa7cfef4039934875`
- Branch/tracking: `master` / `origin/master`
- Accepted production checkpoint: Levels 1-99; Level 99 terminal;
  Level 100+ unsupported.
- Scope: read-only investigation. No interactive game or MAME launch.
- The starting worktree already contained substantial tracked and untracked
  changes in source, tests, documentation, and AI-Logs. They were preserved.
- Audio-reference authority: `TEMP/Sounds/MAME-Pulse.wav` and
  `UserData/Screenshots/PulseWaveForm.png`, explicitly authorized by this task.
- ROM authority: the local Tempest disassembly's sound launcher, command
  decoder, and Block 3 command table.
- Current C# authority: the production source at task start.

Protected-reference checks:

| file | SHA-1 from `git hash-object` |
|---|---|
| `TEMP/Sounds/MAME-Pulse.wav` | `f4c29e0a530088e3261f15372d2ff1c2511995c8` |
| `UserData/Screenshots/PulseWaveForm.png` | `67d9fbf0fa812ae52adbebc261c4f49609d14fbe` |

## C. MAME reference analysis

### Container and decode

`MAME-Pulse.wav` is a RIFF WAV container carrying a 128 kb/s MPEG Layer III
stream, not PCM:

- 44.1 kHz;
- stereo;
- 82,944 decoded frames;
- 1.880816 seconds total.

The decoded stream has a nonzero recording baseline of approximately `0.930`.
The analysis inverted the meaningful event around that baseline and excluded
the leading/trailing silence. The initial transient near 20 ms was treated as
the stated recording pop, not as POKEY behavior.

### Meaningful event

- Strong stepped content begins at approximately 0.927 s in the file.
- Strong content returns to baseline at approximately 1.220 s.
- Strong-content duration is approximately **0.293 s**.
- A roughly **0.35 s** description remains consistent with inclusion of the
  low-level attack/termination transitions, as stated by Neal and shown by the
  approximately 0.35 s waveform crop. The encoded stream does not support a
  more exact perceptual boundary.

The total 1.881 s file duration is therefore not the sound duration.

### Envelope and spectrum

From the bounded `0.900-1.220 s` interval, after baseline inversion:

- peak deviation from baseline: approximately `0.408`;
- RMS deviation: approximately `0.146`;
- 1 ms mean-absolute envelope variation: coefficient of variation `0.655`;
- strongest finite-window envelope peak: about **30.3 Hz**, consistent with the
  ROM expectation of **30.76 Hz**;
- about 66% of measured FFT energy was below 100 Hz;
- about 29% was from 100-1000 Hz;
- about 4.46% was from 1-4 kHz;
- only about 0.30% was from 4-11 kHz.

The screenshot's short plateaus and sharply defined steps correspond to the
observed amplitude envelope. The structure is primarily amplitude modulation
through sequential POKEY volume levels, not noise gating.

## D. Current C# analysis

### Raw synthesis behavior

`TempestAudioPrograms.CreatePulsarRegisterUpdates` currently begins with
`AUDF=$02` and `AUDC=$01`, then writes odd volume values on every 6,144-clock
sequencer update.

Because all of those `AUDC` upper nibbles are zero:

- `VolumeOnly` is false;
- `PureTone` is false;
- `NotPoly5` is false;
- the output selects `poly17Output && poly5Output`.

The current `AdvanceChipClocks` path advances the polynomial states on every
1.512 MHz chip clock. It advances the frequency divider on the 28-clock
prescaler, but the polynomial output path does not consult the AUDF divider
before returning its result. Consequently the current Pulsar result has a
large broadband noise component, while the visible 30.8 Hz volume progression
is merely riding on top of it.

The LFSR clock/output semantics may merit independent future POKEY coverage,
but they are not required for the arcade Pulsar program: the ROM selects
`VOLUME_ONLY`, so the corrected Pulsar stream never exercises the polynomial
path.

### Filtering effects

The current final processing:

- averages native POKEY-clock samples into each 22,050 Hz frame;
- applies a 20 Hz high-pass/DC remover;
- applies 2 ms attack and 4 ms release only at the buffer edges;
- scales and clamps to PCM16.

For the first 350 ms of the exact current C# output:

- peak: `0.09604`;
- RMS: `0.02823`;
- FFT energy below 100 Hz: `68.22%`;
- 100-1000 Hz: `16.73%`;
- 1-4 kHz: `4.78%`;
- 4-8 kHz: `5.51%`;
- 8-11 kHz: `4.63%`.

The high-pass preserves the roughly 30.8 Hz envelope and does not remove the
high-frequency static. Filtering is therefore not the first-order cause.

An exact linked build of the production synthesizer with a temporary corrected
ROM volume stream, using the same filters and gain policy, measured:

- peak: `0.15030`;
- RMS: `0.05603`;
- below 100 Hz: `80.36%`;
- 100-1000 Hz: `17.69%`;
- 1-4 kHz: `1.59%`;
- 4-8 kHz: `0.26%`;
- 8-11 kHz: `0.08%`.

The temporary result is gain-different from the MAME reference and needs
manual loudness acceptance, but its spectral shape and stepped low-frequency
carrier explain the missing rattlesnake character.

### Playback behavior

The audio event policy itself is internally consistent:

- safe-phase entry starts one global voice;
- destructive-phase entry stops it;
- overlapping Pulsars do not stack voices;
- death/last-Pulsar cleanup stops playback;
- the generated buffer includes a 100 ms guard after the configured safe
  duration.

For the accepted C# Level 17 translation, the configured safe interval is
104 updates at 60 Hz, or 1.733 s. The supplied MAME recording cannot establish
phase alignment from duration alone, and the task correctly prohibits equating
the observed 0.35 s audio clip with the full safe phase. The waveform
measurement therefore does not justify reversing the current start/stop policy
or changing the accepted gameplay oscillator.

## E. ROM reconciliation

### Safe-phase Block 3

The launcher selected by `$CD02` copies the Block 3 pointer values `$65,$68`
into the POKEY 2 channel-2 command slots.

The sound sequencer increments those pointers by two before its table lookup.
Its odd-register path preserves the table command's upper nibble and applies the
command's low-byte delta to the low nibble. That decoding is essential:

| C# / ROM concept | decoded result |
|---|---|
| AUDF2 command | begins at `$B0`; subsequent command repetition decrements it |
| initial AUDC2 command byte | `$C8` |
| preserved odd-register upper nibble | `$D0` |
| emitted initial AUDC2 | `$D8` |
| update delta | `$02` |
| emitted cycle | `$D8,$DA,$DC,$DE,$D0,$D2,$D4,$D6` |
| audible volume nibble | `8,10,12,14,0,2,4,6` |
| distortion mode | `VOLUME_ONLY`; no poly5/poly17 output |
| sequencer step | 6,144 POKEY clocks = 4.063492 ms |
| modulation cycle | 32.511905 ms = 30.761719 Hz |

AUDF behavior is inaudible while `VOLUME_ONLY` is set. It remains relevant as
the correct ROM register stream and for faithful program tests, but changing
AUDF alone cannot fix the static sound.

### Agreement with MAME

- The measured MAME envelope has a broad peak around 30.3 Hz, agreeing with
  the ROM calculation at 30.76 Hz within finite-window resolution.
- The screenshot's eight-position stepped cycle matches changing POKEY volume
  values, including a sharp high-volume-to-zero reset.
- MAME has little 4-11 kHz energy, agreeing with volume-only steps rather than
  the current C# polynomial noise output.
- The one-global, phase-linked program remains ROM-backed.

Evidence classes:

- register addresses, block pointers, table command, update order, and volume
  mode: **ROM-BACKED**;
- 30.761719 Hz arithmetic: **ROM-BACKED calculation**;
- MAME duration/envelope/spectrum: **ARCADE-OBSERVED reference recording**;
- 22,050 Hz sample averaging, 20 Hz DC removal, edge envelope, and gain:
  **PROJECT TRANSLATION**;
- comparison of the MAME duration to a complete safe phase:
  **UNKNOWN / not established by this recording**.

## F. Prioritized causes

1. **Established defect: wrong ROM AUDC program.**
   - Evidence: ROM command decoder and MAME waveform both select volume-only
     stepped amplitude.
   - Contradiction: current C# selects noise.
   - Stage: raw synthesis input/program, not filtering.
   - Smallest correction: replace only the Pulsar register updates.

2. **Established current consequence: broadband polynomial carrier.**
   - Evidence: current `$0x` AUDC values and current output's 4-11 kHz share.
   - Stage: raw synthesis.
   - It fully explains the static-like perceptual failure.

3. **Not the root cause: box averaging, 20 Hz DC removal, or edge envelope.**
   - Evidence: replaying the ROM volume-only stream through those unchanged
     operations produced the stepped low-frequency result.
   - Risk remains around final gain, but not waveform identity.

4. **Playback/timing: no evidence of reversal.**
   - Safe-entry start and destructive-entry stop remain consistent with ROM
     control flow.
   - The 0.35 s recording cannot establish the C# phase boundary because the
     complete gameplay phase was not captured or aligned with the WAV.

## G. Recommended focused correction

The smallest justified implementation is:

1. Correct `CreatePulsarRegisterUpdates` to represent the ROM-decoded
   volume-only AUDC sequence beginning at `$D8`.
2. Represent the ROM AUDF stream beginning at `$B0` for program fidelity and
   test completeness, even though it is inaudible while volume-only is active.
3. Retain `CreatePulsarSafePcm`, one voice, 100 ms playback guard, and the
   existing phase start/stop integration.
4. Retain all shared output processing for the first candidate; assess final
   loudness only by Neal's listening comparison.
5. Do not alter the accepted bonus-life register program or waveform path.
6. Do not alter Pulsar gameplay timing.

Expected audible improvement: the static/noise bed is replaced by the ROM's
distinctive stepped 30.76 Hz rattling envelope.

Risk to bonus-life: none if only Pulsar register generation changes.

Risk to gameplay timing: none if no event, phase, collision, movement, or
oscillator code changes.

Main remaining audio risk: the existing 0.20 peak gain makes the corrected
temporary result louder than the current Pulsar PCM. Gain comparison should be
handled as manual acceptance, not speculative tuning during the register fix.

## H. Proposed validation

Add focused deterministic tests in a later authorized implementation:

1. Lock the ROM Pulsar AUDF command stream and update cadence.
2. Lock the exact AUDC sequence
   `$D8,$DA,$DC,$DE,$D0,$D2,$D4,$D6`.
3. Assert `VOLUME_ONLY` is set for every Pulse update and polynomial noise is
   never selected.
4. Measure an amplitude-envelope peak in a tolerance around 30.76 Hz.
5. Assert substantially lower 4-11 kHz energy than the rejected noise program.
6. Compare normalized MAME/C# envelope shape, step cadence, and broad spectrum;
   do not require byte-for-byte PCM equality.
7. Verify the raw constant plateaus survive averaging/DC removal with the
   expected low-frequency modulation.
8. Verify safe-entry start, destructive-entry stop, 100 ms guard, one global
   voice for multiple Pulsars, and last-Pulsar cancellation.
9. Verify accepted Pulsar oscillator/cycle/collision values are unchanged.
10. Lock the accepted bonus PCM or equivalent deterministic output so the
    bonus-life sound is unchanged.

Manual listening should compare the corrected candidate directly with
`TEMP/Sounds/MAME-Pulse.wav` and the waveform's approximately 0.35 s event,
while separately accepting loudness and C# phase duration.

## I. Repository status and validation

Investigation-only validation completed:

- parsed and decoded the authorized MAME MP3-in-WAV reference without
  modifying it;
- measured meaningful duration, envelope modulation, and spectral bands;
- inspected the authorized waveform screenshot;
- re-decoded the local ROM command table and sound sequencer;
- compiled an exact linked copy of `PokeyAudioSynthesis.cs` in session storage;
- rendered both the current 350 ms program and a temporary ROM volume-only
  program;
- compared numerical envelope and spectral characteristics;
- launched neither the interactive game nor MAME.

No automated product test suite was run because this milestone explicitly
prohibited implementation and permanent test changes. The temporary diagnostic
project is outside the repository.

Repository protection:

- no production source modifications attributable to this task;
- no test modifications;
- no dependency/package additions;
- no reference audio or screenshot modifications;
- no Git staging;
- no commit;
- no push.

The required prompt is saved at
`AI-Logs/Prompts/2026-12-21-pulsar-audio-rhythm-investigation-prompt.md`.
This report and that prompt are the only repository additions made for this
task.

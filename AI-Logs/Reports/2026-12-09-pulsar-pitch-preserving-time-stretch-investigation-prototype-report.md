# Pulsar Pitch-Preserving Time-Stretch Investigation and Temporary Prototype

Date: 2026-12-09

Task class: READ-ONLY production investigation + temporary ignored prototypes

Result: FINDINGS ESTABLISHED; no production solution or game/audio integration

Supersedes:
- The timing findings in `AI-Logs/Reports/2026-12-08-pulsar-audio-visual-destructive-boundary-waveform-duration-investigation-report.md` remain authoritative for source duration and the current waveform/pitch-rate mismatch.

Does not supersede:
- Existing Pulsar simulation, visual, and arcade-fidelity findings.
- Any future production implementation decision.

## 1. Executive result

The existing `--pulsar-audio-rate` diagnostic is ordinary resampling/pitch-rate control. It does not provide pitch-preserving time stretching. Raylib-cs 8.1.0 and native raylib 6.0 expose pitch APIs and raw PCM APIs, but no independent duration-control or pitch-preserving TSM API is established locally.

A local FFmpeg prototype established that pitch-preserving time-stretch is practical for this short electronic waveform. The useful comparison set is:

- original/control: 266.667 ms;
- 200 ms: 0.75x ordinary rate control and atempo/rubberband pitch-preserving alternatives;
- 400 ms: 1.5x ordinary rate control and atempo;
- 650 ms: stress case with ordinary rate control and atempo/rubberband.

A 133.333 ms and 333.333 ms set were also generated as additional proportions. The 266.667 ms baseline is byte-identical to the source and bypassed DSP.

## 2. Source WAV verification

The authoritative file was re-read and was not modified.

| Field | Verified result |
|---|---|
| Path | `sfx/pulse.wav` |
| SHA-256 | `7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16` |
| Byte size | 11,804 bytes |
| Frame count | 5,880 |
| Sample format | PCM signed 16-bit little-endian |
| Sample rate | 22,050 Hz |
| Channels | 1 mono |
| Exact duration | 5880 / 22050 = 266.666667 ms |

Using the prior threshold convention, absolute amplitude above 32 begins at frame 53 and ends at frame 5732, so meaningful content is approximately 257.596 ms.

## 3. Current `--pulsar-audio-rate` code path

1. [Program.cs](../../src/Tempest.Game/Program.cs:296) parses `--pulsar-audio-rate`.
2. [DebugController.cs](../../src/Tempest.Game/Debug/DebugController.cs:253) requires the value to be a finite positive invariant-culture float and requires `--start-level 200`.
3. The value is stored in `GameplayStartupConfiguration.PulsarPulseAudioRate`, including Level 200 recording metadata in [GameplayRecordingFile.cs](../../src/Tempest.Game/Debug/GameplayRecordingFile.cs:73).
4. Visible interactive startup passes it into `TempestGame`.
5. Headless playback restores the value from recording metadata and rejects command-line rate overrides.
6. [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:377) applies the rate only to the development-only Level 200 configuration.
7. [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:382) calls `ConfigurePlaybackRate(AudioEvent.PulsarPulse, rate)`.
8. [AudioSystem.cs](../../src/Tempest.Game/Systems/AudioSystem.cs:68) calls `Raylib.SetSoundPitch(voice, rate)` on every four Pulsar playback voices.

For rate 1.0, no transform or resampling is performed. The same loaded 5,880-frame sound is played at raylib's base pitch and its normal 266.667 ms duration.

Below 1.0, raylib playback is slower and nominally longer, with lower apparent pitch. Above 1.0, playback is faster and nominally shorter, with higher apparent pitch. The setting affects only Level 200 in the current implementation. It is not applied to production levels or to the shared 39-update/650 ms Pulsing model.

## 4. Raylib capability audit

- Raylib-cs package: 8.1.0.
- Package license metadata: Zlib.
- Raylib-cs README: package targets official raylib 6.0.
- Installed native Windows DLL: raylib 6.0.0.
- Installed API surface exposes:
  - `SetSoundPitch`;
  - `SetAudioStreamPitch`;
  - `LoadWaveSamples`;
  - `LoadSoundFromWave`;
  - `LoadAudioStream`;
  - `UpdateAudioStream`;
- No independent duration-control or pitch-preserving time-stretch API was found in the installed binding XML or README.
- Raw streaming is transport only; pitch-preserving TSM would require an algorithm or external DSP library.
- Raylib's alias support allows the same source to provide four voices, but does not add TSM semantics.

## 5. Source-waveform characterization

The source is a short mixed electronic pulse: predominantly transient/attack plus a sustained tonal or amplitude-modulated body rather than a simple pure sine or uniformly noise-like signal. The current whole-file bounded analysis found:

- peak magnitude: 7230;
- threshold-32 leading edge: frame 53;
- threshold-32 trailing edge: frame 5732;
- zero crossings: 225 for the source;
- coarse whole-file spectral dominant bin: 2.692 Hz in a 4096-point low-resolution metric;
- coarse spectral centroid: 1571.650 Hz.

The dominant FFT bin is not asserted as a fundamental frequency. It is a coarse stability indicator for this short, nonstationary electronic effect. Spectral centroid and zero-crossing behavior are more useful for obvious pitch movement than a claimed fundamental.

## 6. Prototype methods

### Method A: ordinary resampling/rate control

Temporary WAVs were generated with `asetrate=22050*playback-rate`, then resampled to 22050 Hz. This reproduces the coupled duration/pitch behavior of the current low-level raylib-style diagnostic.

### Method B: FFmpeg atempo

FFmpeg's `atempo` filter was used as the primary genuine pitch-preserving TSM method. It was selected as an established time-domain method already present in the local toolchain. This avoids implementing an unverified custom WSOLA or phase-vocoder algorithm.

The 650 ms atempo case required chaining two valid atempo stages because this FFmpeg build limits one stage to tempo 0.5-100.

### Optional Method C: Rubber Band

The local FFmpeg build also exposes `librubberband`. A 200 ms and 650 ms rubberband comparison were generated. This is an optional quality comparison, not a production dependency.

## 7. Temporary dependencies and licensing

- No repository package manifest or production project was changed.
- Temporary prototype used:
  - local FFmpeg 2026-02-26 gyan.dev build;
  - local libav atempo;
  - local librubberband in the same FFmpeg build;
  - temporary .NET 9 console analyzer.
- FFmpeg reports GNU GPL/enable-GPL configuration and GPL/LGPL licensing context. It is safe for temporary diagnostics but a future redistribution decision requires project-specific license review.
- Rubberband native support is only through the local FFmpeg build; no license metadata was inferred beyond the tool configuration.
- No NuGet package was added or installed.
- No installed NuGet audio package suitable for pitch-preserving TSM was found.
- No production redistribution result is claimed.

## 8. Generated candidates and duration accuracy

The following candidates are under `TEMP/Diagnostics/PulsarAudioTimeStretch/`.

| Candidate | Duration multiplier | Playback/rate multiplier | Requested ms | Actual ms | Frames | Absolute error | Error |
|---|---:|---:|---:|---:|---:|---:|---:|
| original | 1.0x | 1.0x | 266.667 | 266.666667 | 5880 | 0.000333 ms | 0.000125% |
| atempo 133.333 | 0.5x | 2.0x tempo | 133.333 | 133.333333 | 2940 | 0.000333 ms | 0.000250% |
| atempo 200 | 0.75x | 1.333333x tempo | 200.000 | 200.000000 | 4410 | 0.000000 ms | 0.000000% |
| atempo 333.333 | 1.25x | 0.8x tempo | 333.333 | 333.333333 | 7350 | 0.000333 ms | 0.000100% |
| atempo 400 | 1.5x | 0.666667x tempo | 400.000 | 400.000000 | 8820 | 0.000000 ms | 0.000000% |
| atempo 650 | 2.4375x | chained 0.5 x 0.820512 | 650.000 | 650.022676 | 14333 | 0.022676 ms | 0.003488% |
| rubberband 200 | 0.75x | 1.333333x tempo | 200.000 | 200.000000 | 4410 | 0.000000 ms | 0.000000% |
| rubberband 650 | 2.4375x | 0.410256x tempo | 650.000 | 650.022676 | 14333 | 0.022676 ms | 0.003488% |
| rate control 133.333 | 0.5x | 2.0x playback | 133.333 | 133.333333 | 2940 | 0.000333 ms | 0.000250% |
| rate control 200 | 0.75x | 1.333333x playback | 200.000 | 200.000000 | 4410 | 0.000000 ms | 0.000000% |
| rate control 333.333 | 1.25x | 0.8x playback | 333.333 | 333.333333 | 7350 | 0.000333 ms | 0.000100% |
| rate control 400 | 1.5x | 0.666667x playback | 400.000 | 400.000000 | 8820 | 0.000000 ms | 0.000000% |
| rate control 650 | 2.4375x | 0.410256x playback | 650.000 | 650.022676 | 14333 | 0.022676 ms | 0.003488% |

All outputs parse as mono 22,050 Hz 16-bit PCM. No clipping was detected. The generated candidates contain 133-14333 frames, matching the table.

## 9. Pitch/timbre stability

The atempo candidates retained spectral centroid much more closely than ordinary rate control:

| Candidate | Coarse centroid Hz | Relative to source |
|---|---:|---:|
| source 266.667 | 1571.650 | 0.0% |
| atempo 200 | 1636.472 | +4.1% |
| atempo 400 | 1583.967 | +0.8% |
| atempo 650 | 1545.470 | -1.7% |
| rubberband 200 | 1552.573 | -1.2% |
| rubberband 650 | 1582.661 | +0.7% |
| rate 200 | 1738.353 | +10.6% |
| rate 400 | 1062.944 | -32.4% |
| rate 650 | 645.868 | -58.9% |

Ordinary shorter 133.333 ms rate control raised the spectral centroid to 1879.714 Hz, while atempo remained 1613.035 Hz. Ordinary longer 400/650 ms output showed obvious low-pitch movement. This supports atempo/rubberband as genuine pitch-preserving mechanisms rather than ordinary resampling.

## 10. Audible-artifact risks

Likely atempo risks:

- repeated grain quality;
- transient smearing;
- reduced attack clarity;
- join or boundary artifacts;
- unusual tail or decay behavior;
- loss of tiny transient detail.

Rubberband may preserve transients differently but is less validated as a current local .NET integration candidate.

Ordinary rate control risks:

- obvious pitch-up for short outputs;
- obvious pitch-down for long outputs;
- timbre shift;
- unnatural character for 400 ms and especially 650 ms;
- no meaningful pitch-preserving benefit.

Quantitative analysis cannot replace listening. No DSP-induced clipping was found, and no NaN/Inf intermediate was involved in the WAV candidates.

## 11. Baseline factor-1 transparency

The 266.667 ms baseline is copied from `sfx/pulse.wav` byte-for-byte and is the SHA match for the source. It has no TSM processing and is the correct future fast path: target duration equal to 266.667 ms within a chosen tolerance should reuse/copy the source unchanged.

## 12. Small listening set

Neal should listen to, in this order:

1. `pitch-preserved/pulse-atempo-266.667ms.wav` or the original control;
2. `pitch-preserved/pulse-atempo-200.000ms.wav`;
3. `rate-control/pulse-ratecontrol-200.000ms.wav`;
4. `pitch-preserved/pulse-atempo-400.000ms.wav`;
5. `rate-control/pulse-ratecontrol-400.000ms.wav`;
6. `pitch-preserved/pulse-atempo-650.000ms.wav`;
7. `pitch-preserved/pulse-rubberband-650.000ms.wav`;
8. `rate-control/pulse-ratecontrol-650.000ms.wav`.

The 133.333 ms and 333.333 ms files are supplementary evidence. A final acceptance cannot be based on numerical analysis alone.

## 13. Future runtime architecture recommendation

Recommended: prepare one normal playable Raylib Sound per configured destructive-duration family at initialization or when configuration is resolved.

Conceptually:

1. load the authoritative source PCM;
2. if desired duration equals source duration, retain the source Sound unchanged;
3. otherwise pitch-preserve/stretch it once to the desired duration;
4. load the prepared PCM using `LoadSoundFromWave` or equivalent current API;
5. reuse that Sound for all later PulsarPulse events;
6. keep 4 or another bounded voice pool for the event;
7. never start per-Pulsar voices or loop a pulse.

This is preferable to real-time DSP because real-time AudioStream TSM would add scheduling, buffering, teardown, CPU, and deterministic-duration complexity without a demonstrated need.

Pre-generated assets are a fallback only if runtime preparation quality or licensing is unacceptable. They conflict more strongly with the preference to avoid asset proliferation.

## 14. Dynamic duration handling

A future API should accept the desired destructive-pulse duration and derive the TSM ratio:

`durationMultiplier = desiredDuration / sourceDuration`.

The production API should not expose an arbitrary pitch value. A semantic name such as `PulsarPulseDuration` is preferable.

The duration multiplier is not the playback/pitch rate. For duration X:

- playback-rate diagnostic: `sourceDuration / desiredDuration`;
- atempo tempo: `sourceDuration / desiredDuration`;
- baseline bypass: no processing when durations match within a fixed tolerance.

## 15. Future `--pulsar-audio-rate` disposition

The current diagnostic should remain unchanged during this investigation.

Eventually, the preferred disposition is to replace it with a target-duration diagnostic or deprecate it after pitch-preserving preparation exists. If retained temporarily, it should remain clearly labeled as a low-level pitch/rate A/B control and not as semantic pulse-duration configuration.

## 16. Later-level target range assessment

Production evidence establishes several relevant timing inputs:

- Level 17 uses PulseAccumulatorStep 1;
- Levels 65-99 use PulseAccumulatorStep 8;
- direct Level 200 candidate baseline uses 16 hazard updates and 72 cycle updates;
- ordinary 39-update and 181-cycle values remain project/diagnostic values, not established arcade targets.
- the 650 ms Level 200 destructive candidate is a stress case, not an accepted arcade duration.

A safe current material target range is therefore the prototypes' 133.333-650 ms range, but exact production destructive durations for implemented later levels remain unknown from the task evidence and were not retuned. The small prototype set was chosen to span likely shorter and longer durations while covering 266.667 ms as the baseline.

## 17. Semantic boundaries and click-free handling

No future implementation may tie collision or cycle state to audio completion. The required contract remains:

- one shared destructive pulse start -> one shared Pulsar sound start;
- destructive pulse active -> sound represents that pulse;
- destructive pulse end -> sound has reached semantic end;
- safe phase -> silence;
- next destructive pulse -> next one-time sound event.

The temporary candidates have clean file starts/ends. At production preparation, a tiny fade may be added solely to prevent a DSP-induced click. It must not silently crop meaningful source attack or alter the semantic end.

## 18. Validation and artifact state

- source SHA-256 and metadata rechecked;
- every candidate is parseable PCM RIFF/WAVE;
- all candidates are mono 22,050 Hz 16-bit PCM;
- no clipping samples detected;
- actual candidate durations recorded;
- no NaN/Inf processing intermediate was used;
- temporary prototype source and outputs are under `TEMP/Diagnostics/PulsarAudioTimeStretch/`;
- `.gitignore` ignores `/Temp/`, which covers the temporary `TEMP/` location on this Windows checkout;
- no candidate or analysis file is staged;
- no production source changed;
- no `AudioSystem` or gameplay code changed;
- no `pulse.wav` changed;
- no production dependency changed;
- no recording or Level 200 timing change was made.

## 19. Final Git/worktree state

Branch: `master`, tracking `origin/master`, HEAD unchanged at `f9ed24d`.

The substantial pre-existing tracked modifications and untracked files remain. This task added:

- the required prompt record:
  - `AI-Logs/Prompts/2026-12-09-pulsar-pitch-preserving-time-stretch-investigation-prototype-prompt.md`;
- this report:
  - `AI-Logs/Reports/2026-12-09-pulsar-pitch-preserving-time-stretch-investigation-prototype-report.md`;
- ignored temporary diagnostics and a temporary prototype analyzer under `TEMP/Diagnostics/PulsarAudioTimeStretch/`.

No staging, commit, or push occurred.

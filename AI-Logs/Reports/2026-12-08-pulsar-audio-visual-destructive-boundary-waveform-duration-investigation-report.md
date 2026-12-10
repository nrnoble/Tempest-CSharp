# Pulsar Audio / Visual / Destructive Boundary and Waveform-Duration Investigation

Date: 2026-12-08
Task class: READ-ONLY investigation
Result: FINDINGS ESTABLISHED; separate implementation authorization required

## Executive result

The current Pulsar mismatch is an uncoupled timing problem, not an independently
offset audio start. On Level 200, C# triggers `PulsarPulse` on the same fixed
simulation update that changes the shared `Pulsing` flag from false to true.
The WAV is 266.667 ms complete, or 257.596 ms of meaningful content under a
sample-amplitude threshold of 32. The shared visual/destructive pulse remains
active for 39 updates, or 650 ms at 60 Hz.

Consequently:

- The audio trigger and the visible/destructive start are nominally aligned.
- The complete WAV ends 383.333 ms before the hazard end.
- Meaningful WAV content ends 392.404 ms before the hazard end when leading
  silence is included from the trigger.
- The 71-109 pulse window and 181-call cycle are PROJECT TRANSLATIONS, not
  arcade-correct timing boundaries.
- The 266.667 ms WAV is not fitted to the Level 200 semantic pulse window.
- Raylib-cs 8.1.0 exposes `SetSoundPitch`, but the installed high-level API
  documentation exposes no independent duration/pitch control. Pitch and
  duration must be treated as coupled by `SetSoundPitch`; independent
  time-stretching is not established by the current API surface.

The first incorrect timing assumption is that the WAV asset duration and the
simulation pulse window are independent constants. For future correction,
simulation semantics should define the shared hazard window and audio presentation
should be a configured view of that same event, while device completion never
controls collision.

## Starting state and freshness

- Branch: `master`; upstream: `origin/master`.
- HEAD at investigation start: `f9ed24d`.
- Existing tracked modifications and untracked files were preserved.
- The authoritative prior report was rechecked:
  `AI-Logs/Reports/2026-12-08-pulsar-global-rhythm-destructive-pulse-reentry-safety-investigation-report.md`.
- No raw ROM copy was opened, hashed, or modified.
- No private scratchpad or protected gameplay screenshot/video/recording was
  inspected.
- No production source, test, WAV, durable document, or audio setting was
  changed.

The prior report remains current for these facts:

- C# uses one shared `PulsePhase`.
- C# uses one shared `Pulsing` flag.
- Visual and destructive eligibility consume that shared flag.
- Strict C# pulsing is phase 71-109.
- The 181-call cycle and 71/109 boundaries are PROJECT TRANSLATIONS.
- Lane flips are not yet coupled to the pulse clock.

## Neal's exact rhythm/audio observation

Neal supplied ARCADE-OBSERVED requirements:

- All active Pulsars share one global rhythm.
- The audible end is the player's learned cue that crossing is safe.
- At the cue, the visible and destructive pulse must also be over.
- Each affected lane must remain safe until the next pulse starts.

This report establishes the C# timing mismatch. It does not claim that the
projected 650 ms window is arcade-correct.

## Current Pulsar sound asset

The normal C# audio path resolves `AudioEvent.PulsarPulse` to `sfx/pulse.wav`
in `AudioSystem.Assets`.

The asset was inspected directly with Python's standard `wave` module. The file
was not modified.

| Field | Result | Evidence/confidence |
|---|---|---|
| Asset | `sfx/pulse.wav` | `AudioSystem.cs` exact mapping; HIGH |
| Container/format | PCM RIFF/WAVE | Header and `wave` parser; HIGH |
| Sample rate | 22050 Hz | WAV header; exact |
| Channels | 1 mono | WAV header; exact |
| Bit depth/sample format | 16-bit signed little-endian PCM | 2-byte samples, RIFF/WAVE parser; HIGH |
| Sample/frame count | 5880 frames | WAV header/frame count; exact |
| File duration | 266.6667 ms | `5880 / 22050`; exact for source |
| Peak sample magnitude | 7230 | Source amplitude inspection; exact |
| Audible threshold choice | absolute 32 on 16-bit signed samples | Analysis threshold; frame/channels combined by peak magnitude |
| Audible-content start | frame 53; 2.403 ms | Threshold 32; exact under selected threshold |
| Audible-content end | frame 5732 inclusive; 260.000 ms | Threshold 32; exact under selected threshold |
| Meaningful leading silence | 53 frames; 2.403 ms | Frames 0-52 below threshold |
| Meaningful trailing silence | 147 frames after last frame; approximately 6.667 ms | Frames above threshold end at 5732 |
| Meaningful audible-content duration | 5680 frames; 257.596 ms | `(5732 - 53 + 1) / 22050`; threshold 32 |

Threshold sensitivities were also checked:

| Absolute threshold | First sample | Last sample | Audible duration |
|---:|---:|---:|---:|
| 10 | frame 53; 2.403 ms | frame 5734; 260.091 ms | 257.913 ms |
| 32 | frame 53; 2.403 ms | frame 5732; 260.000 ms | 257.596 ms |
| 64 | frame 55; 2.494 ms | frame 5730; 259.864 ms | 257.415 ms |
| 128 | frame 57; 2.585 ms | frame 5729; 259.819 ms | 257.279 ms |
| 256 | frame 59; 2.676 ms | frame 5729; 259.819 ms | 257.188 ms |

The threshold choice does not change the central result: the complete waveform
and meaningful content are both far shorter than the C# Level 200 hazard window.

## Current audio playback path

1. `TempestGame.AdvancePulseClock()` increments `pulsePhase` by the configured
   `PulseAccumulatorStep` once for every active-play fixed update.
2. `Pulsing` becomes true for the strict range `pulsePhase > 70 && pulsePhase < 110`.
3. On the false-to-true edge, and only if at least one Pulsar exists, C# calls
   `audioEvents.Play(AudioEvent.PulsarPulse)`.
4. `AudioSystem.Play` maps the event to `pulse.wav`.
5. `AudioSystem` allocates four playback voices/aliases for the Pulsar event.
6. `Play` selects the first voice not currently playing and calls Raylib
   `PlaySound`; it does not select each Pulsar independently.
7. The rising-edge gate means one trigger per C# pulse-window entry.
8. The `PulsarPulse` trigger is ignored by `TempestGame` after playback begins;
   no completion is queried.
9. No `SetSoundPitch`, `SetSoundVolume`, or `SetSoundPan` call is made for
   `pulse.wav`.
10. Volume is Raylib default `1.0`, and pitch is Raylib default `1.0`.
11. Playback pitch/rate does not vary by level.

Overlapping retriggering is not currently possible on the normal strict
window: the window cannot become false and then true again without leaving
and re-entering the 181-call cycle. If playback continues because the game
is interrupted or the clock resets, only the rising edge creates a trigger.
Each Pulsar does not call audio independently.

The source does not query `IsSoundPlaying` for pulse completion and does not
use device completion to end `Pulsing` or destructibility.

## Exact Level 200 fixed-step pulse timing

Level 200 uses Level 17 effective gameplay parameters:

- Fixed update rate: 60 Hz.
- Nominal update duration: `1 / 60 = 16.6667 ms`.
- `PulseAccumulatorStep = 1`.
- Strict true range: phases 71-109.
- Cycle reset: after phase 180; the next 71 occurs 181 updates after the
  previous 71.

| Parameter | Updates | Nominal ms | Evidence |
|---|---:|---:|---|
| Pulse interval | 181 | 3016.667 | 181 fixed calls between starts |
| Hazard/visual duration | 39 | 650.000 | phases 71 through 109 inclusive |
| Safe interval | 142 | 2366.667 | 181 minus 39 |
| Complete audio duration | not simulation-windowed | 266.667 | WAV 5880 frames at 22050 Hz |
| Meaningful audio duration, threshold 32 | not simulation-windowed | 257.596 | frame range 53-5732 |

The strict end occurs at the update that advances from phase 109 to phase 110.
The next start occurs 181 updates after the prior start. No positive-duration
margin is hidden in the pulse predicate.

## Audio-versus-hazard boundary timeline

Pulse start is used as simulation update zero and nominal time zero.

| Boundary | Audio | Visual | Destructive | Difference |
|---|---:|---:|---:|---|
| Start | trigger update 0; 0 ms | update 0; 0 ms | update 0; 0 ms | zero |
| First meaningful sample | source command plus 53 frames; 2.403 ms nominal | n/a | n/a | audio content starts 2.403 ms after trigger |
| Meaningful audio end | 260.000 ms from trigger nominal | n/a | n/a | n/a |
| Complete WAV end | 266.667 ms from trigger nominal | n/a | n/a | n/a |
| Visible pulse end | n/a | end update 39; 650 ms | n/a | complete WAV 383.333 ms earlier |
| Destructive pulse end | n/a | n/a | end update 39; 650 ms | complete WAV 383.333 ms earlier |
| Next pulse starts | next trigger update 181; 3016.667 ms | update 181; 3016.667 ms | update 181; 3016.667 ms | aligned |

Exact audio device output remains UNKNOWN because raylib/mixer buffering is not
measured and no device timestamp was established statically.

The table above uses source/playback-command timing and fixed-step timing.
It does not claim microsecond audio-device precision.

## Quantified mismatch

- Audio trigger vs visual start: 0 updates / 0 ms.
- Audio trigger vs destructive start: 0 updates / 0 ms.
- Meaningful sample end vs visual end: audio ends 23.544 nominal updates earlier,
  or 392.404 ms under threshold 32.
- Meaningful sample end vs destructive end: the same result.
- Complete WAV end vs visual/destructive end: 23 updates earlier,
  383.333 ms.
- The WAV contains less than 7 updates of trailing meaningful length? The
  complete WAV is 16 source updates; the remainder is simulation-width mismatch.

Nominal fixed-step comparison is exact for the simulation boundaries. Audio
device timing can add unknown buffer/mixer latency.

## First incorrect timing assumption

Classification: **E. Other / decoupled systems**, with **A** and **C** relevant
when the two current durations are compared.

The directly established defect is that C# has a 650 ms shared simulation pulse
window and a 266.667 ms independent WAV that are not linked by semantic
duration. Triggering is aligned with the pulse start; the mismatch is at the
end.

Whether the C# 650 ms window is an arcade-correct Level 17 duration remains
UNKNOWN because 71/109 and the 181-call cycle are not established as
arcade boundaries. The 266.667 ms asset alone is too short for the current
hazard window. It is therefore not correct to label only the WAV or only the
C# window as defective without a separately authorized arcade target.

## Raylib playback-rate and pitch capability

The project uses Raylib-cs 8.1.0, which targets raylib 6.0 and is referenced
from `Tempest.Game.csproj`.

Installed binding documentation establishes:

- `Raylib.SetSoundPitch(Sound, float)`: set pitch for a sound; `1.0` is base.
- `Raylib.SetSoundVolume(Sound, float)`: set volume; `1.0` is max.
- `Raylib.PlaySound(Sound)` and `Raylib.IsSoundPlaying(Sound)`.
- `SetAudioStreamPitch` and stream volume/pan APIs also exist.

The high-level package XML does not document independent time-stretching.
The normal `SetSoundPitch` API is the relevant current API. In raylib's
pitch/resampling model, pitch changes are coupled to playback duration:
pitch above base accelerates playback and duration decreases; pitch below base
slows playback and duration increases.

Therefore:

- The complete WAV can be fit to a longer semantic duration using a lower
  playback-pitch multiplier.
- Pitch and duration are not independently controllable through the high-level
  `Sound` pitch API.
- No independent pitch-preserving time-stretch capability is established by
  the current package surface.
- `AudioStream` could process data, but no stream-processing implementation is
  present and no independent control would be obtained merely from setting
  stream pitch.

This result establishes no independent control; it does not establish whether
raylib internally performs a pitch-preserving or pitch-coupled resampling
detail beyond the API's pitch semantics.

## Level 200 candidate scaling

The candidate factor below is analytical; it was not applied.

Complete waveform target:

- Source duration: 266.667 ms.
- Target semantic hazard duration: 650 ms.
- Duration factor: `650 / 266.667 = 2.4375`.
- Raylib-cs pitch/pitch multiplier: `266.667 / 650 = 0.410256`.
- Expected pitch: approximately 41.0256% of base if pitch and duration are
  inversely coupled.
- This preserves the complete 5880-frame waveform through its full container
  duration and would make the full file end at the target 650 ms nominally.

Meaningful-content target, threshold 32:

- Source duration: 257.596 ms.
- Target: 650 ms.
- Duration factor: `650 / 257.596 = 2.523`.
- Pitch/pitch multiplier: `257.596 / 650 = 0.396302`.
- If scaled this way, meaningful content could end near 650 ms, but the full
  WAV would end later, around 673 ms, and leading/trailing silence would also
  be stretched.

Using the full WAV factor is preferable for a semantic audio endpoint: it
preserves all source samples and makes the container end coincide with the
hazard end. Under that factor:

- First meaningful sample nominally occurs at 53 * 2.4375 / 22050 = 5.862 ms.
- Last threshold-32 meaningful sample nominally occurs at
  `5732 * 2.4375 / 22050 = 633.75 ms`.
- Meaningful content may therefore end about 16.25 ms before the hazard,
  depending on amplitude-threshold interpretation and device latency.

This is a lower-fidelity pitch change if accepted as coupled pitch.

## Correction approaches

| Candidate | Complete waveform preserved | Duration controllable | Pitch independently controllable | Complexity | Recommendation |
|---|---|---|---|---|---|
| `SetSoundPitch` / coupled pitch | Yes | Yes | No | Low | Preferred first candidate if pitch change is acceptable and the target is a timing correction |
| Per-timing-family pre-generated WAV, offline pitch-preserving time stretch | Yes | Exact as asset timing | Yes by generation | Medium | Preferred if coupled pitch is unacceptable |
| PCM resampling/custom mixing | Yes | Yes | Maybe, but not without pitch-processing design | High | Not preferred for first correction |
| `AudioStream` processing | Yes | Yes | Yes only with additional DSP/time-stretch implementation | High | Defer unless assets cannot cover timing families |
| Stop or clip playback at pulse end | No | Yes for stopping | Not relevant | Low | Rejected; it discards preferred complete waveform behavior |

Pre-generated per-family assets could preserve original pitch and exact timing,
but they add asset-generation/maintenance obligations. There is no established
need for runtime DSP; the installed high-level API cannot independently preserve
pitch, so offline variants are the simplest preserve-pitch alternative.

## Timing-family architecture recommendation

Add a typed Pulsar timing configuration with independent fields:

- pulse interval;
- shared hazard duration;
- flip cadence;
- flip/pulse relationship;
- audio playback treatment;
- audio pitch/rate treatment.
- audio asset variant or offline time-stretch family, if used.

The Level 17/200 concrete family should remain independent from later blocks.
The configuration must support distinct:

- 17-32 timing;
- 33-64 timing;
- 65-80 timing;
- 81-99 timing, only where already supported or separately investigated.

Later family values must not be inferred from Level 200. A pulse accumulator
step, lane-flip interval, and pulse-window duration should be separate
configuration concepts rather than deriving one from another.

The future shared simulation state should preferably be:

**Shared Pulsar Hazard Window**

It should drive:

- visible white-lane and glyph presentation;
- destructive lane eligibility;
- the shared audio-start event;
- the semantic audio-end target.

It must not query raylib playback completion.

## Relationship to the flip/pulse issue

Current C# lane flips and the pulse clock remain independent. An eventual
flip-to-pulse correction should:

1. complete or establish the lane flip event;
2. start one shared hazard window;
3. trigger one shared audio event;
4. drive all Pulsars from the same shared state;
5. end visual, destructive, and audio-semantic boundaries together;
6. start the quiet/safe interval.

This investigation does not implement that correction.

## Re-entry safety

**DIRECTLY ESTABLISHED:** The C# visual/destructive window ends 383.333 ms
after the complete WAV ends, and the meaningful signal is even earlier by
threshold-dependent analysis.

**INFERENCE:** This mismatch can plausibly contribute to Neal perceiving that
the rhythm cue has entered the safe interval while C# still considers an
eligible Pulsar lane destructive. That conclusion requires manual gameplay
confirmation and does not prove a post-death re-entry defect.

Resolving audio alignment alone does not establish re-entry grace or solve
post-death movement safety.

## Required conclusion answers

1. **Current Pulsar sound:** `sfx/pulse.wav`.
2. **Exact source duration:** 5880 frames / 22050 Hz = 266.667 ms.
3. **Meaningful audio duration:** 257.596 ms for threshold 32; threshold choice
   is an analysis parameter.
4. **Current trigger:** on the first C# update entering `Pulsing`, when phase
   rises above 70 and at least one Pulsar exists.
5. **Level 200 visible/destructive duration:** 39 updates / 650 ms in the
   current strict 71-109 translation.
6. **Current quiet/safe interval:** 142 updates / 2366.667 ms before the next
   181-call-cycle pulse start.
7. **End mismatch:** complete WAV 383.333 ms earlier; threshold-32 meaningful
   content 392.404 ms earlier, with the exact safe boundary also affected by
   interpretation and device buffering.
8. **Primary mismatch:** an uncoupled simulation-window and waveform-duration
   design. It is not a trigger-offset defect. The C# 71-109 window remains an
   unverified translation, so final arcade target duration is UNKNOWN.
9. **Can the current API fit it:** yes, `SetSoundPitch` can lower pitch to
   change duration, but the WAV also becomes lower-pitched.
10. **Pitch effect:** coupled slow-down is analytically -41.0256% of base
    playback pitch for the complete-650-ms target.
11. **Independent correction:** no independent pitch-preserving time-stretch is
    established in the current high-level API.
12. **Preferred simple alternative:** try lower-pitch/coupled playback first
    only if Neal accepts the pitch change; otherwise use pre-generated
    per-family WAV assets created offline with pitch-preserving time-stretch.
13. **Future configuration:** separate hazard duration, interval, flip cadence,
    flip/pulse relation, and audio playback treatment per timing family.
14. **Implement first after review:** the smallest separately authorized step
    should add a shared semantic pulse/hazard window and configure the Level
    200 waveform treatment. It should not clip or stop the WAV, and should not
    make collision depend on device playback completion.

## Evidence classifications

- `ARCADE-OBSERVED`: Neal's rhythm and end-cue requirements.
- `PROJECT TRANSLATION`: current 71-109 window and 181-call oscillator.
- `ROM-BACKED`: prior report's global pulse storage concept and known family
  distinctions where the local disassembly supports them.
- `DEVELOPMENT-ONLY`: Level 200 and its isolated diagnostic values.
- `INFERENCE`: post-death perceptual consequence of the end mismatch.
- `UNKNOWN`: exact actual raylib device output timing and arcade Level 17
  650 ms equivalence.

## Implementation recommendation

No correction was implemented. The next implementation, after separate
authorization, should preferably:

1. Make simulation define a shared hazard window.
2. Centralize the Pulsar pulse audio trigger as a semantic one-per-window event.
3. Configure Level 200 audio scaling as a presentation setting, not a collision
   setting.
4. Preserve the complete WAV or replace it with an offline pitch-preserving
   family variant.
5. Keep `Pulsing` and destruction tied to simulation state.
6. Add mechanism tests for trigger alignment, hazard duration, and safe interval.
7. Keep arcade target duration/manual acceptance separate from source timing
   measurements.

## Files and Git state

Created:

- `AI-Logs/Prompts/2026-12-08-pulsar-audio-visual-destructive-boundary-waveform-duration-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-08-pulsar-audio-visual-destructive-boundary-waveform-duration-investigation-report.md`

No source, test, asset, configuration, durable specification, or git index
change was made. The existing worktree modifications were preserved.

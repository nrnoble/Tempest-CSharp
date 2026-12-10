# Pulsar Pitch-Preserved Listening and Production-Method Selection

Date: 2026-12-09

Task class: TEMPORARY-ARTIFACT LISTENING PREPARATION + READ-ONLY PRODUCTION-METHOD SELECTION

Result: LISTENING SET PREPARED; MANUAL AUDIBLE METHOD SELECTED - ATEMPO; NO PRODUCTION INTEGRATION

## 1. Prototype artifact verification

The existing temporary prototype directory
`TEMP/Diagnostics/PulsarAudioTimeStretch/` was present and its recommended
comparison files were copied without regeneration.

The ListeningSet directory contains 9 WAV files and 1 README, with no additional
files.

## 2. Source WAV SHA verification

Verified `sfx/pulse.wav`:

- SHA-256: `7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`
- Frames: 5,880
- Sample rate: 22,050 Hz
- Channels: 1 mono
- Format: signed 16-bit little-endian PCM
- Duration: 266.666667 ms

The SHA matches the authoritative prototype source information and the
previous investigation report. The source file was not modified.

## 3. Exact ListeningSet contents

| File | SHA-256 | Prototype source |
|---|---|---|
| `01-original-266.667ms.wav` | `7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16` | Root `pulse-original-266.667ms.wav` |
| `02-atempo-200ms.wav` | `F68CF0BC419E22C15C351CF5445762B9EC0795EA43FA1AECECCD7FA94B2E261B` | `pitch-preserved/pulse-atempo-200.000ms.wav` |
| `03-ratecontrol-200ms.wav` | `2C0AA3462F4AE39AA1723C29CBA8182B6B62AEC5F78D9F3EE648CBC60306874D` | `rate-control/pulse-ratecontrol-200.000ms.wav` |
| `04-atempo-400ms.wav` | `FD04565F79F1C10663F96842484AC2A4F5F3E6DB75D11DFBFCD9BBBAF7D69B5A` | `pitch-preserved/pulse-atempo-400.000ms.wav` |
| `05-ratecontrol-400ms.wav` | `EE27011612A80AB2C032955B064B3475D295326A927715E1A17C2E1F3E960561` | `rate-control/pulse-ratecontrol-400.000ms.wav` |
| `06-atempo-650ms.wav` | `2C1D0F3BC5B079B67733454715E2A26F939E71CAD06B11A2A3F11B6DB7861FB8` | `pitch-preserved/pulse-atempo-650.000ms.wav` |
| `07-rubberband-650ms.wav` | `2499D18986E6F44547E102061A64A7562B0E9595290AA00016574E8E5659D91E` | `pitch-preserved/pulse-rubberband-650.000ms.wav` |
| `08-ratecontrol-650ms.wav` | `707EE657132C0179EBA33CD32E65A9057A9994C66C0EC9716562AE411D485967` | `rate-control/pulse-ratecontrol-650.000ms.wav` |
| `09-atempo-133.333ms.wav` | `5B332A1FDC3B970257F657C48203CDE9796BCBF5A75C00B8F2395C5B10917843` | `pitch-preserved/pulse-atempo-133.333ms.wav` |

All listening WAV copies were verified against their prototype source by SHA-256.
The 133.333 ms atempo candidate was included because it provides a useful
aggressive-compression comparison without making the set large.

## 4. Listening README contents and purpose

The listening manifest is at
`TEMP/Diagnostics/PulsarAudioTimeStretch/ListeningSet/README.txt`.

It lists only method, target duration, pitch-preservation intent, and comparison
purpose for each numbered file. It does not label any candidate as correct,
best, or bad.

## 5. Manual listening status

**SUPPLIED**

Neal reported: "atempo method seems to be the best."

This establishes atempo as the currently preferred audible method among the
listening set. It does not establish every candidate duration as acceptable,
and it does not authorize production implementation or selection of a runtime
library.

## 6. Credible managed .NET TSM candidates

### SoundTouch.Net 2.3.2

- Package/source: https://www.nuget.org/packages/SoundTouch.Net/2.3.2
- Repository: https://github.com/owoudenberg/soundtouch.net
- License explicitly documented: LGPL-2.1
- Dependency model: complete C# rewrite; no native SoundTouch dependency
- TSM API: explicit time-stretch, pitch-shift, and playback-rate routines
- Offline/in-memory support: repository describes stream-style processing and
  floating-point mono/stereo PCM support; prepared buffers can be processed
  offline if the API is driven by in-memory samples
- .NET compatibility: NuGet lists .NET Core 2.1, .NET Standard 1.1, .NET
  Framework 4.5 and computed compatibility through .NET 9
- Activity indicators: NuGet reports 98,591 downloads; repository shows 92
  stars, 20 forks, and 58 commits

This is the strongest credible managed candidate for no-native-dependency
offline preparation.

### TokenVector.Audio 1.2.1

- Package/source: https://www.nuget.org/packages/TokenVector.Audio/1.2.1
- Repository/project URL: not independently verified beyond package metadata
- License: the package page does not explicitly state a license in the fetched
  metadata
- Dependency model: package claims pure managed CIL and no external dependencies
- TSM API: package documentation advertises a WSOLA time-stretch/pitch module
- Offline/in-memory support: package claims PCM and audio buffer modules, but
  public package documentation reviewed here does not establish a sufficiently
  clear mono float/PCM16 offline processing contract
- .NET compatibility: .NET 8 and .NET Framework 4.8 targets
- Activity indicators: 508 total downloads and 4 versions

This is not a current production candidate until licensing, API stability,
input/output contract, and implementation maturity are independently established.

### RubberBandSharp 0.0.6

- Package/source: https://www.nuget.org/packages/RubberBandSharp/0.0.6
- Repository: https://github.com/mikeoliphant/RubberBandSharp
- License explicitly documented: GPL-2.0-or-later for package metadata
- Dependency model: native wrapper around the Rubber Band library
- TSM API: mono/stereo stretcher classes
- Offline/in-memory support: wrapper documentation provides input buffers and
  output retrieval suitable for preparation, subject to native deployment
- .NET compatibility: .NET 8 compatible, with computed .NET 9 compatibility
- Activity indicators: NuGet reports 2.2K total downloads, latest release
  2024-11-14, and a 3-star repository

This is a native alternative, not a managed-only solution.

No other credible package found in the NuGet searches established an explicit,
documented TSM API, license, and offline mono-PCM contract.

## 7. License and dependency summary

- SoundTouch.Net: managed C#; LGPL-2.1; no native wrapper dependency is claimed.
- RubberBandSharp: native Rubber Band wrapper; GPL-2.0-or-later package/license.
- `rubberband-sharp` 1.0.0: netstandard2.0; native Rubber Band wrapper; explicit
  NuGet/package licensing could not be established completely from the fetched
  public package metadata, and the source repository URL returned unavailable,
  so it is not recommended.
- TokenVector.Audio: package claims no external dependencies, but no explicit
  license was established in reviewed public metadata.

No license inference is made for packages lacking explicit public metadata.

## 8. Internal WSOLA feasibility

A narrowly scoped internal WSOLA for this single 22.05-kHz mono effect is
technically feasible, but it is not trivial maintenance-free DSP:

- implementation: frame windowing, overlap-add or SOLA segment search, window
  correlation, overlap blending, duration/ring-tail handling;
- required tests: exact baseline bypass, ratio accuracy, mono 16-bit/float
  round-trip, 133.333-650 ms duration range, clipping, denormal/determinism,
  attack/tail behavior, fixed-seed/reproducibility;
- maintenance: window/overlap tuning and artifact diagnosis become project-owned;
- quality risk: a single short transient/electronic waveform may be easier than
  speech/music, but WSOLA quality still depends heavily on frame and search
  parameters;
- test burden: numerical tests alone cannot establish audible acceptability.

Repeatedly solving general DSP is not justified if a maintained managed library
fits the narrow offline use.

## 9. Native-library alternative

Rubber Band and the wrapper packages provide established time-stretch and pitch
preservation:

- packaging complexity: ship a native Windows DLL and wrapper/PInvoke package;
- license: GPL-2.0 in the official repository/wrapper package metadata; a
  commercial license may be relevant outside GPL distribution terms;
- deployment: Windows x64/native binary selection and build/copy rules become
  part of deployment;
- quality: may provide good transient and sustained-body behavior, but the
  listening result is still authoritative;
- maintenance: native ABI and binary updates add failure modes.

The native route is viable but less aligned with a managed-only, simple
deployment preference.

## 10. Build-time/offline preparation alternative

Generating family-specific WAV assets during build/development is operationally
simple:

- no runtime DSP dependency;
- no runtime CPU cost;
- one prepared Raylib Sound per known duration;
- assets must be generated or regenerated when the source or algorithm changes;
- asset proliferation conflicts with Neal's stated preference;
- only finite family durations can be covered;

It is a strong fallback if library-based preparation quality or licensing is
unacceptable. It is not preferred while runtime preparation can generate the
small family set once.

## 11. Recommended architecture after listening

**Prepare once, play many times** remains the preferred production architecture,
conditional on a listening-selected method:

1. resolve semantic target duration;
2. compare it with source duration within a documented tolerance;
3. use the original source PCM unchanged on the baseline bypass;
4. otherwise stretch once using the selected managed/native algorithm;
5. create one normal Raylib `Sound` from prepared PCM;
6. reuse a bounded voice alias pool;
7. play the ordinary Raylib sound at normal pitch/rate;
8. perform no DSP during pulse events.

If Neal selects ordinary rate control, no TSM is required; but it would preserve
the established coupled pitch/duration behavior rather than the pitch-preserving
goal.

Neal has selected the atempo method as preferable. Managed SoundTouch.Net is
therefore the leading no-native-dependency candidate to evaluate in a future
implementation. This is not a claim that SoundTouch.Net will exactly reproduce
FFmpeg atempo quality; equivalence would require a separate implementation
prototype and listening comparison.

Rubber Band remains a native/build-time alternative only if the managed
atempo-compatible route is unsuitable.

## 12. Baseline bypass

The source is exactly 266.666667 ms. Future configuration should use a
documented tolerance and bypass processing when target duration approximately
equals source duration:

- do not process samples;
- load/use the original `pulse.wav` unchanged;
- preserve exact Level 17/200 baseline behavior.

The tolerance must be recorded before implementation and must not alter
simulation timing.

## 13. Duration-based future API recommendation

The future game-facing API should expose a semantic duration:

- `PulsarPulseDuration`
- or an equivalently clear duration property.

The preparation layer derives:

`durationRatio = targetDuration / sourceDuration`

It must not require designers to calculate inverse playback rate. `--pulsar-audio-rate`
should be treated only as a temporary coupled pitch/rate diagnostic unless it
is explicitly replaced by a duration-based control.

## 14. Treatment of `--pulsar-audio-rate`

The prior investigation established that this option is ordinary Raylib
pitch/rate control. It should remain unchanged until a future authorized
production implementation replaces or deprecates it.

Future semantic duration configuration must not be implemented as a remapping
of this diagnostic's pitch value. If retained, it must remain clearly labeled
as a development-only low-level control.

## 15. Deterministic recording/playback implications

TSM must not affect fixed-step simulation or become PCM data in recording files.

Future recordings should preserve:

- selected semantic pulse duration;
- event timing;
- prepared-audio configuration identity;

Playback may select/reprepare the same deterministic presentation configuration
for the target duration. Recording PCM bytes or runtime DSP state is not required.

## 16. Future-family scalability

The preparation architecture supports target durations across the prototype
range of approximately 133.333 ms through 650 ms if the algorithm is tested for
that range. This report does not assert that every duration occurs in production
or establish later-level timing targets.

One prepared Sound per active duration family is bounded and avoids
per-Pulsar allocation or real-time processing.

## 17. Procedural-synthesis note

The existing pulse is a short, mixed electronic transient/sustained waveform,
not a simple pure tone. It may be practical to synthesize a future stylized
replacement, but current evidence does not establish a simple parameterized
equivalent. Procedural synthesis is deferred and is not the current TSM solution.

## 18. Production code, asset, and dependency changes

No production source changed during this task:

- `sfx/pulse.wav` unchanged;
- no `AudioSystem` or Pulsar production code changed;
- no Level 17 or Level 200 production behavior changed;
- no recording format changed;
- no production dependency manifest or package changed.

## 19. Temporary artifacts and Git state

The listening set and README are under `TEMP/Diagnostics/PulsarAudioTimeStretch/`,
which is ignored by the repository `/Temp/` ignore rule.

The substantive prompt and report were created under `AI-Logs/`.

No staging, commit, or push was performed.

Final worktree state remains the pre-existing dirty worktree with the additional
current AI-Log pair and ignored listening artifacts. Existing modified production
paths and untracked files were not cleaned or changed as part of this task.

## 20. Validation

- Source SHA-256: PASS
- Existing recommended prototypes present: PASS
- Listening WAV copies match prototype SHA-256: PASS
- Listening WAV files parse as PCM16 mono 22.05-kHz: PASS
- ListeningSet intended file count: PASS (9 WAV, 1 README)
- Temporary ListeningSet ignored: PASS
- No source asset changed: PASS
- No production source/dependency manifest changed: PASS
- `git diff --check`: PASS
- Manual listening: SUPPLIED - Neal reported that atempo seems to be the best
- No staging/commit/push: PASS

# Level 200 2000-ms Cycle + SoundTouch Pitch-Preserved Prototype Report

Date: 2026-12-09

## Executive summary

- Changed only the omitted-option/default Level 200 candidate total cycle from 72 updates (1200 ms) to 120 updates (2000 ms).
- Retained the 16-update hazard default and 1.0 audio-rate default.
- The 60 Hz fixed-step values are 120 / 16 / 104 updates.
- Created a temporary SoundTouch.Net 2.3.2 prototype outside production projects and generated 200, 400, and 650 ms candidates.
- Did not integrate SoundTouch into production, change AudioSystem, or change authoritative audio.
- Manual listening and production suitability remain pending Neal.

## Part A: Level 200 calibration

Neal's new working DEVELOPMENT-ONLY manual calibration is a 2000 ms total Pulsar cycle with an approximately 266.667 ms destructive interval. This report does not characterize 2000 ms as arcade-exact.

The existing ms-to-update conversion path rounds at 60 updates/second:

- 2000 ms * 60 / 1000 = 120 updates
- 266.667 ms * 60 / 1000 = 16.00002, rounding to 16 updates
- effective safe interval = 120 - 16 = 104 updates
- effective safe milliseconds = 104 / 60 * 1000 = 1733.333 ms

Source changes:

- `PulsarCycleCandidateBaselineUpdates` changed from 72 to 120.
- Level 200 tests now assert 120/16/104 for omitted options.
- Added explicit 2000 ms parser coverage.
- Updated two former 72/56 cycle assumptions in the Level 200 diagnostic suite.
- Recording metadata behavior was not changed. Explicit 72-cycle/36-hazard recording fixtures remain explicit historical inputs and continue restoring recorded values.

Protected behavior was not changed: mixed Level-17 enemy reuse, actor maxima, safe-cycle admission, below-rim eligibility, lateral-transition exclusions, yellow/white pulses, unsafe-lane alternation, rim suppression, deformation, movement, death/re-entry, identity accounting, and the destructive-start audio trigger boundary.

## Validation

- Focused Level 200 timing and playback tests: PASS, 137/137.
- Level 17 focused tests: PASS, 25/25.
- Full solution suite: PASS, 2660/2660.
- Fresh non-incremental Release build: PASS, 0 warnings, 0 errors.
- `git diff --check`: PASS.
- Recording/playback explicit 72-update round-trip coverage: PASS in the focused suite.

## Manual Level 200 handoff

Run:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Omitted-cycle-default command after the default change:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Manual timing status: working calibration, subject to later fine tuning. No 2000 ms arcade-exact claim.

## Part B: SoundTouch.Net package verification

Verified public package metadata from nuget.org:

- Package ID: `SoundTouch.Net`
- Selected version: `2.3.2`
- Package source: nuget.org
- Explicit license: LGPL-2.1-or-later
- Framework compatibility: package metadata reports .NET Standard 1.1/2.0/2.1, .NET Core 2.1, .NET Framework 4.5/4.6.1, and computed net5.0 through net10.0 compatibility
- Repository/source: https://github.com/owoudenberg/soundtouch.net
- Dependency model: managed package with normal NuGet dependencies for applicable target frameworks; package analysis found no native-library payload requirement

No previous report facts were found to materially conflict with the 2.3.2 stable package metadata.

## Temporary prototype

Location: `TEMP/Diagnostics/PulsarAudioTimeStretch/SoundTouchPrototype/SoundTouchPrototype/`

The project contains only a temporary PackageReference to `SoundTouch.Net` 2.3.2. It was not added to production projects or manifests.

Configuration used:

- Mono PCM
- 22050 Hz
- `Channels = 1`
- `SampleRate = 22050`
- `Rate = 1.0`
- `Pitch = 1.0`
- `Tempo = sourceFrames / targetFrames`
- No pitch shift or rate compensation was applied
- Default settings were used; no sequence/window/overlap override was applied

## Source verification

The source WAV SHA-256 is:

`7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`

The source check passed before processing. The 266.667 ms baseline was copied directly and is byte-identical to `sfx/pulse.wav`.

## Generated candidates

- 200 ms: 4410 frames, 200.000000 ms, error 0.000000 ms
- 400 ms: 8820 frames, 400.000000 ms, error 0.000000 ms
- 650 ms: 14332 frames, 649.977324 ms, error -0.022676 ms

The 650 ms tail difference was left naturally produced; no meaningful signal was cropped.

No 133.333 ms stress candidate was added because it was not needed to establish the requested 200/400/650 comparison.

## Quantitative analysis

No clipping was found in the generated candidates.

- Original 266.667: centroid 1571.650 Hz
- atempo 200: centroid 1636.472 Hz
- SoundTouch 200: centroid 1712.776 Hz
- atempo 400: centroid 1583.967 Hz
- SoundTouch 400: centroid 1593.663 Hz
- atempo 650: centroid 1545.470 Hz
- SoundTouch 650: centroid 1588.007 Hz

Numerical similarity is reported only as bounded analysis, not as an audible-acceptance result.

## Listening set

Created:

`TEMP/Diagnostics/PulsarAudioTimeStretch/SoundTouchListeningSet/`

Contents:

- 01-original-266.667ms.wav
- 02-atempo-200ms.wav
- 03-soundtouch-200ms.wav
- 04-atempo-400ms.wav
- 05-soundtouch-400ms.wav
- 06-atempo-650ms.wav
- 07-soundtouch-650ms.wav

The neutral README documents the method and intended pitch preservation only.

## Manual acceptance

SoundTouch listening status: **PENDING**.

Neal should judge, independently for each duration:

- whether it still sounds like the same Pulsar sound;
- pitch/character stability;
- whether atempo is noticeably better;
- grain/repetition artifacts;
- attack/tail degradation;
- gameplay acceptability.

No production suitability or audible preference is inferred from package or quantitative results.

## Production boundary

- No production dependency was added.
- No production project changed.
- No AudioSystem change occurred.
- No `sfx/pulse.wav` replacement occurred.
- No semantic duration configuration was implemented.
- No runtime DSP integration occurred.
- `--pulsar-audio-rate` remains unchanged.

## Final Git state

- Current branch: master
- Tracking: master...origin/master
- No staging, commit, or push was performed.
- Temporary artifacts and package cache are under TEMP or the user NuGet cache.
- The temporary prototype project remains outside production source manifests.
- Existing unrelated dirty work and untracked files were preserved.

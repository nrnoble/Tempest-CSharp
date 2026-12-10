# Pulsar Pitch-Preserved Audio Listening Acceptance and Production-Method Selection

## FAIL-CLOSED PRECHECK

Read this entire task before any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the check fails, STOP before repository/project action.

Read and follow the current local project instructions.

# Task class

**TEMPORARY-ARTIFACT LISTENING PREPARATION + READ-ONLY PRODUCTION-METHOD SELECTION.**

Do not integrate time stretching into Tempest yet.

Do not modify:

- AudioSystem production playback;
- Level 17;
- Level 200;
- Levels 1–99;
- Pulsar timing;
- recording format;
- `sfx/pulse.wav`;
- production project dependencies.

Do not stage, commit, or push.

# Purpose

The previous prototype established that pitch-preserving time-scale modification is technically practical for the existing Pulsar sound.

The remaining questions are:

1. Which pitch-preserving prototype sounds most natural to Neal?
2. What artifacts, if any, become unacceptable as the duration moves away from the 266.667 ms source?
3. After Neal's listening judgment, what production implementation can reproduce the selected behavior without requiring FFmpeg as a runtime dependency?

Do not make the algorithm-selection decision from numerical metrics alone.

# Authoritative previous findings

Use:

`AI-Logs/Reports/2026-12-09-pulsar-pitch-preserving-time-stretch-investigation-prototype-report.md`

Current established facts include:

- source `sfx/pulse.wav` = 5,880 mono PCM16 frames at 22,050 Hz;
- source duration = 266.666667 ms;
- Level 17/Level 200 current candidate hazard closely matches that duration;
- `--pulsar-audio-rate` maps to ordinary Raylib pitch/rate control;
- rate 1.0 plays the original waveform unchanged;
- rate below/above 1.0 changes both duration and perceived pitch;
- installed Raylib high-level APIs do not establish independent pitch-preserving duration control;
- FFmpeg `atempo` successfully generated pitch-preserved duration candidates;
- local FFmpeg Rubber Band support generated additional comparisons;
- production integration was intentionally not performed.

Do not repeat the full investigation.

# Phase 1: verify prototype artifacts

Verify the existing temporary prototype directory:

`TEMP\Diagnostics\PulsarAudioTimeStretch\`

Confirm the recommended listening files still exist and remain parseable.

Do not regenerate them unless a file is missing or invalid.

Verify the source WAV SHA remains:

`7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`

If the source SHA differs, STOP and report the conflict before creating/comparing anything.

# Phase 2: create an easy listening package

Create a small ignored listening directory:

`TEMP\Diagnostics\PulsarAudioTimeStretch\ListeningSet\`

Copy only the most useful comparison files into it using simple numbered names.

Preferred set:

`01-original-266.667ms.wav`

`02-atempo-200ms.wav`

`03-ratecontrol-200ms.wav`

`04-atempo-400ms.wav`

`05-ratecontrol-400ms.wav`

`06-atempo-650ms.wav`

`07-rubberband-650ms.wav`

`08-ratecontrol-650ms.wav`

Also include the 133.333 ms pitch-preserved candidate only if it materially helps judge aggressive compression:

`09-atempo-133.333ms.wav`

Do not add dozens of variants.

The goal is easy listening, not artifact proliferation.

# Phase 3: create a listening manifest

Create:

`TEMP\Diagnostics\PulsarAudioTimeStretch\ListeningSet\README.txt`

For each numbered file list only:

- method;
- target duration;
- whether pitch preservation is intended;
- purpose of comparison.

Do not bias Neal by labeling one file "best", "correct", or "bad".

For example:

- Original reference
- Pitch-preserved 200 ms
- Ordinary rate-control 200 ms
- Pitch-preserved 400 ms
- Ordinary rate-control 400 ms
- Pitch-preserved 650 ms
- Alternative pitch-preserved 650 ms
- Ordinary rate-control 650 ms

# Phase 4: optional simple playback helper

If useful and trivial, create a temporary DEVELOPMENT-ONLY listening helper outside the production project that can play the numbered files one at a time.

Requirements:

- temporary only;
- no game integration;
- no production dependency;
- no automatic rating;
- clearly prints filename/method after or before playback;
- allows Neal to replay selections easily.

Do not build a GUI unless already trivial with available tooling.

A folder of directly playable WAV files is sufficient if that is simpler.

# Manual listening handoff

Stop after preparing the listening set and give Neal the exact directory.

Ask Neal to listen primarily for:

1. Does the pitch-preserved version still sound like the same Pulsar sound?
2. Is the pitch substantially unchanged?
3. Does the attack still sound natural?
4. Does the sustained body acquire wobble, graininess, flanging, or metallic artifacts?
5. Does the ending/tail sound natural?
6. Which is preferable at 200 ms:
   - pitch-preserved;
   - ordinary rate-control?
7. Which is preferable at 400 ms?
8. At 650 ms, which is preferable:
   - atempo;
   - Rubber Band;
   - ordinary rate-control?
9. Are any stretched durations unacceptable regardless of method?

Do not ask Neal for numerical audio analysis.

A simple qualitative response is sufficient.

# IMPORTANT STOP POINT

If Neal has not yet supplied listening results:

**DO NOT IMPLEMENT A PRODUCTION TIME-STRETCHER.**

The remainder of this task is a read-only design investigation only.

Do not choose atempo versus Rubber Band versus another production algorithm from metrics alone.

# Phase 5: production-method investigation

Independently of manual quality selection, determine what realistic production implementation options exist for **in-memory/prepared pitch-preserving TSM without FFmpeg as a runtime dependency**.

Investigate:

## A. Managed .NET library

Search current NuGet/public documentation for maintained .NET audio/DSP packages supporting:

- WSOLA/SOLA;
- phase vocoder;
- pitch-preserving TSM;
- mono PCM input/output;
- .NET 9 compatibility where documented.

For each credible candidate report:

- package name;
- current version;
- package/source URL;
- license explicitly stated by package/repository;
- managed-only versus native dependency;
- API specifically related to TSM;
- whether offline/in-memory processing is supported;
- repository/package activity indicators where directly available.

Do not infer compatibility or licensing where documentation does not explicitly establish it.

## B. Small internal implementation

Assess whether implementing a narrowly scoped internal pitch-preserving stretcher is reasonable for this one short mono 22.05-kHz signal.

Consider:

- WSOLA implementation size/complexity;
- tests required;
- maintenance burden;
- quality risk;
- whether repeatedly solving general DSP is justified.

Do not implement it yet.

## C. Native library

Assess a native Rubber Band or similar dependency only as an alternative.

Report:

- packaging complexity;
- license;
- Windows deployment implications;
- whether native binaries would need shipping.

Do not integrate it.

## D. Build-time/offline preparation

Assess whether generating family-specific prepared audio during build/development is materially simpler.

This would avoid runtime DSP but would create additional generated assets.

Describe as fallback because Neal prefers not to proliferate audio files.

# Strong architectural preference

Unless evidence favors another design, preserve the previous recommendation:

**Prepare once, play many times.**

At configuration/timing-family initialization:

1. determine desired destructive-pulse duration;
2. if duration approximately equals source 266.667 ms, use original Sound unchanged;
3. otherwise perform pitch-preserving time stretch once;
4. create a normal Raylib `Sound` from prepared PCM;
5. create/reuse bounded voice aliases;
6. normal pulse events call ordinary `PlaySound`;
7. no DSP occurs during the actual pulse;
8. no audio-device state controls gameplay.

Evaluate whether the candidate production methods support this architecture cleanly.

# Desired semantic API

The eventual game-facing configuration should be duration-based.

Conceptually:

`PulsarPulseDuration`

or another clear semantic duration value.

The game should not require a designer to calculate an inverse pitch/rate multiplier.

The preparation layer derives:

`durationRatio = targetDuration / sourceDuration`

and performs the appropriate TSM internally.

Do not implement this API in this task.

# Baseline bypass

Any future architecture must have a fast path:

If target duration equals source duration within a documented tolerance:

- do not process samples;
- use the original `pulse.wav` data unchanged;
- preserve exact Level 17/200 reference sound.

This is important because current Level 17/200 already matches the 266.667 ms source closely.

# Determinism

Time stretching must not affect simulation determinism.

Prepared samples are presentation data.

Recording/playback should reproduce:

- the same semantic pulse duration;
- same event timing;
- same selected prepared audio configuration.

Physics/collision continues to use the fixed-step simulation.

Do not make recording files store generated PCM.

# Safe-phase silence

The eventual design must preserve:

- one sound start at unsafe-phase onset;
- one sound representing the destructive interval;
- semantic audio end at unsafe-phase end;
- no pulse sound during safe phase.

Do not loop the WAV across multiple pulse intervals.

Do not trigger one sound per Pulsar.

# Future level families

Do not implement later family timings.

Determine only whether the recommended preparation architecture can support target durations throughout the previously prototyped range:

approximately 133.333 ms through 650 ms.

Do not assert that all of those durations occur in production.

# Optional procedural-synthesis note

Because Neal ultimately prefers generated game audio, include a short deferred note assessing whether the analyzed pulse waveform appears simple enough to justify a future procedural-synthesis investigation.

Do not design or implement the synthesizer.

Do not let this distract from the current TSM decision.

# Required report

Save:

`AI-Logs/Prompts/2026-12-09-pulsar-pitch-preserved-listening-production-method-selection-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-pulsar-pitch-preserved-listening-production-method-selection-report.md`

The report must include:

1. prototype artifact verification;
2. source WAV SHA verification;
3. exact ListeningSet contents;
4. listening README contents/purpose;
5. manual listening status = PENDING unless Neal already supplied it;
6. credible managed .NET TSM candidates;
7. explicit licensing facts;
8. managed/native dependency facts;
9. internal-WSOLA feasibility assessment;
10. native-library alternative;
11. build-time/offline alternative;
12. recommended architecture **conditional on Neal's listening result**;
13. baseline-bypass design;
14. duration-based future API recommendation;
15. treatment of `--pulsar-audio-rate`;
16. deterministic recording/playback implications;
17. future-family scalability;
18. procedural-synthesis note;
19. confirmation no production game/audio code changed;
20. temporary artifacts ignored/unstaged;
21. final Git/worktree state;
22. no staging, commit, or push.

# Validation

At minimum:

- verify source WAV SHA;
- verify every listening WAV exists and parses;
- verify copied files match their prototype sources by hash;
- verify ListeningSet contains only intended files;
- verify no production source changed;
- verify no project dependency manifest changed;
- run `git diff --check`;
- verify temporary artifacts remain ignored/untracked.

No full game test suite is required if no production source changes.

# Stop conditions

Stop when:

1. a clean small listening set exists;
2. Neal has exact instructions/location for listening;
3. production implementation options are researched;
4. at least one credible no-FFmpeg-runtime path is identified or the inability to identify one is reported honestly;
5. architecture recommendation remains conditional on listening quality;
6. no production integration occurred;
7. no source asset changed;
8. required report is complete.

Do not implement production time stretching.

Do not choose the final audible method without Neal's listening result.

Do not modify `pulse.wav`.

Do not add production dependencies.

Do not commit or push.

TEMPEST-END-PULSAR-PITCH-PRESERVED-LISTENING-PRODUCTION-METHOD-SELECTION-COMPLETE
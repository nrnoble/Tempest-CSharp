# Level 200 2000-ms Cycle Calibration + SoundTouch Pitch-Preserved Audio Prototype

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the precheck fails, STOP before any project or repository action.

Read and follow all current local project instructions.

# Task class

Two tightly bounded tasks:

1. **Tiny Level-200-only timing calibration**
2. **Temporary SoundTouch.Net pitch-preserving prototype compared against Neal's preferred FFmpeg-atempo reference**

Do not integrate SoundTouch.Net into production Tempest yet.

Do not change production Levels 1–99.

Do not change AudioSystem production playback.

Do not replace `pulse.wav`.

Do not stage, commit, or push.

# Part A: Level 200 total-cycle calibration

Neal manually compared the current Level 200 Pulsar rhythm against MAME again.

New working Level 200 preference:

- total global Pulsar cycle: **2000 ms**
- destructive/unsafe interval: retain approximately **266.667 ms**
- pulse sound reference duration: retain approximately **266.667 ms**
- audio rate for the current unchanged source: **1.0**

This supersedes the prior Level 200 1200-ms total-cycle candidate.

This remains a DEVELOPMENT-ONLY manual calibration and may receive further fine tuning.

Do not call 2000 ms an arcade-exact value.

# Fixed-step translation

The simulation remains fixed-step.

At the current 60 updates/second:

- requested total cycle 2000 ms -> 120 updates;
- destructive interval remains 16 updates -> nominal 266.667 ms;
- safe interval becomes 104 updates -> nominal 1733.333 ms.

Use the current deterministic ms-to-update conversion path rather than hard-coding duplicate timing math if that path already produces these values.

Verify the effective values explicitly.

# Critical architecture distinction

Total cycle duration and destructive duration remain independent.

Do not stretch Pulsar audio to the 2000-ms total cycle.

The sound corresponds only to the destructive/unsafe phase.

For the current candidate:

**2000-ms total cycle**
=
**approximately 1733-ms safe interval**
+
**approximately 267-ms destructive interval**

There is one Pulsar sound during the destructive interval.

There is no Pulsar pulse sound during the safe interval.

# Current audio objective

The individual Pulsar sound should remain recognizably the **same sound** across all levels.

Use the Jaws-style rhythm analogy:

- an individual warning event retains the same sound/pitch/character;
- higher difficulty may make the events occur more frequently;
- more frequent pulses do not inherently require the individual sound itself to become higher-pitched or lower-pitched.

Do not encode this analogy literally in gameplay.

The engineering requirement is:

**pulse frequency and individual pulse sound character are independent concepts.**

# Future timing flexibility

Do not assume later levels shorten the individual destructive interval.

Neal has not yet performed the detailed MAME timing investigation for all later level families.

Current working assumption:

- Levels 17-32 may use approximately the current ~266-ms destructive pulse;
- later levels may primarily differ in pulse frequency;
- later destructive durations remain unknown until measured.

Do not implement production Levels 17-32 based on this assumption in this task.

# Pulse configuration concepts

Keep these as independent concepts in any design work:

1. total cycle duration;
2. destructive/unsafe duration;
3. safe interval;
4. Pulsar rendering cycle;
5. Pulsar audio reference character;
6. pitch-preserving audio preparation when destructive duration differs from source;
7. pulse frequency.

Do not derive individual audio duration from total cycle duration.

# Level 200 timing implementation scope

Change only the omitted-option/default Level 200 total-cycle candidate from the current 1200-ms/72-update candidate to:

**2000 ms / 120 updates**

Keep the default destructive interval:

**16 updates / approximately 266.667 ms**

Keep explicit CLI overrides functional.

Thus:

`--pulsar-cycle-ms` remains available for further Neal calibration.

`--pulsar-hazard-ms` remains available.

`--pulsar-audio-rate` remains unchanged for now.

# Recording/playback

Level 200 recordings already persist effective timing values.

Preserve that architecture.

Verify:

- new recordings with omitted cycle override store/use the new effective 120-update default;
- recordings containing explicit previous timing, such as 72 cycle updates, continue restoring the recorded value;
- visible playback does not substitute the new default over recorded metadata;
- headless playback remains deterministic.

Do not change recording format.

# Protect all accepted Level 200 behavior

Do not change:

- mixed Level-17-style enemy diagnostic;
- Level 17 supply/composition reuse;
- MaximumPulsars = 5;
- MaximumTankers = 1;
- MaximumFlippers = 3;
- Pulsar safe-cycle-boundary admission;
- below-rim destructive eligibility;
- lateral-transition exclusions;
- yellow safe Pulsar;
- white destructive Pulsar;
- white/green synchronized unsafe-lane alternation;
- near/top rim suppression;
- deformation peak behavior;
- Pulsar spatial movement;
- Tanker/Flipper behavior;
- death/re-entry;
- identity accounting;
- audio trigger boundary.

# Part B: SoundTouch.Net versus accepted atempo reference prototype

The previous listening milestone records Neal's preference:

**FFmpeg atempo seems to be the best of the tested temporary methods.**

Treat FFmpeg-atempo output as the current **audible reference**, not as the intended production runtime dependency.

The next question is:

> Can SoundTouch.Net produce pitch-preserved Pulsar duration variants that Neal considers audibly acceptable compared with the selected atempo reference?

# No production dependency yet

Do not add SoundTouch.Net to:

- Tempest.Game.csproj;
- solution production projects;
- production dependency manifests;
- AudioSystem.

Use a temporary ignored prototype project only.

If package installation is required, keep it inside the temporary prototype project and do not modify production package state.

# Verify package before use

Before installing/using SoundTouch.Net, verify from current public/package metadata:

- exact package ID;
- exact selected version;
- package source;
- explicitly stated license;
- framework compatibility information;
- managed/native dependency model;
- repository/source URL where available.

If those facts materially conflict with the previous report, STOP and report the discrepancy before proceeding.

Do not infer licensing terms beyond explicit metadata.

# Temporary prototype location

Use:

`TEMP\Diagnostics\PulsarAudioTimeStretch\SoundTouchPrototype\`

Keep:

- prototype project;
- generated WAVs;
- analyzer output;
- package cache/configuration if practical;

outside production source.

Do not place generated candidates under `sfx`.

# Source input

Use only authoritative:

`sfx/pulse.wav`

Reverify SHA-256 before processing:

`7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`

If the hash differs, STOP.

# Baseline bypass

For target duration approximately equal to the source 266.666667 ms:

- do not process through SoundTouch;
- use/copy the source waveform unchanged.

This is an explicit intended production fast path.

The 266.667-ms baseline should therefore be byte-identical to the source.

# Prototype durations

Generate SoundTouch candidates for:

- 200 ms;
- 400 ms;
- 650 ms.

Also retain:

- original 266.667-ms control.

Optionally generate 133.333 ms only if it materially helps stress-test aggressive compression without expanding scope.

Do not generate dozens of parameter combinations.

# SoundTouch configuration

Determine the smallest correct SoundTouch configuration for:

- mono PCM;
- 22050 Hz;
- pitch preserved;
- tempo/duration changed;
- playback pitch target unchanged.

Do not simultaneously apply pitch shift and tempo compensation unless required by the library's semantics.

Document the exact API calls/settings.

# Exact duration goal

For each candidate report:

- requested target duration;
- actual output frame count;
- actual duration;
- timing error;
- sample rate;
- channel count;
- output format.

If SoundTouch naturally produces a slightly different tail length, do not secretly crop meaningful signal merely to hit an exact sample count.

Investigate the reason first.

A tiny clearly documented final normalization may be prototyped only if it does not defeat pitch preservation or materially crop attack/decay.

# Quality tuning

Do not over-tune SoundTouch.

Start with documented/default settings appropriate to mono speech/music/time-stretch.

If one small setting adjustment materially improves this short electronic pulse, generate at most one alternative.

Possible relevant SoundTouch settings may include sequence/window/overlap parameters if explicitly exposed.

Do not perform an exhaustive parameter grid.

# atempo reference files

Reuse existing accepted reference artifacts from:

`TEMP\Diagnostics\PulsarAudioTimeStretch\`

Do not regenerate them unless missing/corrupt.

For each SoundTouch duration, compare against the corresponding atempo file.

At minimum:

- SoundTouch 200 vs atempo 200;
- SoundTouch 400 vs atempo 400;
- SoundTouch 650 vs atempo 650.

# New listening set

Create:

`TEMP\Diagnostics\PulsarAudioTimeStretch\SoundTouchListeningSet\`

Use neutral names:

`01-original-266.667ms.wav`

`02-atempo-200ms.wav`

`03-soundtouch-200ms.wav`

`04-atempo-400ms.wav`

`05-soundtouch-400ms.wav`

`06-atempo-650ms.wav`

`07-soundtouch-650ms.wav`

If an alternate SoundTouch setting is justified, add it clearly without labeling it better/worse.

Include a minimal README with:

- method;
- target duration;
- intended pitch preservation.

Do not bias Neal's listening judgment.

# Quantitative analysis

Use the same bounded metrics as the previous prototype where useful:

- frame count;
- exact duration;
- clipping;
- spectral centroid;
- zero crossings;
- coarse spectral comparison.

Do not treat these as substitutes for listening.

Do not claim numerical equality means audible equality.

# Audible acceptance question

After generating the files, ask Neal:

For each duration:

- Does SoundTouch still sound like the same Pulsar sound?
- Is pitch/character acceptably stable?
- Is atempo noticeably better?
- Are there grain/repetition artifacts?
- Is attack or tail degraded?
- Would SoundTouch be acceptable in actual gameplay?

The important result is not whether SoundTouch is mathematically closest to atempo.

The question is whether it is **good enough to serve as the production managed implementation**.

# Stop before production integration

Even if SoundTouch sounds promising:

Do not integrate it into Tempest during this task.

Wait for Neal's listening result.

Do not modify AudioSystem.

Do not implement semantic duration configuration yet.

# Conditional next architecture

If Neal later accepts SoundTouch quality, the recommended production milestone should be:

**prepare once, play many**

At timing configuration initialization:

1. determine desired destructive-pulse duration;
2. compare target with source 266.667 ms;
3. baseline match -> original PCM unchanged;
4. other duration -> pitch-preserving preparation once;
5. create ordinary Raylib Sound;
6. create/reuse bounded voice pool;
7. pulse start -> ordinary PlaySound;
8. no runtime DSP during pulse;
9. safe interval -> silence;
10. total cycle frequency remains independent.

Do not implement now.

# Future API direction

The future semantic control should express:

**target destructive-pulse duration**

not:

**audio pitch/rate**

Keep `--pulsar-audio-rate` unchanged for now as a low-level A/B diagnostic.

Do not remove it.

A later implementation may introduce a clearer duration-based diagnostic before deprecating the rate control.

# Tests for Part A timing calibration

Add/update focused Level 200 tests proving:

- omitted total cycle default = 120 updates;
- omitted hazard default = 16 updates;
- safe interval = 104 updates;
- first Pulsar safe-cycle initialization uses the new full safe interval;
- subsequent Pulsar boundary admission uses the 120-update cycle;
- white/green pulse remains 16 updates;
- audio event still triggers once at destructive start;
- no audio event during safe interval.

# Level 200 runtime smoke

Run enough Level 200 updates to cover:

- first safe cycle under 120-update timing;
- first pulse;
- white/green alternation;
- safe restoration;
- new Pulsar boundary admission;
- Tanker/Flipper mixed-wave behavior;
- at least one later cycle;
- death/re-entry if existing focused smoke already makes it inexpensive.

# Manual Level 200 timing handoff

After automated validation provide:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Also give the omitted-cycle-default command if the default has been changed successfully.

Manual timing status remains:

**working calibration, subject to later fine tuning.**

Do not label 2000 ms arcade-exact.

# Required records

Save:

`AI-Logs/Prompts/2026-12-09-level200-2000ms-cycle-soundtouch-pitch-preserved-prototype-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-2000ms-cycle-soundtouch-pitch-preserved-prototype-report.md`

Report must include:

## Part A
- Neal's new 2000-ms manual calibration;
- exact 120/16/104 update translation;
- source changes;
- tests;
- recording/playback preservation;
- Level 200 accepted behavior protection;
- Level 17 protection;
- validation status.

## Part B
- SoundTouch package verification;
- license/package facts;
- temporary project details;
- exact API/settings;
- generated files;
- target/actual durations;
- analysis;
- atempo comparison;
- SoundTouch listening-set contents;
- manual SoundTouch listening status = PENDING unless Neal provides it;
- no production integration;
- no AudioSystem change;
- no production dependency addition.

## Final
- worktree state;
- temporary artifacts ignored;
- no staging, commit, or push.

# Validation

For Part A:

1. Level 200 timing tests;
2. Pulsar admission-boundary tests;
3. rendering/pulse-regression tests;
4. mixed Level 200 focused suite;
5. recording/playback regression;
6. Level 17 focused regression;
7. full solution suite;
8. fresh non-incremental Release build;
9. `git diff --check`.

For Part B:

10. source WAV SHA;
11. package verification;
12. prototype build/run;
13. generated WAV parsing;
14. duration verification;
15. clipping check;
16. listening-set hash/source verification;
17. confirm no production project/dependency change.

# Stop conditions

Stop when:

1. Level 200 omitted/default cycle is 2000 ms / 120 updates;
2. destructive interval remains 16 updates / approximately 266.667 ms;
3. safe interval is 104 updates;
4. currently accepted Pulsar rendering/admission/mixed-wave behavior remains intact;
5. recording/playback remains intact;
6. SoundTouch prototype candidates exist for 200/400/650 ms;
7. atempo comparison files are packaged beside them;
8. SoundTouch duration/pitch behavior is quantified;
9. Neal has a clean listening set;
10. SoundTouch production suitability remains pending Neal's listening judgment;
11. no production audio integration occurred;
12. no authoritative WAV changed;
13. Level 17 remains unchanged;
14. production Levels 1–99 remain unchanged;
15. paired records are complete.

Do not integrate SoundTouch into AudioSystem.

Do not change production level timings.

Do not infer later MAME timing.

Do not commit or push.

TEMPEST-END-LEVEL200-2000MS-CYCLE-SOUNDTOUCH-PITCH-PRESERVED-PROTOTYPE-COMPLETE
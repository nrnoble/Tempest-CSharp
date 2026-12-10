# Pulsar Pitch-Preserving Time-Stretch Audio Investigation and Temporary Prototype

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the precheck fails, STOP before any project or repository action.

Read and follow all current local project instructions.

# Task class

**READ-ONLY PRODUCTION INVESTIGATION + TEMPORARY AUDIO PROTOTYPE ARTIFACTS.**

Do not change the game's production audio path.

Do not change `AudioSystem`.

Do not change Pulsar gameplay.

Do not change Level 17 or Level 200 simulation behavior.

Do not modify the repository's authoritative `sfx/pulse.wav`.

Do not add production dependencies.

Do not stage, commit, or push.

Temporary prototype programs, intermediate sample data, and generated WAV candidates must remain under an ignored temporary diagnostic location.

# Purpose

Determine how to make Pulsar audio:

1. begin exactly when the destructive/unsafe phase begins;
2. finish at the semantic end of the destructive/unsafe phase;
3. remain silent during the safe phase;
4. dynamically adapt to different destructive-pulse durations on later levels;
5. preserve approximately the same perceived pitch and sonic character even when duration changes;
6. avoid requiring separately hand-authored sound assets for every possible pulse duration if a maintainable runtime/preparation technique is practical.

The desired effect is analogous to pitch-corrected TV time compression/expansion:

- duration changes;
- apparent pitch remains substantially stable.

# Long-term direction

Neal's eventual preference is for Tempest to generate its sounds internally rather than depend on sound files.

That is **not** the task now.

Do not replace `pulse.wav` with procedural synthesis in production.

However, inspect whether the source waveform is simple enough that future procedural synthesis could plausibly reproduce it, and record that only as a deferred architectural note.

The current task solves duration/pitch treatment of the existing Pulsar sound.

# Current established Pulsar sound facts

Use current source plus the prior Pulsar audio investigation as authority.

The current Pulsar sound is:

`sfx/pulse.wav`

Previously measured properties:

- PCM RIFF/WAVE;
- 22050 Hz;
- mono;
- 16-bit signed PCM;
- 5880 frames;
- complete source duration approximately 266.667 ms;
- meaningful content approximately 257.6 ms under the previous documented threshold analysis.

Recheck these against the current authoritative file before prototyping.

Do not assume the file remained byte-identical merely because a historical report says so.

Record:

- file SHA-256;
- exact byte size;
- exact frame count;
- sample rate;
- channel count;
- bit depth;
- exact duration.

# Current Level 17 / Level 200 candidate relationship

The current Level 200 candidate destructive interval is approximately:

- 16 C# updates;
- nominally approximately 266.667 ms at the current fixed update rate.

This closely matches the complete source WAV duration.

Treat normal playback of the unmodified waveform as the **reference/control condition**.

For the Level 17/200 candidate, prototype factor 1.0 should reproduce the original samples without unnecessary processing wherever practical.

Do not degrade the baseline merely to make every duration pass through the same DSP.

# First investigation: what `--pulsar-audio-rate` actually does now

Trace current local source from CLI parsing through playback.

Document exactly:

- where `--pulsar-audio-rate` is parsed;
- how it is stored;
- whether the value is persisted in Level 200 recordings;
- how visible playback restores it;
- where it reaches `AudioSystem`;
- whether it maps directly to Raylib `SetSoundPitch`;
- whether every PulsarPulse playback voice receives the value;
- whether value 1.0 performs any sample transformation or leaves base playback unchanged;
- how values below 1 affect playback duration;
- how values above 1 affect playback duration;
- how pitch changes with the value;
- whether the setting affects only Level 200.

Do not change the implementation.

# Raylib capability audit

Inspect the exact locally installed:

- Raylib-cs version;
- native raylib version;
- relevant audio API/binding surface.

Determine from local package/source/docs and official raylib material whether current APIs expose:

- SetSoundPitch;
- SetAudioStreamPitch;
- LoadWaveSamples or equivalent PCM access;
- LoadSoundFromWave;
- AudioStream creation/update;
- custom PCM stream feeding;
- any documented independent duration control;
- any documented pitch-preserving time-stretch API.

Do not infer that AudioStream automatically provides time stretching.

Raw PCM streaming is transport; pitch-preserving time-scale modification still requires an algorithm unless the installed library explicitly provides one.

# Prototype objective

Using the authoritative `pulse.wav`, create temporary pitch-preserving duration variants for comparative listening.

At minimum produce:

1. original-duration control;
2. shorter candidate;
3. substantially shorter candidate;
4. longer candidate;
5. substantially longer candidate.

Choose the exact prototype target durations after considering likely future Pulsar timing ranges from current project configurations.

Do not modify production level timing merely to create test durations.

Also include factors that are straightforward to compare, such as around:

- 0.75x source duration;
- 0.5x source duration;
- 1.25x source duration;
- 1.5x source duration;

if those remain useful after inspecting actual future project timing ranges.

Clearly distinguish:

- duration multiplier;
- playback-rate multiplier;
- time-stretch factor.

Do not use ambiguous terminology.

# Prototype methods

Evaluate at least these conceptually distinct strategies.

## Method A: ordinary resampling / current pitch-rate control

Generate or analytically characterize the result corresponding to the current Raylib-style pitch/rate approach.

Purpose:

- control/reference showing expected duration change plus pitch shift.

If practical, output temporary WAV examples representing this behavior.

## Method B: pitch-preserving time-scale modification

Prototype at least one genuine pitch-preserving TSM approach.

Candidate algorithm families include:

- WSOLA/SOLA;
- phase vocoder;
- another established algorithm available through an already installed .NET-compatible or local library.

Do not select an algorithm solely because its name sounds appropriate.

Inspect the actual waveform first.

Choose the algorithm most plausible for this specific short electronic sound.

## Optional Method C: second pitch-preserving algorithm

If practical without excessive implementation work, compare two TSM families, for example:

- WSOLA versus phase vocoder.

This is desirable but not mandatory if Method B clearly performs well and the second method would substantially expand the prototype.

# Dependency policy

Before implementing signal processing from scratch, inspect:

- already installed .NET packages;
- existing repository dependencies;
- locally available safe audio-processing libraries;
- available package documentation.

If a suitable .NET library already provides pitch-preserving TSM, prefer a temporary prototype using that library over implementing a complex DSP algorithm from scratch.

Do not add the dependency to production project files.

A temporary standalone prototype may use a package only if installation is safe and bounded.

If a potentially useful package is not installed:

- identify package name;
- version;
- license;
- package source;
- why it is useful;
- whether it would be prototype-only or a plausible production dependency.

Do not install it without authorization if project policy requires Neal's approval.

If authorization is needed, stop and provide the exact installation request rather than silently substituting a worse algorithm.

# Licensing requirement

For every third-party prototype candidate, record:

- license;
- whether production redistribution appears compatible with this project;
- whether native binaries are required;
- whether the package is pure managed .NET;
- whether it introduces transitive dependencies.

This is not a legal opinion.

State only what the package metadata/license explicitly establishes.

# Temporary artifact location

Use an ignored directory such as:

`TEMP\Diagnostics\PulsarAudioTimeStretch\`

Suggested structure:

- `source-info.txt`
- `analysis\`
- `rate-control\`
- `pitch-preserved\`
- `comparison\`
- temporary prototype source/project if required.

Do not put temporary files in production `sfx\`.

Do not overwrite `sfx/pulse.wav`.

Do not stage generated WAVs.

# Required WAV outputs

Use descriptive filenames containing method and duration.

For example:

`pulse-original-266.667ms.wav`

`pulse-ratecontrol-133.333ms.wav`

`pulse-wsola-133.333ms.wav`

`pulse-wsola-200ms.wav`

`pulse-wsola-333.333ms.wav`

Exact names may differ based on the chosen methods/durations.

Every output must contain the full processed signal rather than simply cropping the original WAV.

# Duration accuracy

For each generated candidate report:

- requested duration;
- actual output frame count;
- sample rate;
- actual duration;
- absolute timing error;
- timing error as a percentage.

The target is not mathematical perfection at the sub-sample level.

The output must be close enough that a final runtime/preparation mechanism could align meaningfully with a fixed-step semantic pulse window.

# Pitch analysis

Use bounded quantitative analysis to compare the original and processed candidates.

Because this is a short electronic effect, inspect what metrics are actually meaningful.

Possible metrics include:

- dominant spectral peak(s);
- spectral centroid;
- autocorrelation fundamental candidate;
- zero-crossing behavior;
- STFT frequency-energy distribution.

Do not report a "fundamental frequency" if the waveform is not clearly periodic enough to support that concept.

The purpose is to detect obvious pitch/timbre movement, not manufacture a precision metric.

# Waveform analysis

Analyze the current source WAV enough to characterize whether it is predominantly:

- periodic/tonal;
- noise-like;
- transient;
- frequency-modulated;
- amplitude-modulated;
- mixed.

Attempt to determine why a particular TSM method works or artifacts.

Do not claim Atari's original generation mechanism from the WAV alone.

# Listening comparison

Provide Neal with the generated prototype WAV files for manual listening.

Do not make production acceptance based only on numerical analysis.

For each target duration, Neal should be able to compare:

- original/control;
- ordinary rate/pitch-shift version;
- pitch-preserved candidate.

The report should recommend only a small useful listening set rather than dozens of nearly identical files.

# Baseline invariant

At the source duration:

**266.667 ms target should reproduce the original WAV at normal playback.**

Do not time-stretch the source-duration baseline unless needed solely to compare algorithm transparency.

If processing at factor 1 introduces artifacts, document them.

A future production implementation should bypass TSM when target duration equals source duration within the chosen tolerance.

# Future runtime architecture investigation

After prototype evaluation, recommend one of these broad directions.

## Option 1: prepare in memory per pulse-timing family

At level/timing-family initialization:

1. load source waveform;
2. pitch-preserving time-stretch once to configured destructive duration;
3. convert prepared PCM to a normal playable Sound;
4. reuse that prepared sound for every pulse.

Evaluate whether current Raylib Wave/Sound APIs can support that architecture.

This is likely preferable to DSP computation on every pulse.

## Option 2: real-time AudioStream DSP

Evaluate only if necessary.

Address:

- buffer scheduling;
- deterministic duration;
- CPU cost;
- complexity;
- playback lifetime;
- teardown;
- interaction with existing audio system.

Do not recommend this merely because AudioStream exists.

## Option 3: pre-generated per-family assets

Retain as a fallback.

This provides deterministic quality but conflicts somewhat with Neal's preference to avoid accumulating sound files.

Still evaluate it honestly if runtime/preparation TSM is unnecessarily complex.

## Option 4: future procedural synthesis

Record as deferred.

Do not implement.

# Dynamic duration design

The eventual API should conceptually accept:

**desired destructive-pulse duration**

rather than an arbitrary pitch multiplier.

For example, a future semantic configuration might be conceptually equivalent to:

`PulsarPulseDuration`

and the audio subsystem prepares a sound for that duration while maintaining the reference pitch.

Do not implement that production API now.

Evaluate how it should replace or supersede `--pulsar-audio-rate`.

# `--pulsar-audio-rate` future disposition

Recommend what should eventually happen to the diagnostic.

Possible outcomes:

- retain as a low-level A/B diagnostic only;
- replace with a target-duration diagnostic;
- deprecate after pitch-preserving audio preparation exists.

Do not remove or change it during this investigation.

# Semantic audio boundaries

Regardless of eventual DSP method, preserve this required gameplay contract:

- destructive pulse begins -> one shared Pulsar sound begins;
- destructive pulse remains active -> sound represents that one pulse;
- destructive pulse ends -> sound has reached its semantic end;
- safe cycle -> no Pulsar pulse sound;
- next destructive pulse -> next sound event.

Do not loop the sound during one hazard.

Do not trigger per Pulsar.

Do not let the audio device determine collision state.

Simulation remains authoritative.

# Later level scalability

Inspect current Pulsar timing configuration sufficiently to determine:

- how many materially distinct destructive-pulse durations currently exist or are expected from implemented level families;
- whether duration changes continuously by level or only among a small set of families;
- what target duration range the audio algorithm likely needs to support.

Do not retune those levels.

Do not claim their current timing values are manually accepted unless documentation explicitly says so.

The purpose is sizing the TSM solution.

# Quality / artifact detection

For each pitch-preserved candidate analyze and listen for potential:

- clicking at joins;
- transient smearing;
- metallic/phase-vocoder character;
- flanging;
- repeated-grain quality;
- amplitude discontinuity;
- lost attack;
- altered decay;
- obvious pitch drift.

Quantitative analysis cannot replace listening.

# Click-free boundaries

The processed sound should:

- start cleanly;
- end cleanly;
- not require abrupt clipping at semantic pulse end.

If a tiny fade is needed solely to prevent a DSP-induced click, identify it as a processing implementation detail and quantify its length.

Do not silently crop meaningful source content.

# Prototype validation

At minimum verify:

- original source unchanged by SHA-256;
- every candidate WAV parses successfully;
- expected sample rate/channels are preserved unless deliberately changed;
- no clipping beyond valid PCM range;
- no NaN/Inf in intermediate floating-point processing;
- actual duration is recorded;
- generated files are non-empty;
- temporary artifacts remain ignored/untracked.

# No game integration

Do not:

- modify AudioSystem production playback;
- add new runtime dependencies;
- modify Raylib initialization;
- change the CLI;
- change recording schema;
- change Level 200;
- change Levels 1–99;
- replace the source WAV.

This investigation ends before production integration.

# Required report

Save:

`AI-Logs/Prompts/2026-12-09-pulsar-pitch-preserving-time-stretch-investigation-prototype-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-pulsar-pitch-preserving-time-stretch-investigation-prototype-report.md`

Report must include:

1. source WAV verification and SHA-256;
2. current `--pulsar-audio-rate` code path;
3. exact semantics of rate 1.0;
4. current Raylib-cs/native raylib audio capabilities;
5. source-waveform characterization;
6. prototype methods considered;
7. selected TSM method(s) and rationale;
8. temporary dependencies/tools used;
9. licensing/package facts;
10. exact generated candidate files;
11. requested vs actual durations;
12. spectral/pitch-related analysis;
13. audible-artifact risks;
14. baseline factor-1 transparency;
15. recommended small listening set for Neal;
16. recommended future runtime architecture;
17. recommendation for dynamic duration handling;
18. recommendation for future `--pulsar-audio-rate`;
19. later-level target range assessment;
20. confirmation no production game/audio code changed;
21. source WAV unchanged;
22. generated artifacts ignored/unstaged;
23. final Git/worktree state;
24. no staging, commit, or push.

# Stop conditions

Stop when:

1. current `--pulsar-audio-rate` behavior is documented exactly;
2. source `pulse.wav` is verified;
3. current Raylib capabilities are established;
4. at least one genuine pitch-preserving TSM prototype is evaluated;
5. useful shorter and longer temporary WAVs are generated;
6. ordinary rate-change controls are available for comparison;
7. requested/actual durations are quantified;
8. pitch/timbre stability is analyzed;
9. Neal has a small set of temporary WAVs to listen to;
10. a scalable future architecture is recommended;
11. no production audio/gameplay code changed;
12. no authoritative asset changed;
13. paired AI records are complete.

Do not implement the production solution.

Do not synthesize a replacement Pulsar sound.

Do not modify `pulse.wav`.

Do not add production dependencies.

Do not commit or push.

TEMPEST-END-PULSAR-PITCH-PRESERVING-TIME-STRETCH-INVESTIGATION-PROTOTYPE-COMPLETE

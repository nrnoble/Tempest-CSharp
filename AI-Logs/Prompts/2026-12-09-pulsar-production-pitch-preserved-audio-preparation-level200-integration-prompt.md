# Production Pulsar Pitch-Preserved Audio Preparation + Level 200 Integration

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the check fails, STOP before project or repository action.

Read and follow all current local project instructions.

# Task class

**BOUNDED PRODUCTION AUDIO-INFRASTRUCTURE IMPLEMENTATION WITH LEVEL-200-ONLY ACTIVATION.**

Implement the accepted pitch-preserving Pulsar audio-preparation architecture using SoundTouch.Net.

The reusable audio-preparation capability belongs in production code because future Pulsar timing families will need it.

However:

**Only development Level 200 is authorized to use semantic duration-based pitch-preserved preparation in this milestone.**

Production Levels 1–99 remain frozen.

Do not change production Level 17 audio behavior yet.

Do not infer later-level Pulsar durations.

Do not stage, commit, or push.

# Manually accepted foundation

Neal has manually accepted:

## Level 200 gameplay

- total Pulsar cycle working calibration = 2000 ms;
- destructive/unsafe interval = approximately 266.667 ms;
- 60-Hz translation = 120 total updates / 16 hazardous updates / 104 safe updates;
- current rendering and gameplay behavior;
- mixed Level-17-style enemy stress diagnostic;
- safe-cycle-boundary Pulsar admission;
- white/green unsafe-lane presentation;
- Pulsar deformation;
- below-rim destructive eligibility;
- death/re-entry behavior.

The 2000-ms value is a manually preferred working calibration, not an arcade-exact claim and may be fine-tuned later.

## Sound quality

Neal manually listened to the SoundTouch.Net prototype output against the previously preferred FFmpeg-atempo comparison files.

Neal reports:

**SoundTouch files sound identical to the comparison files.**

Treat this as manual audible acceptance of SoundTouch.Net for the Pulsar time-stretch use case represented by the prototype.

Do not claim numerical or waveform identity to FFmpeg atempo.

The accepted result is perceptual suitability.

# Core audio objective

The individual Pulsar sound should remain recognizably the **same sound** throughout the game.

Think of increasing urgency as:

**same warning sound occurring more frequently**

rather than:

**same sample progressively pitched higher or lower.**

Higher levels may primarily change pulse frequency by shortening safe intervals.

Some future levels may also change destructive-pulse duration.

Those later timing facts have not yet been manually established.

Therefore architecture must keep these concepts independent:

1. total Pulsar cycle duration;
2. destructive/unsafe duration;
3. safe interval;
4. frequency of destructive pulses;
5. reference pulse sound character/pitch;
6. prepared audio duration.

Do not derive audio duration from total cycle duration.

# Semantic audio contract

The required gameplay/presentation contract is:

**unsafe phase starts**
→ one shared Pulsar sound begins

**unsafe phase active**
→ that one sound represents the destructive event

**unsafe phase ends**
→ the sound has reached its semantic end

**safe phase**
→ no Pulsar pulse sound

**next unsafe phase**
→ one new shared sound begins

Do not:

- loop the sound during one pulse;
- trigger one sound per Pulsar;
- play the sound during the safe interval;
- let the audio device determine collision state;
- let DSP timing control simulation.

Fixed-step gameplay remains authoritative.

# Authoritative source sound

Continue using:

`sfx/pulse.wav`

Current verified source properties:

- SHA-256:
`7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`
- mono;
- 22,050 Hz;
- signed PCM16 source;
- 5,880 frames;
- exact source duration = 266.666667 ms.

Do not modify or replace this file.

This remains the reference Pulsar sound.

# SoundTouch production dependency

The prototype used:

`SoundTouch.Net` version `2.3.2`

The prototype report records:

- managed implementation;
- no native-library payload requirement found;
- package source = nuget.org;
- explicit package license metadata = LGPL-2.1-or-later;
- prototype compatibility with the current .NET environment.

Before adding the production PackageReference, reverify the exact local/public package metadata.

If package ID, version, license, dependency model, or package availability materially differs from the accepted prototype investigation:

STOP and report the conflict.

Do not silently substitute another package/version.

# License handling

Do not make legal conclusions beyond explicit package metadata.

If repository policy requires dependency/license notices or attribution for an LGPL dependency, identify the project's existing mechanism and follow it.

If the repository has no established third-party-notice mechanism and one is required by current project policy, report the requirement before inventing a new licensing-document structure.

Do not change project licensing.

# Architecture: prepare once, play many

Implement the accepted architecture:

1. Load authoritative Pulsar source PCM.
2. Determine the semantic target unsafe-pulse duration.
3. If target approximately equals source duration:
- bypass SoundTouch;
- use original source audio unchanged.
4. Otherwise:
- pitch-preserving time-stretch/compress once using SoundTouch;
- produce prepared PCM for the requested duration.
5. Convert prepared PCM to an ordinary Raylib `Wave`/`Sound` using the existing supported API.
6. Create/reuse the existing bounded Pulsar voice pool semantics.
7. Reuse the prepared sound for every subsequent shared Pulsar pulse.
8. Perform no SoundTouch processing during a pulse event.

Do not process the sample every frame.

Do not process it once per Pulsar.

Do not process it once per pulse if the target duration has not changed.

# Preparation ownership

Place ownership at the narrowest maintainable audio-system boundary.

`AudioSystem` should remain responsible for:

- loaded audio resources;
- prepared sounds;
- voice lifecycle;
- disposal.

Gameplay should communicate semantic configuration, not raw PCM manipulation.

Do not put SoundTouch DSP inside `TempestGame`.

Do not make `VectorRenderer` or level actors aware of audio samples.

# Prepared-sound cache

Support reusable preparation by semantic target duration.

For this milestone it is acceptable to cache only the currently requested Pulsar duration.

Prefer a bounded keyed representation if simple, such as:

**Pulsar target duration → prepared Pulsar sound/voices**

Do not build an unbounded general-purpose audio cache.

Do not pre-generate every imaginable millisecond value.

If Level 200 startup configuration changes only once per session, one prepared Pulsar configuration is sufficient.

# Baseline bypass

This is mandatory.

When target destructive duration matches the authoritative source duration within a documented tolerance:

**do not SoundTouch-process the waveform.**

Use the original pulse sound unchanged.

The current Level 200:

- hazard = 16 updates;
- nominal duration ≈ 266.667 ms;

should therefore normally take the baseline bypass.

The bypass must preserve the exact existing Level 17/200 reference sound.

# Baseline tolerance

Choose a small documented tolerance that accounts only for fixed-step/ms conversion precision.

Do not choose a wide perceptual tolerance.

The tolerance exists so:

- 266.666667 ms source;
- 266.667 ms requested semantic value;

are treated as the same baseline duration.

Report the chosen tolerance and rationale.

Do not let the tolerance alter gameplay timing.

# Duration input should come from simulation semantics

For Level 200, the prepared target duration should be based on the **effective hazard update count**, not blindly on the raw CLI decimal string.

For example:

16 hazard updates at the current fixed-step rate
→ effective semantic duration
→ audio preparation target.

This keeps audio aligned with what simulation can actually express.

Do not process to 266.667 ms if the fixed-step configuration resolves to materially different effective timing.

The simulation's effective semantic boundary is authoritative.

# Prepared output length

For a non-baseline target:

- stretch/compress using SoundTouch;
- calculate expected output sample count from semantic target duration and source sample rate;
- allow the small natural tail difference observed in the accepted prototype if it remains within a documented tolerance.

Do not crop meaningful attack or tail merely to force an exact sample count.

If a future target produces a materially larger mismatch:

fail preparation clearly or report it rather than silently clipping.

# PCM processing path

Use the SoundTouch semantics established by the accepted prototype:

- mono processing;
- sample rate 22,050 Hz;
- channels = 1;
- Rate = 1.0;
- Pitch = 1.0;
- Tempo derived from source duration / target duration;
- default SoundTouch processing settings unless production API mechanically requires equivalent initialization.

Do not add pitch shift.

Do not compensate tempo by altering normal playback pitch afterward.

Prepared `Sound` playback should use base Raylib pitch 1.0.

# Current AudioSystem voice behavior

Preserve the currently established bounded Pulsar voice behavior unless the current local implementation has changed materially.

Do not create a voice per Pulsar.

One shared pulse event is still dispatched from gameplay.

Prepared audio should plug into the existing bounded event/voice architecture.

# `--pulsar-cycle-ms`

Retain this Level-200 diagnostic option.

Semantic meaning:

**total global Pulsar cycle duration**

Current omitted/default candidate:

**2000 ms → 120 fixed updates**

Changing this option changes pulse frequency/safe interval.

It must **not** automatically stretch the individual sound if `--pulsar-hazard-ms` is unchanged.

Example:

`--pulsar-cycle-ms 1500 --pulsar-hazard-ms 266.667`

must mean:

- pulses happen more frequently;
- unsafe interval remains approximately 266.667 ms;
- individual Pulsar sound remains the original reference;
- pitch/character unchanged.

This independence requires explicit tests.

# `--pulsar-hazard-ms`

Retain this Level-200 diagnostic option.

Semantic meaning:

**duration of one destructive/unsafe Pulsar event**

It controls:

- simulation unsafe interval after fixed-step quantization;
- semantic target duration for prepared Pulsar audio;
- existing visual hazard boundaries.

For the current baseline:

`--pulsar-hazard-ms 266.667`

→ 16 fixed updates
→ baseline source sound
→ no SoundTouch processing.

For another diagnostic value:

`--pulsar-hazard-ms 400`

the effective fixed-step hazard duration becomes the authority, and SoundTouch should prepare a pitch-preserved sound corresponding to that effective duration.

Do not assume the raw requested 400.000 ms survives fixed-step quantization exactly.

Report requested and effective values.

# `--pulsar-audio-rate`

Keep this diagnostic option, but define its interaction unambiguously.

It remains a **low-level coupled Raylib pitch/rate A/B diagnostic**, not the semantic duration control.

Default:

`--pulsar-audio-rate 1`

means:

- prepared sound plays at normal Raylib pitch/rate;
- pitch-preserved preparation remains authoritative for semantic duration.

If explicitly set to a value other than 1:

- still prepare audio according to semantic hazard duration first;
- then apply the requested Raylib playback rate as an intentional development-only A/B override;
- resulting physical playback duration may no longer equal the semantic hazard duration;
- resulting pitch will change;
- print a clear DEVELOPMENT-ONLY warning stating that audio/hazard end alignment is intentionally overridden.

This preserves the existing diagnostic without confusing it with production semantics.

# Alternative conflict policy

If the current CLI architecture makes post-preparation `--pulsar-audio-rate` ambiguous or unsafe, it is acceptable instead to reject combinations where:

`--pulsar-audio-rate != 1`

is used together with a non-baseline `--pulsar-hazard-ms`.

However, do not choose this policy silently.

Select the cleaner behavior after inspecting the current parser/audio path and document it.

Preference:

**retain composability as an explicit low-level A/B override if implementation remains clear.**

# CLI startup diagnostic output

For Level 200, print one concise DEVELOPMENT-ONLY startup line containing:

- requested cycle ms;
- effective cycle updates/ms;
- requested hazard ms;
- effective hazard updates/ms;
- safe updates/ms;
- audio preparation mode:
- original/baseline bypass;
- SoundTouch prepared;
- source duration;
- prepared duration;
- requested `--pulsar-audio-rate`;
- effective Raylib playback rate.

Do not print every pulse.

# Level 200 current accepted default

Preserve:

- total cycle = 120 updates / nominal 2000 ms;
- destructive interval = 16 updates / nominal ~266.667 ms;
- safe = 104 updates / nominal ~1733.333 ms;
- audio-rate = 1.0.

Manual status:

**working Level 200 calibration; may be fine-tuned later.**

Do not claim arcade-exact timing.

# Production Levels 1–99 remain frozen

The reusable audio-preparation infrastructure may exist in production code.

But do **not** activate new semantic duration preparation for production Level 17 or other production levels during this milestone.

Production audio behavior remains unchanged.

Do not infer:

- Levels 17–32 hazard duration;
- higher-level hazard duration;
- higher-level cycle duration;
- higher-level SoundTouch ratios.

Those require later MAME calibration.

# Future configuration readiness

Design the preparation API so later level timing families can eventually request:

- target destructive duration;
- independent total cycle timing.

Do not populate those future values now.

The implementation should not require another AudioSystem redesign merely to activate an accepted level family later.

# Recording and playback

Preserve the current Level 200 recording/playback model.

Recordings already store effective:

- cycle updates;
- hazard updates;
- Pulsar audio-rate diagnostic value.

Do not store PCM bytes.

On visible playback:

- restore effective hazard duration;
- prepare/select the same pitch-preserved audio configuration;
- apply recorded audio-rate diagnostic value consistently;
- reproduce event timing.

On headless playback:

- restore identical semantic timing;
- do not initialize a real audio device;
- do not require SoundTouch processing merely to advance simulation if the current silent-audio architecture can avoid it.

Headless playback must remain efficient and deterministic.

# Audio preparation failure handling

If SoundTouch preparation fails at interactive startup:

- do not silently substitute an incorrectly pitched rate-controlled version;
- do not change gameplay timing;
- report the exact preparation error;
- fail clearly or fall back only to an explicitly justified safe policy.

Preferred policy for Level 200 diagnostic:

**fail startup clearly rather than claim pitch-preserved audio when preparation failed.**

Baseline bypass should not require SoundTouch processing and therefore should remain robust even if processing is unavailable.

# Disposal and restart

Verify prepared Wave/Sound resources are disposed exactly once.

Exercise:

- ordinary game exit;
- Level 200 Game Over/restart;
- Level 200 terminal replay;
- repeated Level 200 pulses;
- application shutdown.

Do not leak:

- Sound;
- Wave;
- SoundTouch processor;
- temporary managed buffers;
- aliases.

Do not recreate prepared audio on every restart if the effective configuration has not changed unless existing application lifecycle makes recreation simpler and leak-free.

# No temporary audio files

Production preparation must be in-memory.

Do not write stretched WAV files during normal gameplay.

Do not shell out to:

- FFmpeg;
- Rubber Band;
- external executables.

The prototype artifacts remain diagnostics only.

# Dependency validation

Add SoundTouch.Net 2.3.2 only to the production project that directly owns the preparation implementation.

Do not add it redundantly to test projects unless required by normal transitive project references.

Update package restoration/lock state only as required by the repository's existing package conventions.

Document exactly which project manifest changed.

# Tests: baseline bypass

Prove for the 16-update current Level 200 hazard:

- effective target approximately equals source duration;
- baseline bypass selected;
- no SoundTouch processing invoked;
- original source PCM/Sound path used;
- playback rate default = 1.0.

Prefer a test seam that verifies preparation mode without requiring physical speaker output.

# Tests: dynamic duration

Use representative Level-200 diagnostic hazard values whose effective fixed-step durations differ from baseline.

At minimum test a shorter and longer hazard.

For each:

- effective fixed-step target computed correctly;
- SoundTouch preparation selected;
- output length near effective semantic target;
- no clipping;
- Pitch = 1;
- Rate = 1;
- prepared Sound playback uses base rate 1 by default.

Do not assert human audible quality in unit tests.

# Tests: cycle-frequency independence

This is critical.

Compare two Level 200 configurations with:

- different total cycle durations;
- same effective hazard duration.

Verify:

- same prepared Pulsar sound configuration;
- same source/prepared duration;
- same base pitch/rate;
- only safe interval/frequency changes.

This directly protects Neal's desired "same Jaws warning sound, faster rhythm" architecture.

# Tests: hazard-duration independence

Compare:

- same total cycle;
- different hazard durations.

Verify:

- simulation destructive interval changes;
- prepared audio target changes;
- cycle frequency does not automatically change unless mathematically required to keep hazard < cycle;
- pitch remains semantically preserved by preparation.

# Tests: `--pulsar-audio-rate`

Verify:

`1.0`

- normal prepared playback.

If retaining composability:

non-1.0

- applies only after preparation;
- uses Raylib coupled pitch/rate diagnostic;
- emits startup warning;
- does not change simulation timings.

If choosing rejection policy:

- invalid combinations are rejected clearly;
- default 1.0 remains fully supported.

# Tests: safe-phase silence

Using the deterministic audio-event seam:

- first safe interval: no Pulsar pulse audio event;
- unsafe start: exactly one PulsarPulse event;
- unsafe interval: no retrigger;
- unsafe end: no safe-phase pulse event;
- next unsafe phase: exactly one new event.

Multiple active Pulsars must not multiply triggers.

# Tests: mixed Level 200

Exercise the accepted mixed diagnostic:

- Pulsars;
- Tankers;
- Flippers;
- MaximumPulsars = 5;
- Pulsar safe-boundary admission.

Verify none of those mechanics changes audio event cardinality.

The one shared global pulse still produces one sound.

# Tests: death/re-entry

Exercise at least one ordinary Blaster death/re-entry.

Verify:

- safe-boundary Pulsar admission remains intact;
- pulse sound remains globally synchronized afterward;
- no stale prior Sound playback command is treated as a new pulse;
- prepared configuration remains valid.

Do not use audio completion to control re-entry.

# Tests: recording/playback

Verify visible playback restores:

- cycle updates;
- hazard updates;
- audio-rate diagnostic;
- corresponding prepared audio mode.

Headless playback:

- restores semantic values;
- remains silent;
- does not require Raylib audio initialization.

# Runtime audio validation

Use a bounded real interactive Level 200 run.

At current baseline:

`--pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Verify through bounded event/log instrumentation:

- baseline bypass selected;
- audio event fires at unsafe start;
- no pulse event in safe phase;
- one event per unsafe interval.

Then run one non-baseline diagnostic, for example an effective longer or shorter hazard supported by fixed-step quantization.

Verify:

- SoundTouch preparation selected at startup;
- prepared duration recorded;
- one event at unsafe start;
- no repeated preparation during pulses.

Do not use this automated run to claim audible acceptance of new durations.

# Manual listening/playtesting commands

Provide Neal at minimum:

## Accepted baseline

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Expected:

- original unprocessed pulse.wav;
- normal pitch;
- one sound per destructive pulse.

## Shorter-hazard pitch-preserved test

Choose an effective fixed-step duration near one accepted prototype target, such as 200 ms if exactly representable by fixed updates.

Provide the exact resulting CLI value and effective duration.

## Longer-hazard pitch-preserved test

Choose an effective fixed-step duration near 400 ms.

Provide exact CLI/effective duration.

Neal should judge:

- same basic Pulsar pitch/character;
- sound begins with unsafe phase;
- sound ends with unsafe phase;
- no pulse sound during safe phase;
- changing total cycle alone changes frequency but not sound character.

# Documentation

Update durable project documentation only where the current project process requires recording a new reusable audio architecture.

Clearly classify:

- SoundTouch preparation = PROJECT IMPLEMENTATION;
- current Level 200 2000/266.667 timing = MANUALLY ACCEPTED WORKING CALIBRATION, not arcade-exact;
- future level durations = UNKNOWN pending MAME calibration;
- same-sound-across-levels design goal = PROJECT REQUIREMENT from Neal;
- `--pulsar-audio-rate` = DEVELOPMENT-ONLY low-level A/B diagnostic.

Do not claim SoundTouch is arcade hardware emulation.

# Required AI records

Save:

`AI-Logs/Prompts/2026-12-09-pulsar-production-pitch-preserved-audio-preparation-level200-integration-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-pulsar-production-pitch-preserved-audio-preparation-level200-integration-report.md`

Report must include:

- starting Git/worktree state;
- SoundTouch package verification;
- production project/package change;
- preparation architecture;
- baseline bypass;
- tolerance;
- effective-duration derivation;
- PCM conversion path;
- Sound/Raylib resource lifecycle;
- cache/reuse policy;
- exact semantics of all three CLI options;
- selected interaction policy for `--pulsar-audio-rate`;
- startup diagnostic output;
- Level 200 default 120/16/104 protection;
- cycle-frequency-independence tests;
- hazard-duration preparation tests;
- event cardinality/safe silence;
- death/re-entry results;
- recording/playback results;
- mixed Level 200 results;
- Level 17/Levels 1–99 protection;
- source and tests changed;
- dependency/license metadata recorded;
- runtime smoke;
- manual commands;
- manual audio acceptance PENDING for production integration;
- no commit/push unless separately authorized.

# Validation

Run bounded:

1. dependency restore/build validation;
2. baseline bypass tests;
3. SoundTouch shorter-duration preparation tests;
4. SoundTouch longer-duration preparation tests;
5. cycle-frequency independence tests;
6. hazard-duration independence tests;
7. `--pulsar-audio-rate` interaction tests;
8. safe-phase silence/event-cardinality tests;
9. mixed Level 200 regression;
10. Pulsar admission-boundary regression;
11. death/re-entry regression;
12. recording/visible-playback/headless-playback regression;
13. Level 17 focused regression;
14. production Levels 1–99 frozen regression selection;
15. full solution suite;
16. fresh non-incremental Release build;
17. bounded baseline live runtime;
18. bounded non-baseline prepared-audio runtime;
19. `git diff --check`.

# Stop conditions

Stop when:

1. SoundTouch.Net 2.3.2 is production-integrated only at the audio preparation layer;
2. source `pulse.wav` remains authoritative and unchanged;
3. current 16-update Level 200 hazard takes the original-audio baseline bypass;
4. non-baseline hazard durations prepare pitch-preserved PCM once;
5. prepared audio is reused;
6. no runtime DSP occurs per pulse;
7. total cycle duration changes pulse frequency without changing prepared sound when hazard duration stays constant;
8. hazard duration independently determines audio preparation target;
9. `--pulsar-cycle-ms` remains functional;
10. `--pulsar-hazard-ms` remains functional;
11. `--pulsar-audio-rate` remains functional under the explicitly selected interaction policy;
12. unsafe start produces exactly one shared sound event;
13. safe phase produces no Pulsar pulse event;
14. simulation never depends on audio completion;
15. recording/playback remains deterministic;
16. accepted Level 200 gameplay/rendering remains unchanged;
17. production Levels 1–99 remain unchanged;
18. validation passes;
19. paired AI records are complete;
20. Neal receives baseline/shorter/longer manual listening commands.

Do not set later production Pulsar durations.

Do not modify production Level 17 timing.

Do not add real-time AudioStream DSP.

Do not write runtime-generated WAV files.

Do not replace `pulse.wav`.

Do not commit or push.

TEMPEST-END-PULSAR-PRODUCTION-PITCH-PRESERVED-AUDIO-PREPARATION-LEVEL200-INTEGRATION-COMPLETE
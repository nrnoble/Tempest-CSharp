# Level 200 Production Pitch-Preserved Pulsar Audio Preparation Integration Report

Date: 2026-12-09

## Executive summary

Candidate implementation complete for a reusable production `SoundTouch.Net`
Pulsar preparation path activated only through development Level 200. The
authoritative `sfx/pulse.wav` remains unchanged. The 16-update Level 200
hazard uses exact original PCM baseline bypass. Non-baseline fixed-step hazard
durations prepare once in memory and reuse bounded voice aliases. No commit or
push was created.

## Starting Git/worktree state

- Branch: `master`
- Tracking: `origin/master`
- HEAD: `f9ed24debfa44e1ee309a160c6521f087589251e`
- Worktree already contained substantial tracked and untracked changes,
  including current Pulsar/recording/Level 200 work.
- These pre-existing edits were preserved. No reset, clean, stash, or unrelated
  restoration was performed.

## Authority and scope

This milestone follows the supplied substantive prompt and current repository
instructions. It implements only reusable audio preparation plus Level
200 activation. Production Levels 1-99 remain unchanged.

## Package verification

- Package ID: `SoundTouch.Net`
- Exact version: `2.3.2`
- NuGet package source: nuget.org
- NuGet catalog/license metadata: `LGPL-2.1-or-later`
- Nuspec license expression:
  `LGPL-2.1-or-later`
- Project URL: `https://github.com/owoudenberg/soundtouch.net`
- Package model: managed C# implementation with no native library payload
  requirement established for this package.
- Production project manifest changed:
  [src/Tempest.Game/Tempest.Game.csproj](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Tempest.Game.csproj)
- No test-project package reference was added.

No repository third-party-notice mechanism was found. The package manifest now
records the dependency; no separate license-document structure was invented.

## Architecture

[PulsarAudioPreparation.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Systems/PulsarAudioPreparation.cs)
owns source validation and in-memory PCM preparation. It verifies the source
SHA-256, mono/22050 Hz/PCM16 properties, 5880 source frames, baseline tolerance,
SoundTouch settings, prepared frame count, and tail mismatch policy.

[AudioSystem.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Systems/AudioSystem.cs)
owns loaded assets, prepared in-memory Raylib waves/sounds, bounded voice
aliases, target caching, target changes, restart reuse, and disposal.
Gameplay communicates only the effective hazard duration and Raylib playback
rate through `IAudioEvents.ConfigurePulsarPulse`.

No DSP is performed per frame or per pulse.

## Baseline bypass

The authoritative source is `sfx/pulse.wav`:

- SHA-256:
  `7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16`
- Mono
- 22050 Hz
- Signed PCM16
- 5880 frames
- Source duration: 266.666667 ms

The baseline tolerance is 0.01 ms. This is deliberately narrow and accounts
only for fixed-step/millisecond conversion precision. It leaves gameplay
timing untouched. The 16-update Level 200 target is 266.666667 ms and uses
`OriginalBaseline` with no SoundTouch processing.

## Effective-duration derivation

Level 200 quantizes CLI milliseconds to fixed updates at 60 Hz:

- Hazard updates = round(requested hazard ms * 60 / 1000)
- Effective hazard ms = hazard updates * 1000 / 60

Audio preparation receives only the effective value. For example:

- 12 updates = 200 ms
- 16 updates = 266.666667 ms
- 24 updates = 400 ms

## PCM and Raylib path

Non-baseline preparation uses:

- Mono processing
- 22050 Hz
- Channels 1
- Rate 1.0
- Pitch 1.0
- Tempo = source frames / target frames
- Default SoundTouch settings

Prepared short PCM is serialized into an ordinary in-memory PCM16 RIFF/WAV
byte array and loaded through Raylib's `LoadWaveFromMemory` and
`LoadSoundFromWave`. The temporary managed wave is unloaded after sound
creation. No runtime WAV file is written.

Natural tail differences up to 2 ms are accepted. A larger prepared-duration
tail mismatch fails clearly instead of clipping.

## Cache and playback rate policy

The implementation caches only the currently requested prepared target
duration and replaces it when the effective target changes. Baseline selection
restores the original voice set. The existing four-voice bounded pool semantics
remain intact.

`--pulsar-audio-rate` remains composable:

- 1.0 uses normal Raylib playback after preparation.
- Non-1.0 applies only to Raylib coupled pitch/rate after preparation.
- The startup output emits an explicit DEVELOPMENT-ONLY warning.
- Simulation timing is unchanged.

## Startup diagnostic

Level 200 startup now reports requested/effective cycle and hazard, effective
safe interval, preparation mode, source/prepared durations, requested/effective
Raylib playback rate. A non-1.0 rate emits a separate warning.

## CLI and recording semantics

- `--pulsar-cycle-ms`: complete 120-update-equivalent default cycle; changes
  pulse frequency/safe interval only.
- `--pulsar-hazard-ms`: quantized destructive interval; controls simulation and
  semantic preparation target.
- `--pulsar-audio-rate`: development-only post-preparation Raylib override.

Recording and visible/headless playback continue restoring effective cycle
updates, hazard updates, and audio-rate metadata. No PCM bytes are recorded.
Headless playback continues using silent events and does not require DSP.

## Source and test changes

Production:

- [PulsarAudioPreparation.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Systems/PulsarAudioPreparation.cs)
- [AudioSystem.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Systems/AudioSystem.cs)
- [AudioEvents.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Systems/AudioEvents.cs)
- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs)
- [Program.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Program.cs)
- [Tempest.Game.csproj](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Tempest.Game.csproj)

Focused tests:

- [PulsarAudioPreparationTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/PulsarAudioPreparationTests.cs)
- [Level200PulsarDiagnosticTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs)

Durable documentation:

- [TEMPEST-DEVELOPMENT-NOTES.md](/C:/Users/nrnob/source/repos/Tempest/TEMPEST-DEVELOPMENT-NOTES.md)
- [TEMPEST-BEHAVIOR-SPEC.md](/C:/Users/nrnob/source/repos/Tempest/TEMPEST-BEHAVIOR-SPEC.md)

## Validation

PASS:

- Package restore succeeded.
- Production project build succeeded.
- Focused Pulsar audio/Level 200 tests: 53 passed.
- Full test project: 2667 passed.
- Fresh non-incremental Release solution build: succeeded, 0 warnings, 0 errors.
- `git diff --check`: passed.

Automated coverage includes baseline 16-update selection, 200/400 ms fixed-step
preparation, cycle/hazard independence, in-memory WAV conversion, event sink
configuration, and the existing Level 200 mixed/death/recording regressions.

NOT RUN:

- Interactive baseline live runtime.
- Interactive non-baseline live runtime.

The project instructions prohibit Copilot from launching interactive gameplay
for manual acceptance. Manual smoke and listening remain Neal's responsibility.

## Level 200 and frozen behavior

Protected default Level 200 remains:

- 120 updates / 2000 ms total cycle
- 16 updates / 266.666667 ms hazard
- 104 updates / 1733.333 ms safe interval
- Audio playback rate 1.0

Production Levels 1-99 remain on existing pulse behavior. No Level 17 timing,
composition, or audio behavior was changed.

## Manual listening commands

Baseline:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Shorter fixed-step target:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 200 --pulsar-audio-rate 1
```

This resolves to 12 hazard updates / 200 ms.

Longer fixed-step target:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 400 --pulsar-audio-rate 1
```

This resolves to 24 hazard updates / 400 ms.

Manual listening commands remain documented for future reference. The
production-integrated manual acceptance status is recorded below as PASS.

## Manual acceptance

**PASS.** Neal manually play-tested the production-integrated Level 200 baseline
and prepared-audio cases. The working 2000-ms cycle / approximately 266.667-ms
unsafe calibration passes integrated gameplay. SoundTouch.Net prepared output
retains the accepted recognizable Pulsar pitch and sonic character for this use
case, and no blocking audio/runtime regression was observed.

The manual result establishes a working **MANUALLY ACCEPTED PROJECT
CALIBRATION**, not arcade-exact timing. Future MAME fine tuning remains
deferred.

## Unresolved items

- Exact future production-level durations remain UNKNOWN pending MAME
  calibration.
- Interactive Raylib audio startup/disposal smoke was not run by Copilot.
- No claim is made that SoundTouch is arcade hardware emulation.

## Git actions

No commit, stage, push, reset, clean, or stash was performed.

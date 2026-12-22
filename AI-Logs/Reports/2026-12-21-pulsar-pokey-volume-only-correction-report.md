# Tempest Pulsar POKEY Volume-Only Correction Report

## Disposition

**CANDIDATE IMPLEMENTATION: AUTOMATED VALIDATION PASS**

**MANUAL ACCEPTANCE: PENDING**

Paired prompt:
`AI-Logs/Prompts/2026-12-21-pulsar-pokey-volume-only-correction-prompt.md`

No staging, commit, or push was performed. The interactive game and MAME were
not launched. No additional ROM or GitHub investigation was performed.

## A. Correction

Changed:

- `src/Tempest.Game/Systems/TempestAudioPrograms.cs`
- `tests/Tempest.Game.Tests/PokeyAudioSynthesisTests.cs`

The Pulsar POKEY 2 channel-2 program now uses:

- AUDC2:
  `$D8,$DA,$DC,$DE,$D0,$D2,$D4,$D6`, repeating;
- AUDF2: `$B0` initially, then `$AF,$AE,$AD,...` on each two-IRQ command
  repetition;
- AUDC-first then AUDF update ordering when both registers are written at the
  same ROM sequencer tick;
- one update step every 6,144 POKEY clocks, or 246.09375 Hz;
- one eight-step cycle every 32.511905 ms, or 30.761719 Hz.

Every AUDC2 value has bit 6 set, selecting VOLUME_ONLY. The previous
`$01,$03,...,$0F` values had the distortion-mode nibble clear, so the shared
synthesizer selected the polynomial 17/5 noise path and produced the rejected
static-like carrier. The corrected VOLUME_ONLY path bypasses that carrier.

AUDF remains part of the faithful register stream even though it is inaudible
while VOLUME_ONLY is active.

No shared synthesis, PCM conversion, filtering, gain, playback, or audio-event
integration code was changed.

Evidence classes:

- register values, command cadence, ordering, and update mechanism:
  **ROM-BACKED**;
- 246.09375 Hz and 30.761719 Hz arithmetic: **ROM-BACKED calculation**;
- 22,050 Hz conversion, DC removal, edge envelope, and gain:
  **PROJECT TRANSLATION**.

## B. Audio characteristics

Focused production-path tests confirm:

- the repeating eight-step volume envelope;
- 30.76171875 Hz calculated modulation;
- a sharp `$DE` to `$D0` high-volume-to-zero transition;
- no clipped PCM;
- deterministic PCM generation;
- the existing output processing preserves the repeating rhythm;
- normalized 4-10 kHz energy is more than 2 times lower than the rejected
  polynomial-noise register program.

The candidate intentionally retains the existing output gain. Loudness, exact
perceptual similarity to the MAME recording, and the accepted arcade
rattlesnake character remain manual-listening questions. The implementation
does not reproduce every analog board/output characteristic of the arcade
hardware.

## C. Regression protection

The accepted bonus-life PCM is unchanged. Its SHA-256 is locked at:

`8D4EB3BD4F9EB7639024BCAC763759F2F880AF32B611FA0BF1B2C302B9CB15E8`

Focused tests also preserve:

- bonus-life register runs, duration, deterministic PCM, WAV, and events;
- safe-phase Pulsar audio start;
- destructive-phase Pulsar audio stop;
- one shared Pulsar sound for multiple actors;
- last-Pulsar and death cancellation;
- pause/resume and resource behavior;
- accepted Pulsar oscillator, phase, damage, collision, movement, supply, and
  configuration behavior.

## D. Validation

Focused POKEY suite:

```text
PokeyAudioSynthesisTests
PASS: Passed 10, Failed 0, Skipped 0
```

Combined audio/lifecycle/gameplay regression filter:

```text
PokeyAudioSynthesisTests
AudioEventTests
BonusLifeTests
PulsarBehaviorProductionTests
PulsarTimingProductionCorrectionTests
Level200PulsarDiagnosticTests
```

```text
PASS: Passed 178, Failed 0, Skipped 0
```

Fresh non-incremental Release build:

```text
dotnet build TempestCSharp.slnx -c Release --nologo --no-restore --no-incremental
PASS: 0 warnings, 0 errors
```

Whitespace:

```text
git diff --check
PASS
```

The command emitted only pre-existing LF/CRLF conversion warnings for unrelated
modified files. The full solution suite was intentionally not run.

## E. Starting and final repository state

Starting commit:

`1ed4bee33052ad6508c170afa7cfef4039934875`

Branch/tracking:

`master` / `origin/master`

The starting worktree already contained substantial tracked and untracked
changes in gameplay, telemetry, audio integration, documentation, and
AI-Logs. They were preserved. The existing untracked POKEY program and focused
test files were updated in place; unrelated files were not reset, cleaned,
stashed, staged, committed, pushed, or overwritten.

Accepted production checkpoint remains Levels 1-99, with Level 99 terminal and
Level 100+ unsupported.

## F. Manual acceptance

Use the repository's actual project path:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release -- --start-level 33
```

Compare:

1. the corrected Pulsar sound with the MAME reference;
2. rhythmic rattling and stepped amplitude;
3. loudness;
4. duration and phase synchronization;
5. multiple-Pulsar behavior;
6. absence of gameplay regressions.

**MANUAL ACCEPTANCE: PENDING**

No audio-fidelity or loudness acceptance is claimed before Neal completes this
listening comparison.

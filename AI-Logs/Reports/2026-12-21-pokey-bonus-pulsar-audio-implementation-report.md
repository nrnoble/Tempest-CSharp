# Tempest POKEY Bonus/Pulsar Audio Implementation Report

## Disposition

**CANDIDATE IMPLEMENTATION: AUTOMATED VALIDATION PASS**

**MANUAL ACCEPTANCE: PENDING**

No commit or push was performed. No Git staging was performed. The interactive
game and MAME were not launched. No NuGet/package or native dependency was
added.

Paired prompt:
`AI-Logs/Prompts/2026-12-21-pokey-bonus-pulsar-audio-implementation-prompt.md`

## A. Executive summary

Implemented the approved Option B from the investigation: a small managed C#
POKEY-inspired synthesizer specialized to the bonus-life and Pulsar register
programs. Bonus-life audio now uses the ROM AUDF descent program. Pulsar audio
now starts on safe-phase entry and stops at destructive entry through one
shared global voice.

Gameplay, scoring, bonus-life timing, Pulsar oscillator state, collision,
movement, supply, and level data were not changed.

## B. Starting state and authority

- Starting commit: `1ed4bee33052ad6508c170afa7cfef4039934875`
- Branch/tracking: `master` / `origin/master`
- Accepted production checkpoint: Levels 1-99; Level 99 terminal;
  Level 100+ unsupported.
- The starting worktree already contained substantial tracked and untracked
  work, including edits in `Program.cs` and `TempestGame.cs`.
- Those pre-existing edits were preserved and integrated around; none were
  reset, stashed, cleaned, staged, committed, or pushed.
- Authority: approved
  `2026-12-21-pokey-bonus-pulsar-audio-investigation-report.md`.

## C. Implementation

### Shared synthesis

`PokeyAudioSynthesis` implements:

- 1.512 MHz nominal chip clock;
- normal 28-clock channel prescaling;
- 8-bit AUDF divider state;
- pure square generation;
- 5-bit and 17-bit polynomial generators;
- relevant AUDC controls: pure tone, volume-only, NOTPOLY5, and volume nibble;
- deterministic timestamped register updates;
- integer POKEY-clock/sample-boundary conversion without cumulative rounding
  drift;
- box-average downsampling, 20 Hz DC removal, 2 ms attack, 4 ms release, and
  gain clamping;
- mono PCM16 output at 22,050 Hz.

Polynomial counters advance at the chip clock. Channel dividers advance through
the 28-clock prescaler. This is a deliberately bounded POKEY audio subset; it
does not add serial, pot, linked-channel, alternate-clock, or complete-chip
features.

### ROM programs

`TempestAudioPrograms` contains:

- bonus block 4 initial `AUDC4=$A8`, then `AUDF4=$40`;
- all seven 64/48/32/24/20/18/16 divider descents;
- one POKEY IRQ every 6,144 chip clocks (246.09375 Hz);
- bonus `AUDC4=0` termination at IRQ 295;
- Pulsar `AUDF2=$02`;
- Pulsar repeating odd AUDC volume sequence
  `$01,$03,$05,$07,$09,$0B,$0D,$0F`;
- a 100 ms bounded playback guard after the effective safe interval so Raylib
  completion cannot precede the gameplay stop event.

### Audio integration and lifecycle

- Bonus uses an in-memory ROM-derived WAV buffer through the existing
  `AudioSystem`.
- Pulsar safe entry emits one `PulsarPulse` start event.
- Destructive entry emits `PulsarPulseStop`.
- `AudioSystem` plays one prepared Pulsar voice rather than stacking voices.
- Last-Pulsar removal, player death, level exit, and wave replacement stop the
  active program through a playback-only cancel operation.
- Pause paths use Raylib sound pause/resume so simulation and audio position
  remain frozen independently.
- Audio callbacks never control simulation state or timing.

## D. Fidelity classification and boundaries

- POKEY clock, addresses, register values, divider sequences, IRQ ordering,
  bonus termination, and Pulsar safe/destructive event relationship:
  **ROM-BACKED**.
- The fractional conversion, bounded output scaling, DC removal, edge envelope,
  and averaged 22,050 Hz conversion: **PROJECT TRANSLATION /
  REFERENCE-DERIVED implementation policy**.
- The model does not reproduce arcade board analog filtering or every POKEY
  peripheral feature.
- No direct MAME audio capture or correlation occurred in this milestone.
- Audio character remains a candidate until Neal's listening comparison.

## E. Regression protection

Focused production-path contracts verify:

- one bonus sound event for qualifying scoring awards and accepted bonus
  animation/scoring behavior;
- safe-phase Pulsar start, destructive-phase stop, and one shared event for
  overlapping Pulsars;
- cleanup on last-Pulsar disappearance and player death;
- accepted configured and production Pulsar timing/oscillator behavior;
- bonus, attract mode, exit/transition, recording/playback, and representative
  Levels 18 and 200 behavior.

## F. Changed files

New production files:

- `src/Tempest.Game/Systems/PokeyAudioSynthesis.cs`
- `src/Tempest.Game/Systems/TempestAudioPrograms.cs`

Modified production files:

- `src/Tempest.Game/Systems/BonusLifeAudioSynthesis.cs`
- `src/Tempest.Game/Systems/AudioSystem.cs`
- `src/Tempest.Game/Systems/AudioEvents.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Program.cs`

New test file:

- `tests/Tempest.Game.Tests/PokeyAudioSynthesisTests.cs`

Modified focused/regression tests:

- `tests/Tempest.Game.Tests/AudioEventTests.cs`
- `tests/Tempest.Game.Tests/BonusLifeTests.cs`
- `tests/Tempest.Game.Tests/PulsarBehaviorProductionTests.cs`
- `tests/Tempest.Game.Tests/PulsarTimingProductionCorrectionTests.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`

## G. Validation

Final fresh Release build:

```text
dotnet build TempestCSharp.slnx -c Release --nologo --no-restore --no-incremental
PASS: 0 warnings, 0 errors
```

Final combined focused/regression test filter:

```text
PokeyAudioSynthesisTests
BonusLifeTests
AudioEventTests
PulsarAudioPreparationTests
PulsarBehaviorProductionTests
PulsarTimingProductionCorrectionTests
Level200PulsarDiagnosticTests
GameplayRecordingTests
AttractModeTests
ExitLaneControlTests
Level18ProductionTests
```

Result:

```text
PASS: Passed 353, Failed 0, Skipped 0
```

Additional prior focused run after the core implementation:

```text
PASS: Passed 181, Failed 0, Skipped 0
```

`git diff --check`:

```text
PASS
```

Unrelated existing files emitted the repository's known LF/CRLF conversion
warnings; no whitespace error was reported.

The full solution suite was intentionally not run, per task scope.

## H. Fallback

The previous accepted implementations remain available:

- `BonusLifeAudioSynthesis.CreateLegacyPcm16()` preserves the previous
  hand-fitted contour and frame count.
- `PulsarAudioPreparation` and `sfx/pulse.wav` remain intact.
- `TempestAudioPrograms.UseRomInformedAudioCandidate` is the narrow internal
  selection point. Setting it to `false` restores the prior bonus source and
  maps destructive-phase entry back to the existing Pulsar WAV path.
- The historical assets were not deleted or modified.

## I. Manual acceptance

From the repository root, candidate listening commands:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release -- --start-level 33
```

Use the Level 33 run to evaluate safe-entry start, destructive-entry
termination, the one-global-program behavior with multiple Pulsars, loudness,
noise character, duration, and lack of gameplay changes.

For an early bonus-life award:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release -- --start-level 33 --StartingScore 19990 --BonusLives 20000
```

Compare the bonus sound against the supplied `sfx/bonus.wav` and an original
arcade/MAME award during Neal's manual session.

No audio-fidelity acceptance is claimed.

## J. Git and next step

- No files were staged.
- No commit or push was created.
- Unrelated tracked and untracked work remains preserved.
- Candidate implementation is ready for Neal's manual listening review.
- Next authorization should address acceptance/closeout separately, or a
  rollback/correction if Neal rejects the audio candidates.

Completion token: `TEMPEST-END-POKEY-BONUS-PULSAR-AUDIO-IMPLEMENTATION`

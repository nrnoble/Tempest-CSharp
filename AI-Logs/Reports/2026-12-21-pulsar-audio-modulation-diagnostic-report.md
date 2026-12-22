# Pulsar Audio Modulation Diagnostic Report

## Executive summary

Implemented the development-only `--modulation` candidate. The option changes
only the repetition timing of the eight-step ROM-derived Pulsar volume
program. The gameplay oscillator, event lifecycle, bonus-life synthesis,
sample rate, and Raylib playback rate remain unchanged.

**MANUAL ACCEPTANCE: PENDING**

## Starting state and scope

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `1ed4bee33052ad6508c170afa7cfef4039934875`.
- The worktree already contained extensive tracked and untracked audio,
  gameplay, documentation, test, recording, and unrelated development work.
  That work was preserved and the modulation change was integrated into the
  existing ROM-informed Pulsar candidate.
- No staging, commit, push, interactive game launch, MAME launch, or ROM
  investigation was performed.

## Implementation

### Command line

`--modulation <Hz>` accepts finite invariant-culture values from 1 through
120 Hz. Missing values, inline syntax, duplicates, values outside the range,
NaN, infinity, zero, negative, and non-numeric values are rejected. The option
is accepted as an audio-only override for interactive file playback without
altering recording identity.

The omitted value is the exact ROM-derived nominal
`246.09375 / 8 = 30.76171875` Hz, displayed as approximately 30.76 Hz.
Explicit `30.76` Hz synthesizes at 30.76 Hz rather than silently replacing the
request with the exact nominal value.

Evidence classification: the nominal sequencer relationship and eight volume
values are **ROM-BACKED** from the existing accepted POKEY translation. The
range and command-line override are **DEVELOPMENT-ONLY / PROJECT DECISION**.

### Synthesis timing

Each amplitude update is scheduled from its absolute step index:

`round(step * POKEY_clock_Hz / (modulation_Hz * 8))`

This quantizes each update to the nearest 1.512 MHz POKEY clock without
accumulating period-rounding error. AUDC remains VOLUME_ONLY and preserves:

`D8, DA, DC, DE, D0, D2, D4, D6`

AUDF ordering is retained but remains inaudible under VOLUME_ONLY. The
existing high-pass/DC filter, gain, PCM16 conversion, 22,050 Hz sample rate,
playback guard, and lifecycle remain in place.

## Files changed or extended

- `README.md` — documented range, meaning, recording behavior, and launch
  example.
- `src/Tempest.Game/Debug/DebugController.cs` — parsed and validated the
  option and accepted it in gameplay-file modes.
- `src/Tempest.Game/Program.cs` — wired the option to `AudioSystem`, added
  help text, and reported the active modulation.
- `src/Tempest.Game/Systems/AudioSystem.cs` — cached the selected modulation,
  invalidated/regenerated the safe-phase PCM only when needed, and retained
  voice/resource ownership.
- `src/Tempest.Game/Systems/TempestAudioPrograms.cs` — added deterministic
  modulation scheduling and synthesis metadata.
- `tests/Tempest.Game.Tests/PulsarAudioModulationTests.cs` — added CLI,
  register schedule, PCM, drift, determinism, clipping, rhythm, and playback
  compatibility tests.
- Paired `AI-Logs` prompt/report records.

## Measured generated PCM

The post-filter amplitude-envelope autocorrelation was measured over
1.9-second synthesized buffers:

| Requested | Measured | Peak PCM magnitude |
|---:|---:|---:|
| 30.76 Hz | 30.796089 Hz | 4924 |
| 40 Hz | 39.945652 Hz | 4612 |
| 50 Hz | 50.113636 Hz | 4353 |
| 60 Hz | 59.918478 Hz | 4173 |
| 70 Hz | 69.778481 Hz | 4024 |

The small differences are the estimator's PCM-block quantization, not
cumulative synthesis drift. Schedule tests also verified every update cycle
against the absolute fractional formula. Generated samples were deterministic
and did not reach either PCM16 clipping endpoint.

## Preservation checks

- Bonus-life PCM remained covered by its accepted SHA-256 baseline and passed.
- Pulsar gameplay cycle, safe/destructive transitions, damage, movement, and
  supply code were not modified.
- Existing Pulsar audio-event start/stop behavior and global-program sharing
  passed the focused event/behavior tests.
- Multiple-Pulsar and lifecycle behavior remained covered by the existing
  production Pulsar suites.
- The modulation value does not enter gameplay recording startup identity.
- No new dependency, native library, external binary, language runtime, or
  sample-rate/playback-speed coupling was added.

## Validation

Focused test command:

```powershell
dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj --filter "FullyQualifiedName~PulsarAudioModulationTests|FullyQualifiedName~PokeyAudioSynthesisTests|FullyQualifiedName~AudioEventTests|FullyQualifiedName~BonusLifeTests|FullyQualifiedName~PulsarTimingProductionCorrectionTests|FullyQualifiedName~PulsarBehaviorProductionTests|FullyQualifiedName~Level200PulsarDiagnosticTests" --blame-hang-timeout 3m -v minimal
```

Result: **PASS** — 214 tests, 0 failed, 0 skipped.

Fresh Release build:

```powershell
dotnet build TempestCSharp.slnx -c Release --no-incremental -v minimal
```

Result: **PASS** — 0 warnings, 0 errors.

`git diff --check`: **PASS**, with only pre-existing line-ending warnings for
unrelated files.

## Manual acceptance handoff

Run from the repository root:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 30.76
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 40
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 50
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 60
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 70
```

No cadence is claimed arcade-faithful. Neal's manual listening comparison
remains the final acceptance authority.

## Git disposition

No files were staged, committed, or pushed. Unrelated starting tracked and
untracked work remains preserved. The candidate stops before final closeout.

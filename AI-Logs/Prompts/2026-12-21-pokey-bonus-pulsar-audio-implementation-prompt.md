# Tempest C#: Implement ROM-Informed POKEY Bonus-Life and Pulsar Audio

## Task

Implement a focused managed C# POKEY-inspired audio synthesizer and use it for
the bonus-life and Pulsar sounds while preserving accepted gameplay behavior
and the existing Raylib audio infrastructure.

This is a candidate implementation and automated-validation milestone. Do not
commit, push, launch the interactive game, launch MAME, or perform another
broad ROM/GitHub investigation.

## Mandatory authority and integrity

- Read `AI-Logs/Reports/2026-12-21-pokey-bonus-pulsar-audio-investigation-report.md`.
- The investigation is approved and recommends Option B: a small reusable
  register-driven managed C# POKEY-inspired synthesizer.
- Use its established ROM register programs, update timing, source references,
  and validation recommendations.
- Consult the local ROM disassembly only for a specific implementation
  ambiguity.
- Verify exactly one standalone `TEMPEST-END-...` completion token before
  repository action.

## Architecture constraints

- Remain C#/.NET and use the existing Raylib audio playback infrastructure.
- Do not add JavaScript, Python, native libraries, external executables,
  language runtimes, native audio-emulation DLLs, or NuGet packages.
- Implement only the POKEY features required by the two sound programs, not a
  complete POKEY emulator.
- Generate deterministic in-memory mono PCM16 at 22,050 Hz.
- Preserve deterministic 60 Hz gameplay timing independently of audio
  generation and playback.

## Shared POKEY synthesis requirements

Implement:

1. Tempest's nominal 1.512 MHz clock.
2. The normal 28-clock prescaler.
3. 8-bit AUDF divider behavior.
4. Pure square generation.
5. 5-bit and 17-bit polynomial generation.
6. Relevant AUDC distortion/control decoding, including NOTPOLY5 and volume.
7. Deterministic register-update timing and PCM generation.
8. Appropriate output scaling and DC removal with no clipping or avoidable
   boundary clicks.

## Bonus-life ROM program

- POKEY #1 channel 4.
- Initial AUDF4 `$40`; AUDC4 `$A8`.
- Seven descending AUDF runs:
  `$40->$01`, `$30->$01`, `$20->$01`, `$18->$01`, `$14->$01`,
  `$12->$01`, `$10->$01`.
- One decrement per 246.09375 Hz sequencer update.
- Preserve the decoded command ordering and termination at approximately
  1.199 seconds.
- Preserve exactly one sound event per qualifying award, including one for a
  multiple-life scoring award and the starting-level completion life.
- Do not depend on or modify `sfx/bonus.wav`.

## Pulsar ROM program

- POKEY #2 channel 2.
- AUDF2 `$02`.
- AUDC2 odd-volume sequence `$01,$03,$05,$07,$09,$0B,$0D,$0F`, repeating.
- Use the investigation's 17-bit polynomial with 5-bit gating interpretation.
- Start one global program on safe-phase entry when at least one Pulsar exists.
- Terminate/mute it on destructive-phase entry.
- Do not create one sound per Pulsar.
- Stop stale sound when the last Pulsar disappears, on death/reconstruction,
  level exit, game-over, and pause/resume handling as applicable.
- Change only the audio-event relationship, never the accepted oscillator,
  phase durations, collision behavior, movement, supply, or level data.

## Fallback and accepted behavior

- Preserve a simple source-level way to restore the previous bonus and Pulsar
  sounds if Neal rejects the candidates.
- Preserve all accepted Levels 1-99 behavior, recorded gameplay, attract mode,
  leaderboard, transitions, bonus-life scoring/animation, and Pulsar gameplay.
- Preserve the existing Pulsar WAV and other assets as read-only references.

## Focused automated tests

Add focused POKEY-core, ROM-program, and production-path tests covering:

- Clock, prescaler, AUDF, pure tone, 5-bit and 17-bit polynomials.
- AUDC controls, NOTPOLY5, volume, deterministic bounded PCM, and termination.
- Bonus register schedule, IRQ timing, duration, deterministic output, and
  one event per qualifying award.
- Pulsar register schedule, odd-volume progression, global safe-start,
  destructive-stop, multiple Pulsars, last-Pulsar cleanup, and death cleanup.
- Bonus scoring/animation and Pulsar oscillator/collision/level-transition
  regression behavior.

Run focused tests with bounded execution, a fresh Release build, and
`git diff --check`. Do not run the full solution suite without a concrete
regression reason.

## Repository protection and reporting

- Inspect and preserve the pre-existing tracked and untracked worktree state.
- Do not reset, clean, stash, overwrite unrelated files, stage, commit, push,
  or create another worktree.
- Do not modify protected recordings, screenshots, ROMs, reference assets,
  telemetry, or Test Player work.
- Save this prompt and a paired implementation report with descriptive
  date-prefixed names under `AI-Logs/Prompts/` and `AI-Logs/Reports/`.
- The report must identify implementation, fidelity, regression protection,
  exact validation counts, fallback, and manual acceptance status.

## Completion

Stop after implementation, focused validation, and reporting. Mark
`MANUAL ACCEPTANCE: PENDING` and provide actual launch commands for Neal's
listening evaluation. No Git closeout is authorized.

TEMPEST-END-POKEY-BONUS-PULSAR-AUDIO-IMPLEMENTATION

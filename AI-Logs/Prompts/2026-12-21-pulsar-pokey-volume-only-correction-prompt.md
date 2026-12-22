# Tempest C#: Correct Pulsar POKEY Audio Register Program

**Task class:** Focused candidate implementation and automated validation.

**Authority:** Use
`AI-Logs/Reports/2026-12-21-pulsar-audio-rhythm-investigation-report.md`.
Its corrected Pulsar decoding supersedes the earlier AUDC noise program while
the accepted bonus-life findings remain valid.

## Objective

Replace the rejected Pulsar polynomial-noise program with the ROM-backed
volume-only program on POKEY 2 channel 2:

- AUDF2 begins at `$B0` and follows the ROM decrement command.
- AUDC2 repeats `$D8,$DA,$DC,$DE,$D0,$D2,$D4,$D6`.
- Every AUDC value sets VOLUME_ONLY.
- Sequencer updates occur every 6,144 POKEY clocks at 246.09375 Hz.
- The eight-step amplitude cycle is 30.761719 Hz.

Keep the existing POKEY synthesis engine, PCM processing, audio integration,
100 ms playback guard, gain policy, and Raylib playback unchanged.

## Preservation and scope

Preserve accepted bonus-life audio exactly, Pulsar safe-entry/destructive-entry
lifecycle, one global Pulsar program, cancellation behavior, pause/resume, and
all accepted Pulsar gameplay timing, damage, collision, movement, and level
configuration.

Do not modify the shared synthesizer unless a concrete defect blocks the
volume-only program; if that occurs, stop rather than redesign it. Preserve all
unrelated tracked and untracked work. Do not inspect unrelated protected media.

No interactive game or MAME launch. Do not perform additional ROM or GitHub
investigation. Do not stage, commit, or push.

## Validation

Add focused deterministic coverage for:

- initial AUDF2, subsequent AUDF progression, exact AUDC sequence, update
  cadence, and register ordering;
- VOLUME_ONLY on every AUDC update and no polynomial-noise selection;
- approximately 30.76 Hz repeating stepped amplitude modulation;
- sharp high-volume-to-zero transition and reduced high-frequency noise;
- deterministic, bounded PCM generation and preserved filtering;
- accepted bonus-life PCM identity;
- existing Pulsar audio events and gameplay timing.

Run focused Pulsar/POKEY/audio-event/bonus-life/gameplay regressions, a fresh
Release build, and `git diff --check` with explicit timeouts. Do not run the
full solution suite without a correction-specific reason.

Report passed, failed, skipped, timeout, blocked, canceled, or partial outcomes
exactly. Create a paired dated report with manual acceptance marked pending and
a working task-specific launch command. Do not claim fidelity acceptance before
Neal performs the listening comparison.

TEMPEST-END-PULSAR-POKEY-VOLUME-ONLY-CORRECTION

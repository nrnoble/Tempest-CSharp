# Tempest C#: Configurable Pulsar Audio Modulation

## Objective

Implement a development-only `--modulation` command-line option for manually
calibrating the complete repetition frequency of the ROM-informed Pulsar
eight-step volume sequence without changing accepted gameplay behavior.

## Required behavior

- Omitted option: preserve the ROM-derived nominal frequency, approximately
  30.76 Hz (`30.76171875` Hz).
- Support examples at `30.76`, `40`, `50`, `60`, and `70` Hz.
- Accept finite invariant-culture values from 1 through 120 Hz.
- Reject zero, negative, non-numeric, NaN, infinity, missing, inline,
  out-of-range, and duplicate values with the existing CLI conventions.
- Apply the frequency to the complete eight-step amplitude pattern, not to
  individual steps, gameplay timing, Raylib playback rate, sample rate, or
  overall game speed.
- Keep the ROM-derived AUDC values in order and VOLUME_ONLY mode:
  `$D8,$DA,$DC,$DE,$D0,$D2,$D4,$D6`.
- Use deterministic fractional timing at POKEY clock resolution and avoid
  cumulative drift.
- Preserve the Pulsar audio start/stop lifecycle, single global sound, player
  death/exit/pause behavior, playback guards, and resource ownership.
- Preserve the accepted bonus-life waveform and PCM baseline.
- Preserve the accepted Pulsar gameplay oscillator and all simulation timing.
- Do not add dependencies or launch the interactive game or MAME.

## Tests and validation

Add focused deterministic tests for parsing, the eight-step register sequence,
VOLUME_ONLY behavior, requested PCM frequency, drift, determinism, clipping,
the post-filter rhythm, and differing frequencies. Run relevant POKEY,
bonus-life, audio-event, Pulsar timing, and diagnostic tests. Run a fresh
Release build and `git diff --check`.

This is a candidate implementation milestone. Do not stage, commit, or push.
Automated acceptance does not establish arcade fidelity.

## Documentation and reporting

Save this prompt and a paired concise implementation report in `AI-Logs`.
Report the supported range, timing implementation, measured PCM frequencies,
preserved behavior, validation, working launch commands, and limitations.

**MANUAL ACCEPTANCE: PENDING**

TEMPEST-END-PULSAR-AUDIO-MODULATION-DIAGNOSTIC

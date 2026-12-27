# Tempest: Add Automatic MP4 Output Naming

Date: 2026-12-26

## Completion-token and integrity requirements

This is a substantial Tempest candidate-implementation correction.

Use the current active uncommitted MP4 implementation. Preserve unrelated
tracked and untracked files, ignore unrelated editor content, do not inspect
images or video frames, do not launch interactive gameplay, and do not stage,
commit, or push.

## Objective

Make the output filename optional for the silent offline MP4 exporter. With
only an input recording, replace its final `.json` extension with `.mp4` in the
same directory while preserving capitalization and other filename characters.

## Default and explicit behavior

- `--export-playback-video "recording.json"` derives `recording.mp4`.
- Existing completed MP4 files are never overwritten.
- Automatically select the first available name in the sequence `recording.mp4`,
  `recording-2.mp4`, `recording-3.mp4`, and so on, including gaps.
- Do not alter existing files and do not insert a period before the number.
- Preserve `--export-playback-video "recording.json" "custom-output.mp4"`.
- Explicit destinations retain current validation and overwrite rejection and
  never receive automatic numeric suffixes.

## Safety and preservation

Select the default before FFmpeg starts. Handle relative and absolute input
paths, spaces, existing numbered files, gaps, missing input, invalid or
inaccessible directories, and input/output aliasing. Use atomic reservation
or an equivalent mechanism so simultaneous exports cannot overwrite one
another. Retain existing temporary output finalization and cleanup behavior.
Failure or cancellation must remove reservations and must not leave a
misleading completed MP4.

Do not change rendering, hidden graphics setup, dimensions, frame rate, H.264
settings, FFmpeg behavior beyond output-path handling, deterministic playback,
gameplay, recording formats, audio, controls, or the existing VectorRenderer
content.

## Validation and documentation

Add focused tests for derived paths, suffixing, gaps, explicit behavior,
relative/absolute paths, spaces, invalid paths, concurrency, failure/cancel
cleanup, and unchanged deterministic export behavior. Run only focused tests,
an appropriate Release build, and `git diff --check`. A full conversion is not
required when focused coverage is sufficient.

Update README with separate default-naming and explicit-naming examples and
document numeric suffixing plus overwrite protection. Save this prompt and the
paired correction report at the required 2026-12-26 AI-Logs paths. Do not
modify historical reports or durable behavior notes before manual acceptance.

## Completion report

Report implementation and files changed, automatic and existing-file behavior,
focused tests, Release build, limitations, the exact manual command, and that
manual acceptance remains pending.

TEMPEST-END-MP4-AUTOMATIC-OUTPUT-NAMING-CORRECTION

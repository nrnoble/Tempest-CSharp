# Tempest: Implement Silent Offline Playback-to-MP4 Export

Date: 2026-12-26

## Objective

Implement the accepted first MP4 export candidate: convert existing deterministic
Tempest gameplay recordings to silent 960x1280 H.264/YUV420p MP4 at 60 FPS
without visible real-time playback.

## Required behavior

- Reuse `GameplayRecordingFile`, `GameplayPlaybackSession`, production
  `TempestGame`, recorded input, and the existing `VectorRenderer`.
- Add `--export-playback-video <recording.json> <output.mp4>` and optional
  `--ffmpeg-path <full-path-to-ffmpeg.exe>`.
- Branch before normal Raylib window/audio and interactive gameplay setup.
- Resolve FFmpeg from PATH or the explicit full path, verify bounded startup
  and libx264 capability, and stream raw frames directly to FFmpeg.
- Use a hidden Raylib graphics context and full-canvas render texture, then
  crop the accepted centered portrait viewport to 960x1280.
- Preserve each recorded simulation tick, seed, startup configuration, normal
  gameplay/HUD, transition presentation, visible renderer behavior, screenshots,
  recording format, and final deterministic state.
- Do not initialize an audio device, implement audio/live recording, recalculate
  adaptive Test Player decisions, or impose real-time pacing.
- Exclude development diagnostics and playback overlays from exported frames.
- Validate the input, format, output path, FFmpeg, path identity, and no-overwrite
  behavior.
- Handle startup failure, broken pipes, bounded diagnostics, nonzero exit,
  disk failure, cancellation, finalization, and incomplete-file cleanup.
- Report duration, frame count, elapsed time, effective FPS, real-time
  multiplier, output bytes, and final path.

## Validation and records

Add focused tests for recording validation, tick/frame count, dimensions,
orientation/crop, deterministic final state, no audio initialization, encoder
failure, cancellation cleanup, and visible/playback compatibility. Perform one
short bounded real export and inspect its MP4 metadata. Run focused
regressions, a fresh Release build, and `git diff --check`.

Update `README.md` and write the paired report at:

`AI-Logs/Reports/2026-12-26-silent-offline-mp4-export-implementation-report.md`

Do not modify historical reports or durable behavior notes. Do not inspect
unrelated recordings/screenshots/videos, launch interactive gameplay, stage,
commit, or push. Preserve the pre-existing worktree and stop after automated
validation for Neal's manual visual acceptance.

TEMPEST-END-SILENT-OFFLINE-MP4-EXPORT-IMPLEMENTATION

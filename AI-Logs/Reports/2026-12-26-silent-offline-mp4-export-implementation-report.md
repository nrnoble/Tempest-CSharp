# Silent Offline Playback-to-MP4 Export Implementation Report

Date: 2026-12-26

## Executive summary

Implementation candidate **PASS**. The project can now convert a supported
deterministic `GameplayRecordingFile` to a silent 960x1280 H.264/YUV420p MP4
through an external FFmpeg process. Export branches before ordinary Raylib
window/audio initialization, uses a hidden graphics context and the production
`VectorRenderer`, advances exactly one fixed simulation tick per output frame,
and does not impose real-time pacing.

Manual visual acceptance remains pending. No interactive gameplay was launched.
No audio or live-recording path was implemented.

## Starting state and authority

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD:
  `195f7c6cfe126a9d201b8dbc8a0a188aaf4b1209` —
  `Close out accepted gameplay speed and observation controls`
- Pre-existing tracked modification preserved:
  `tests/Tempest.Game.Tests/AttractModeTests.cs`
- Pre-existing untracked material preserved, including `.cursor/`, historical
  AI-Logs, `TEMP/`-adjacent content, and test output directories.
- Primary implementation authority:
  `AI-Logs/Reports/2026-12-26-mp4-video-export-feasibility-investigation-report.md`
- Accepted design is a **PROJECT DECISION** candidate. Automated validation is
  implementation evidence, not visual arcade-fidelity acceptance.

## Scope and design

### CLI and lifecycle

Added:

```text
--export-playback-video <recording> <output.mp4>
[--ffmpeg-path <full-path-to-ffmpeg.exe>]
```

The export branch runs before ordinary command parsing, visible window setup,
input setup, game-loop setup, and Raylib audio initialization. It rejects
incompatible options, missing recording/output values, relative explicit
FFmpeg paths, unsupported recording files, duplicate selectors, zero-frame
recordings, non-MP4 outputs, input/output aliasing, and existing destinations.

### Deterministic playback

`PlaybackVideoExporter`:

1. Loads a validated recording.
2. Restores startup configuration and `GameplayPlaybackSession`.
3. Uses `SilentAudioEvents.Instance`.
4. Calls `StepForward()` once for every output frame.
5. Captures the resulting completed state.
6. Writes exactly one packed RGB24 frame to the encoder.

No ticks are skipped and no adaptive Test Player policy is evaluated.

### Rendering

`VectorRenderer.Draw` retains visible begin/end behavior and its screenshot
callback. Reusable vector drawing content was separated into `DrawContent`.
Presentation-mode validation remains before `BeginDrawing`, preserving the
headless failure contract.

`HiddenPlaybackFrameRenderer`:

- requests a hidden Raylib window;
- initializes no audio device;
- creates a full 1600x1280 render texture;
- invokes the same production draw content used by the visible renderer;
- reads RGB24 pixels back from the completed render texture;
- converts OpenGL bottom-up readback to top-down frame order;
- crops the centered portrait viewport to 960x1280; and
- leaves far-left development diagnostics outside the exported viewport.

The synthetic crop/orientation contract verifies exact bottom-up row reversal
and centered crop arithmetic. The real hidden-context run completed on this
system.

### FFmpeg integration

`IPlaybackVideoEncoder` and `IPlaybackVideoEncodingSession` isolate the encoder
behind a replaceable abstraction. `FfmpegPlaybackVideoEncoder` resolves
`ffmpeg.exe` through `PATH` or an explicit full path.

Startup capability validation:

- is bounded to 15 seconds;
- drains bounded diagnostic text;
- requires successful FFmpeg startup; and
- requires the `libx264` encoder.

Encoding streams raw RGB24 frames through stdin using:

- H.264 (`libx264`, software);
- YUV420p;
- 960x1280;
- 60 frames per second;
- no audio;
- `veryfast` preset and CRF 18;
- MP4 fast-start finalization.

FFmpeg writes to a unique temporary MP4. Cancellation, broken pipes, nonzero
exit, timeout, process/disk failure, or final-move failure aborts encoding and
removes the incomplete temporary file. The requested destination appears only
after successful encoder completion and exists-check validation.

## Changed files

### Production

- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Tempest.Game.csproj`
- `src/Tempest.Game/Debug/PlaybackVideoExportCli.cs`
- `src/Tempest.Game/Debug/PlaybackVideoExporter.cs`
- `src/Tempest.Game/Debug/PlaybackVideoEncoder.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/Rendering/HiddenPlaybackFrameRenderer.cs`
- `src/Tempest.Game/Rendering/PortraitFramePacker.cs`

### Tests and documentation

- `tests/Tempest.Game.Tests/PlaybackVideoExportTests.cs`
- `README.md`

### Required continuity records

- `AI-Logs/Prompts/2026-12-26-silent-offline-mp4-export-implementation-prompt.md`
- this report

No historical report or durable behavior document was modified.

## Automated validation

### Focused export contracts

Release-filter result:

- 9 new export tests in `PlaybackVideoExportTests`
- PASS as part of 136 export/renderer/screenshot tests
- 0 failed

Coverage includes:

1. recording rejection before encoder/renderer initialization;
2. exactly one tick/frame and exact output frame count;
3. 960x1280 output dimensions;
4. exact crop and bottom-up-to-top-down orientation conversion;
5. deterministic final simulation state;
6. no Raylib audio device initialization;
7. encoder failure abort behavior;
8. cancellation and incomplete-output deletion;
9. existing output/input alias protection;
10. real short FFmpeg plus hidden-Raylib export when FFmpeg is available.

### Playback, recording, renderer, and screenshot regressions

Release results:

- 136 passed: export, display configuration, screenshot capture, and Atari
  vector-renderer groups.
- 110 passed: gameplay playback session, recording, and headless playback
  groups.
- 0 failed in the final runs.

An initial combined run was stopped after it exposed two test/process ordering
issues during development:

- unit fakes still used `.bin` output paths after the production `.mp4` rule;
- Atari/legacy validation had moved behind `BeginDrawing`, causing a native
  Raylib crash in a headless test.

Both root causes were corrected. The final bounded groups above replaced that
incomplete combined validation.

### Release build

Executed:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore --target:Rebuild
```

Result: **PASS** — 0 warnings, 0 errors.

### Bounded end-to-end export

Input: generated deterministic version-2 test recording, 120 fixed ticks.

Export CLI measurement:

- Recording duration: 2.000 seconds
- Frames processed: 120
- Conversion elapsed: 1.936 seconds
- Effective encoding FPS: 61.98
- Conversion speed: 1.03x real time
- Output size: 54,923 bytes
- Output:
  `c:\Users\nrnob\.copilot\session-state\eb07c4d9-4cc7-4849-b06a-1f3302cf7422\files\mp4-export-validation\silent-offline-export.mp4`

The 1.03x result is a single measured short-run sample, not a performance
target or general claim.

FFprobe validation:

- Codec: `h264`
- Codec type: one `video` stream
- Pixel format: `yuv420p`
- Resolution: 960x1280
- Frame rate: 60/1 average and reported
- Duration: 2.000000 seconds
- Decoded frames: 120
- Container: MP4-compatible `mov,mp4,m4a,3gp,3g2,mj2`
- Audio streams: none

### Diff check

Final `git diff --check`: **PASS**.

## Git disposition

- No files staged.
- No commit created.
- No push attempted.
- Pre-existing tracked `AttractModeTests.cs` modification preserved and not
  incorporated into this milestone's changes.
- Pre-existing untracked and protected user/reference material preserved.
- Test-result artifacts were not modified or cleaned by this task.

## Exact manual export command

Using an explicit FFmpeg location:

```powershell
dotnet run --project src\Tempest.Game -- --export-playback-video "recording.json" "output.mp4" --ffmpeg-path "C:\path\to\ffmpeg.exe"
```

Using FFmpeg from `PATH`:

```powershell
dotnet run --project src\Tempest.Game -- --export-playback-video "recording.json" "output.mp4"
```

## Known limitations

- Silent video only; synchronized/offline audio is intentionally deferred.
- Live capture is intentionally absent.
- A working hidden OpenGL-capable Raylib context is required.
- FFmpeg and `libx264` are external runtime requirements and are not installed,
  downloaded, redistributed, or modified by the project.
- Software encoding throughput depends on GPU readback, processor load, disk
  speed, and FFmpeg. The measured short run is not a sustained-performance
  guarantee.
- Manual visual review is still required for geometry, HUD, crop, orientation,
  transitions, and normal gameplay presentation.

## Acceptance status and next step

Automated implementation validation: **PASS**.

Manual visual acceptance: **PENDING NEAL**.

Do not update durable behavior/development notes until Neal accepts the candidate.
The next step is Neal's bounded visual export review using the exact command
above; do not launch interactive gameplay from this implementation task.

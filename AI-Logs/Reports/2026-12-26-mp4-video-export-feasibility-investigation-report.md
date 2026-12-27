# Tempest MP4 Video Export Feasibility Investigation

Date: 2026-12-26

## Executive conclusion

**Feasibility: YES, with a bounded graphics-context implementation and a separately staged audio path.**

Existing versioned gameplay recordings contain sufficient deterministic startup metadata and per-tick input to reproduce gameplay without a live player. `GameplayPlaybackSession` already provides the simulation-only stepping seam needed by an exporter. The current renderer does not provide an offscreen frame API, but Raylib 8.1 exposes hidden-window configuration, render textures, and GPU-to-CPU image readback. Those APIs make an offline exporter technically practical, although actual hidden-context operation, readback throughput, orientation, and accelerated speed remain **unverified engineering expectations**, not demonstrated performance.

The simplest maintainable architecture is:

1. Offline playback only.
2. A hidden Raylib graphics context, with no Raylib audio device.
3. One render texture at the selected output dimensions.
4. Step simulation once per 60 Hz tick and render after the step.
5. Pipe raw frames directly to an FFmpeg process for H.264/MP4 encoding.
6. Ship or configure a compatible FFmpeg distribution rather than implement media interop in the game.
7. Add synchronized audio only after silent export is reliable.

## Starting state and authority

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `195f7c6cfe126a9d201b8dbc8a0a188aaf4b1209` — `Close out accepted gameplay speed and observation controls`
- Pre-existing tracked modification: `tests/Tempest.Game.Tests/AttractModeTests.cs`
- Pre-existing untracked material was present under `.cursor/`, `AI-Logs/`, `TEMP/`-adjacent content, and test output directories.
- No production, test, README, durable-document, historical-log, or Git-state changes were made.
- No dependency was installed, no interactive game was launched, and no build/test was run.

Current active production source was inspected. No screenshots, frame images, recordings, videos, or unknown visual assets were examined.

## Verified source findings

### Deterministic recording and playback

- `GameplayRecordingFile` serializes startup configuration, random seed, duration, and one contiguous `SimulationTick` per recorded input frame. Loading validates format, exact frame count, order, and metadata.
- `PlayerInputReplay` restores omitted/default ticks and exposes `GetFrame`.
- `GameplayPlaybackSession.StepForward()` applies the same playback input gates and calls `TempestGame.RunOneStep`, then advances the playback boundary.
- `GameplayPlaybackSession.FromRecording()` creates a production `TempestGame` from recording metadata.
- `HeadlessGameplayPlaybackRunner` proves that the simulation can already run without `Program`'s visible game loop and without presentation initialization. It substitutes `SilentAudioEvents.Instance`.

Relevant source:

- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Debug/GameplayPlaybackSession.cs:62`
- `src/Tempest.Game/Debug/HeadlessGameplayPlaybackRunner.cs`
- `src/Tempest.Game/Systems/PlayerInputReplay.cs`
- `src/Tempest.Game/TempestGame.cs:1038`

### Timing

- `TempestGame.RunOneStep` is the deterministic simulation tick.
- Normal interactive pacing is 60 target frames per second through `InteractiveSpeedOptions.NormalTargetFramesPerSecond` and `Raylib.SetTargetFPS`.
- The current `Program` loop advances visible playback with `GameplayPlaybackSession.StepForward()` and immediately renders through `VectorRenderer.Draw`. That loop has no accumulator independent of display pacing.
- Consequently, an exporter must not reuse the visible `while` loop for speed. It should own an explicit recording loop, advancing exactly one simulation tick per output frame.

Relevant source:

- `src/Tempest.Game/Debug/InteractiveSpeedOptions.cs`
- `src/Tempest.Game/Program.cs:790`
- `src/Tempest.Game/Program.cs:1532`

### Rendering

- `VectorRenderer` contains the accepted vector presentation and supports the full host canvas and centered portrait viewport.
- `DisplayConfiguration` defines:
  - Host window: 1600x1280.
  - Portrait logical composition: 600x800.
  - Portrait output viewport: 960x1280 at host offset X=320.
- `VectorRenderer.Draw` directly calls `Raylib.BeginDrawing`, clears the background, draws the frame, invokes an optional capture callback before `EndDrawing`, and then presents.
- The existing `PlaybackScreenshotCapture` route calls `Raylib.TakeScreenshot`, which writes a PNG through the screen buffer. It demonstrates a completed-frame capture point, but is unsuitable as the primary video transport because it is synchronous, disk-based, and coupled to the visible window.

Relevant source:

- `src/Tempest.Game/Rendering/DisplayConfiguration.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs:689`
- `src/Tempest.Game/Debug/PlaybackScreenshotCapture.cs`
- `src/Tempest.Game/Program.cs:1040`

### Raylib offscreen capability

The locally installed Raylib-cs 8.1 binding documentation exposes:

- hidden-window query/configuration support;
- `LoadRenderTexture`;
- `BeginTextureMode` / `EndTextureMode`;
- `LoadImageFromTexture`;
- `LoadImageFromScreen`;
- image memory export and unload APIs.

This supports an architecture in which Raylib still initializes a graphics context but does not show a normal interactive window, draws the existing vectors into an FBO-backed render texture, and reads pixels to managed/unmanaged memory. It does not prove that every CI machine or headless session has an OpenGL-capable context.

### Audio

- `TempestGame` emits semantic `IAudioEvents` events during `RunOneStep`, including movement, shots, collisions, destruction, Zaps, zooms, bonus life, and Pulsar start/stop.
- These events are simulation-timed, but the event interface itself carries no tick or sample timestamp. An exporter can assign timestamps only because it controls the surrounding `StepForward` call.
- `AudioSystem` requires `Raylib.InitAudioDevice()` and creates/plays Raylib `Sound` voices. It enforces per-event voice policies: a restarted Player Shot, rotating Player Move voice, and up to four voices for other events.
- Pulsar audio configuration and stopping are stateful and may involve prepared or synthesized PCM.
- `SilentAudioEvents` currently discards all event history.
- The project already contains raw PCM synthesis for Bonus Life and Pulsar paths, and existing WAV loading supports ordinary and embedded-MP3-in-WAV assets.

Relevant source:

- `src/Tempest.Game/Systems/AudioEvents.cs`
- `src/Tempest.Game/Systems/AudioSystem.cs:40`
- `src/Tempest.Game/Systems/AudioAssetLoader.cs`
- `src/Tempest.Game/Systems/BonusLifeAudioSynthesis.cs`
- `src/Tempest.Game/Systems/PokeyAudioSynthesis.cs`
- `src/Tempest.Game/TempestGame.cs:1038`

## Feasibility assessment

### 1. Can existing recordings be converted to MP4?

**Verified feasibility:** The recording and simulation portions are ready for deterministic, frame-independent conversion.

**Reasonable engineering expectation:** An exporter can step the recording at full speed, render each resulting boundary, read the completed texture, and feed raw video frames to an H.264 encoder.

**Unresolved:** no production code or prototype currently demonstrates the graphics readback and encoder path end-to-end.

### 2. Can rendering occur without a visible interactive window?

**Reasonable engineering expectation: YES.** The recommended route is a hidden Raylib window used only to establish the OpenGL graphics context, with all actual drawing directed into a `RenderTexture2D`.

This cannot be achieved by calling the current `VectorRenderer.Draw` unchanged because it owns `BeginDrawing`/`EndDrawing` and targets the default framebuffer. A future renderer boundary should separate:

- the complete draw-content operation; from
- the target setup/commit operation used by the visible game.

The offscreen path can then call the same draw-content method inside `BeginTextureMode`/`EndTextureMode`.

**Unresolved implementation risks:**

- hidden-window behavior on remote/headless Windows;
- minimum graphics/driver requirements;
- RenderTexture orientation when loaded to CPU memory;
- alpha/color-space/line-rasterization differences between screen and FBO;
- GPU readback synchronization;
- whether `LoadImageFromTexture` preserves exact visible output.

### 3. Is faster-than-real-time conversion practical?

**Technically practical, but not guaranteed.**

There is no reason for simulation to wait for the wall clock. The limiting work becomes:

- one deterministic simulation step per tick;
- one full frame render;
- one GPU-to-CPU readback;
- raw-frame transfer/copy;
- H.264 and, later, audio encoding.

At 60 video FPS:

- 1600x1280 RGBA is about 7.8 MiB per frame, or roughly 469 MiB/s of uncompressed raw pixel transfer before crop/conversion.
- The recommended 960x1280 portrait crop is about 4.7 MiB per frame, or roughly 281 MiB/s.

That data volume means conversion may be faster than real time on a capable GPU/CPU/encoder, but could also be near or below real time. No numeric multiplier should be claimed until a bounded prototype measures:

1. render time;
2. readback time;
3. pipe/copy time;
4. encode time;
5. end-to-end frame rate;
6. deterministic output state.

Do not promise acceleration. Expose progress and elapsed throughput; allow export to continue at its sustainable rate.

### 4. Which encoder should be used?

| Approach | Complexity | Dependencies | Performance | Reliability/maintenance | Distribution/licensing |
|---|---:|---|---|---|---|
| Windows Media Foundation | High | Windows COM APIs; no extra binary | Potentially good, including hardware encoder availability | Windows-supported platform API, but substantial managed interop and codec/format plumbing | Windows-only; fewer external FFmpeg obligations, but codec/patent terms remain platform/legal considerations |
| FFmpeg executable + managed wrapper/process | Low-medium | External `ffmpeg.exe` and FFMpegCore or a focused `Process` pipe | Excellent; mature libx264 or available hardware encoders; audio muxing | Best-supported practical toolchain for MP4/H.264/AAC | Must distribute/configure a known FFmpeg build and preserve notices/source requirements according to its exact LGPL/GPL and codec build; H.264 patent terms may matter |
| FFMediaToolkit | Medium-high | Managed NuGet plus FFmpeg shared DLLs | Good in-process encoder | Smaller integration surface than raw bindings, but native ABI/version loader remains project-owned | MIT wrapper; FFmpeg native build obligations and codec licensing still apply |
| FFmpeg.AutoGen | High | Managed bindings plus matching FFmpeg shared libraries and unsafe/native interop | Potentially best in-process control | Highest maintenance burden for this game; native lifetime, format, packet, mux, audio, and error handling are all explicit | MIT bindings; same FFmpeg build and codec obligations |

**Recommendation: FFmpeg executable, preferably behind a small exporter/encoder abstraction, with FFMpegCore only if its piping API materially reduces code.**

This is the best-supported balance of:

- standard MP4/H.264 output;
- broad codec support;
- reliable muxing;
- native AAC support;
- mature command-line diagnostics;
- an easily isolated process boundary;
- minimal game-side unsafe/native code.

For a first milestone, the game can stream packed RGB or RGBA rawvideo into FFmpeg stdin and send MP4 to a normal output file. This avoids millions of intermediate PNG files. FFmpeg is allowed to perform RGB-to-YUV420p conversion and use an explicit 60 fps stream.

Media Foundation remains the fallback only if Windows-only deployment and zero external encoder binary are hard requirements. Its main disadvantage is the amount of COM sample/media-type/audio-mux interop required; that risk outweighs the present no-binary advantage.

### 5. Can synchronized gameplay audio be included?

**Yes, but not by simply recording the current Raylib device output.**

The current `AudioSystem` is a real-time output sink. It requires an initialized audio device and delegates playback/voice overlap to Raylib. Offline replay at 10x or 100x would not preserve its sound timing, and capturing system audio would make the result dependent on wall-clock scheduling and an output device.

A deterministic offline path should instead:

1. Replace `IAudioEvents` with an export event collector.
2. Assign each `Play`, `Stop`, and audio-configuration call the current simulation tick.
3. Decode/pre-render PCM assets without playing them.
4. Mix events into a mono/stereo float or PCM16 timeline at a selected sample rate.
5. Apply the same Player Shot, Player Move, voice-limit, stop, pitch, and Pulsar semantics as `AudioSystem`.
6. Write a temporary PCM/WAV stream or pipe it to FFmpeg with H.264 video.

The existing event boundary and PCM synthesis make this feasible. It is still materially more work than silent video because exact live mixer semantics, asset sample rates/formats, clipping/limiting, looping, Pulsar stopping, and event/sample alignment must be reproduced and tested.

Therefore:

- **Stage 1:** silent MP4.
- **Stage 2:** offline PCM event mixer and AAC muxing.

An audio device is not architecturally required for an offline event/PCM path, but Raylib asset decoding must be validated without one. A managed WAV/MP3 decoder or a separate FFmpeg audio-decode step may be needed if device-free Raylib wave decoding is insufficient.

### 6. Is live MP4 recording worth implementing?

**Not as the first implementation. Offline playback conversion should be prioritized.**

Live recording would place blocking GPU readback, frame copying, process piping, and potentially encoder backpressure on the same user-facing loop as:

- input polling;
- `TempestGame.RunOneStep`;
- Adaptive Test Player decisions;
- audio-device mixing.

A slow readback or encoder can therefore reduce responsiveness and slow or irregularly pace the visible 60 Hz loop. Audio could also continue in real time while simulation/rendering stalls, causing drift.

A live design is possible with pooled buffers, a bounded asynchronous writer queue, and real-time policy choices, but it introduces:

- nondeterministic queue pressure;
- dropped-frame or delayed-export decisions;
- GPU synchronization in the main path;
- memory pressure;
- A/V clock drift;
- gameplay impact under load.

This is unnecessary for the primary objective because recordings already exist.

### 7. Principal architectural risks

1. **Renderer target coupling.** The draw-content logic is mixed with default-framebuffer begin/end calls.
2. **Framebuffer fidelity.** FBO output must match the accepted window's colors, line placement, clipping, and portrait transforms.
3. **Orientation/pixel format.** GPU readback convention and FFmpeg raw-input format must be explicit and tested.
4. **Aspect-ratio decision.** Exporting the 1600x1280 host canvas preserves the exact desktop window but produces a 5:4 image with large side margins. Cropping to the 960x1280 portrait viewport preserves the intended 3:4 gameplay presentation.
5. **Readback throughput.** This is likely the main speed ceiling.
6. **Encoder process lifecycle.** Broken pipes, stderr draining, cancellation, disk-full errors, and finalization must be surfaced rather than silently producing a success-shaped partial MP4.
7. **FFmpeg distribution and licensing.** Exact binary provenance, codec configuration, notices, architecture selection, and replacement behavior must be controlled.
8. **Audio semantic equivalence.** Real-time Raylib voice behavior and offline mixing must have a deliberately tested equivalence policy.
9. **Post-game and overlay scope.** A future CLI must decide whether export is pure gameplay with VectorRenderer, or reproduces all visible playback overlays and other presentation screens.
10. **Recording compatibility.** Export should reject unsupported historical recording/schema combinations using the existing validation rather than inventing defaults.

## Smallest maintainable implementation plan

This is a proposed future milestone only; none of it was implemented.

### Milestone A: silent offline MP4

1. Add an explicit `--export-playback-video <recording> <output.mp4>` CLI branch before normal window/audio startup.
2. Load and validate through `GameplayRecordingFile.LoadRecording`.
3. Initialize a hidden Raylib window solely for graphics. Do **not** initialize `AudioDevice`; pass `SilentAudioEvents` to playback.
4. Refactor `VectorRenderer` minimally into:
   - `DrawContent(...)`, containing the existing accepted vector operations;
   - a visible `Draw(...)` wrapper retaining current `BeginDrawing`/`EndDrawing`;
   - an exporter-only render-texture target path.
5. Decide whether to render directly at the cropped 960x1280 viewport or render 1600x1280 and crop before pipe. Rendering directly requires preserving the exact camera/viewport translation; rendering full and cropping is lower-risk initially.
6. For each recorded tick:
   - call `StepForward()`;
   - draw the resulting state into the render texture;
   - read the completed image;
   - crop/orient if required;
   - write one packed raw frame to FFmpeg stdin.
7. Use H.264, YUV420p, constant 60 fps, a documented quality/preset, and normal MP4 fast-start/mux finalization.
8. Drain encoder stderr and propagate all load, render, pipe, disk, cancellation, and process failures.
9. Add focused tests for:
   - frame count equals recording duration;
   - one simulation step per frame;
   - no audio-device path;
   - crop/output dimensions and row orientation;
   - encoder exit/failure reporting;
   - deterministic final game state matching headless playback.
10. Measure, but do not assert, accelerated throughput. Compare one bounded short recording against its expected source state and, after separate visual review, against a visible screenshot sequence.

### Milestone B: synchronized audio

1. Implement an `IAudioEvents` export collector with tick timestamps and configuration history.
2. Build a deterministic offline PCM mixer reproducing `AudioSystem` event and voice semantics.
3. Validate device-free loading of every WAV/embedded-MP3 asset and synthesized source.
4. Produce exactly `durationTicks / 60` seconds of PCM, including any intentional final tails.
5. Pipe PCM and raw video to FFmpeg, encoding AAC and H.264 into the same MP4.
6. Add event-timestamp and sample-count tests around shot, movement, stop, Pulsar, and overlapping voices.

## Decisions requiring Neal's approval

1. Output canvas: exact 1600x1280 host window versus cropped 960x1280 portrait gameplay. Recommendation: **960x1280 3:4 crop**.
2. FFmpeg distribution: user-configured binary versus project-pinned redistributed binary. Recommendation: begin with a configurable binary and explicit version check; decide redistribution separately.
3. Initial scope: silent offline only versus bundled synchronized audio. Recommendation: **silent offline first**.
4. Encoder defaults: H.264 quality/preset/profile and whether hardware H.264 is an optional setting. Recommendation: software x264-compatible default for reproducibility, hardware encoder optional later.
5. Export overlay behavior: normal gameplay plus HUD only, or visible playback paused/debug overlays. Recommendation: gameplay/HUD only; no debug controls.

## Validation and disposition

Validation classification: **PASS for read-only architecture investigation; performance and graphics/audiovisual operation remain UNVERIFIED.**

Evidence used:

- current repository source and C# project configuration;
- locally installed Raylib-cs 8.1 API documentation;
- Microsoft Media Foundation documentation;
- FFmpeg licensing documentation;
- current public FFMpegCore, FFMediaToolkit, and FFmpeg.AutoGen project documentation.

No test suite or Release build was required because production code was not changed. A future implementation must have a bounded rendering/encoding prototype, focused tests, Release validation, and Neal's visual/audio acceptance before production use.

## Final assessment

Tempest can reliably be converted from deterministic playback into MP4 if it is implemented as an offline, graphics-context-backed frame pipeline. Accelerated conversion is feasible but not yet demonstrated and may be bounded by GPU readback and H.264 encoding. FFmpeg is the recommended encoder boundary because it minimizes project-specific media interop while providing mature MP4/H.264/AAC support. Synchronized audio is feasible through a tick-timestamped PCM mixer but should be deferred until silent video is correct. Live recording is not worth the added gameplay-interference risk for this objective.

Manual acceptance status: **not applicable to this read-only investigation; future implementation requires visual and audio acceptance.**

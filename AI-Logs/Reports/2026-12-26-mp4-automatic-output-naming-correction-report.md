# MP4 Automatic Output Naming Correction Report

Date: 2026-12-26

## Executive summary

Implementation candidate **PASS**. The silent offline MP4 export command now
accepts only the recording path and derives a same-directory MP4 path from the
recording name. Default destinations use the first available `-2`, `-3`, and
subsequent suffix. Explicit destinations remain unchanged and fail when they
already exist.

An atomic create-new reservation protects the selected output name from
concurrent exports. Reservations are removed before the existing temporary
MP4 finalization, and all failure and cancellation paths retain cleanup.

No interactive gameplay, screenshot analysis, or video-frame inspection was
performed. Manual acceptance remains pending.

## Starting state and authority

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD:
  `195f7c6cfe126a9d201b8dbc8a0a188aaf4b1209` —
  `Close out accepted gameplay speed and observation controls`
- Worktree began with active tracked and untracked MP4 exporter changes plus
  unrelated pre-existing work.
- Current MP4 exporter source was the implementation authority, with the
  correction prompt defining the naming behavior.
- The correction is a candidate **PROJECT DECISION / PROJECT TRANSLATION**.
  Automated results do not establish manual acceptance.

## Scope and design

### CLI

`--export-playback-video` now accepts:

```powershell
--export-playback-video "recording.json"
--export-playback-video "recording.json" "output.mp4"
```

The optional `--ffmpeg-path` remains valid after either form. Help text and
README examples were updated.

### Automatic path selection

For omitted output:

1. Use the resolved recording path.
2. Replace the final extension with `.mp4`.
3. Try the base MP4 first.
4. Try `-2`, `-3`, and subsequent integer suffixes until a name is available.
5. Preserve the base filename's capitalization and all other characters.

Paths are selected in the recording directory for both relative and absolute
inputs.

### Reservation and cleanup

Each selected destination is atomically reserved with `FileMode.CreateNew`.
Existing or concurrently reserved destinations are skipped only for automatic
naming. Explicit destinations throw a clear availability/overwrite error.
The reservation is removed immediately before the established FFmpeg temporary
file is moved to the final MP4 with no-overwrite semantics.

Encoding failure, cancellation, validation failure, and rendering/encoder
startup failure dispose the reservation. A final zero-length or missing output
is rejected and a zero-length destination is removed.

The export behavior continues to use the existing temporary FFmpeg output and
H.264 settings. No encoding parameters or renderer behavior changed.

## Files changed by this correction

- `README.md`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Debug/PlaybackVideoExportCli.cs`
- `src/Tempest.Game/Debug/PlaybackVideoExporter.cs`
- `tests/Tempest.Game.Tests/PlaybackVideoExportTests.cs`
- `AI-Logs/Prompts/2026-12-26-mp4-automatic-output-naming-correction-prompt.md`
- `AI-Logs/Reports/2026-12-26-mp4-automatic-output-naming-correction-report.md`

`VectorRenderer`, hidden rendering, portrait frame packing, FFmpeg encoding
settings, gameplay, audio, recording format, and playback controls were not
modified by this correction.

## Focused validation

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~PlaybackVideoExportTests" --no-restore --verbosity minimal
```

Result: **PASS** — 15 passed, 0 failed, 0 skipped.

Coverage includes:

- derived same-directory default naming;
- filename capitalization and spaces;
- relative and absolute recording inputs;
- base, `-2`, `-3`, and `-4` selection;
- numbered sequence gaps;
- explicit output parsing and unchanged destination;
- existing explicit output rejection and input/output alias rejection;
- missing recording and invalid output extension;
- concurrent automatic exports selecting separate files;
- failure and cancellation cleanup;
- unchanged deterministic frame count and final state;
- silent/no-audio playback;
- bounded real FFmpeg conversion when available.

## Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore --verbosity minimal
```

Result: **PASS** — 0 warnings, 0 errors.

## Diff and Git state

`git diff --check`: **PASS** with no whitespace errors.

No files were staged, committed, or pushed. Pre-existing tracked changes in
`VectorRenderer.cs`, `Tempest.Game.csproj`, `AttractModeTests.cs`, and unrelated
untracked files were preserved. The active untracked MP4 implementation files
remain untracked because this task did not authorize staging.

## Limitations and acceptance

- The destination reservation is released immediately before the existing
  no-overwrite final move. A hostile or unrelated process can create the
  destination in that narrow interval, causing the export to fail safely
  rather than overwrite it.
- Durable behavior/development-note updates are intentionally deferred.
- Manual MP4 naming and usability acceptance is pending.

Exact manual command:

```powershell
dotnet run --project src\Tempest.Game --configuration Release -- --export-playback-video "TEMP\GameplayRecordings\Levels1-16.json"
```

Expected result: the first available `Levels1-16.mp4`,
`Levels1-16-2.mp4`, or later suffix is created beside the recording without
modifying existing MP4 files.

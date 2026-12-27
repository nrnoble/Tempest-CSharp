# F4 Mouse Recapture and Confinement Correction Report

## Executive summary

**Automated result: PASS. Manual acceptance: PENDING.**

The F4 candidate defect was corrected without changing the accepted F3 layout or
restoration path. The root cause was a conflicting Raylib cursor-mode call, not a
failure of Blaster input acquisition: recapture called `DisableCursor` and then
`HideCursor`. In the installed Raylib 8.1.0 native DLL, `DisableCursor` selects
GLFW disabled mode (`0x34003`, hidden and confined), while `HideCursor` selects
hidden-only mode (`0x34002`) and therefore replaced confinement. Internal state
then claimed capture while the native mode remained hidden-only.

## Starting state and scope

- Branch: `master`, tracking `origin/master`.
- Starting HEAD:
  `8c3d25b2273d3c15ad8df4835a4765a6c8d3811b`
  (`Close out accepted silent MP4 playback export`).
- The task began with the active uncommitted F3/F4 implementation candidate and
  unrelated tracked/untracked work. No unrelated state was reverted, staged, or
  absorbed.
- Production range remains Levels 1-99; Level 99 is terminal and Level 100+ is
  unsupported. This correction changes no level behavior.
- No historical report, protected recording, screenshot, image, or video was
  modified or inspected.

## Verified root cause

Local inspection of the installed Raylib 8.1.0 Windows x64 native library
established:

- `DisableCursor` calls GLFW input-mode setup with cursor mode `0x34003`
  (`GLFW_CURSOR_DISABLED`).
- `HideCursor` calls the same native setter with `0x34002`
  (`GLFW_CURSOR_HIDDEN`).
- Cursor mode is not an independent visibility bit: the second call replaced the
  disabled mode. This exactly matches Neal's observation that the cursor was
  hidden and Blaster movement resumed while the pointer could still escape.
- `MouseCaptureController.IsCaptured` was set to true when the recapture action
  was emitted, so a failed/overwritten native mode could disagree with the
  controller state indefinitely. There was no separate native capture proof and
  no subsequent request.

## Correction

- Added an injectable `IMouseCaptureDevice` boundary.
- `RaylibMouseCaptureDevice.Capture` now calls only `Raylib.DisableCursor`, which
  is Raylib's documented locking API and native hidden/confining mode.
- Release uses `EnableCursor` followed by `ShowCursor`.
- Focus regain schedules exactly one deferred recapture on the following
  observation. A subsequent blur cancels the pending request; there is no retry
  loop or every-frame capture polling.
- A focused left-click recaptures only while released. Mouse movement alone
  cannot request recapture.
- Recapture is reported as a held-input reset. Existing input-boundary
  suppression consumes the recapture click, discards pending movement, and
  suppresses the first delta after capture before normal spinner movement
  resumes.
- The F3 window transition, geometry restoration, responsive presentation, and
  render dispatch were not modified by this correction.

## Changed paths for this correction

- `src/Tempest.Game/Systems/VisibleWindowController.cs`
- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/FullscreenMouseCaptureTests.cs`
- `AI-Logs/Prompts/2026-12-27-f4-mouse-recapture-confinement-correction-prompt.md`
- `AI-Logs/Reports/2026-12-27-f4-mouse-recapture-confinement-correction-report.md`

README already describes F4 focus-return recapture. It was not changed while
manual acceptance remains pending.

## Automated validation

### Focused F4/F3 tests

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~FullscreenMouseCaptureTests" -v minimal
```

**PASS:** 22 passed, 0 failed, 0 skipped.

Coverage includes release visibility, release idempotence, focus-loss
preservation, bounded deferred focus recapture, native capture request counting,
hidden-only cursor state not proving capture, click recapture and held-click
consumption, movement-only non-recapture, delta suppression, held-control reset,
and existing F3 layout/restoration contracts.

### Focused input/playback/adaptive regressions

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-build --filter "FullyQualifiedName~InputSystemTests|FullyQualifiedName~StartingLevelSelectionTests|FullyQualifiedName~VisiblePlaybackControllerTests|FullyQualifiedName~RecordingFileRoundTripsFormatMetadataAndEveryInputField|FullyQualifiedName~SerializedRecordingReplaysTheCapturedSequenceFromTheSameSeed|FullyQualifiedName~LiveSensitivityRecordsEffectiveInputWithoutAddingRecordingMetadata|FullyQualifiedName~VisibleModeRecordingCapturesExecutedInputsWithoutChangingPlayback" -v minimal
```

**PASS:** 97 passed, 0 failed, 0 skipped.

### Release build

```text
dotnet build TempestCSharp.slnx --configuration Release --no-incremental -v minimal
```

**PASS:** 0 warnings, 0 errors.

### Diff integrity

```text
git diff --check
```

**PASS:** no whitespace errors.

## Platform limitation

Automated tests verify the controller transitions and that production capture is
requested through the Raylib locking boundary. Raylib exposes no supported
`IsCursorDisabled`/native cursor-mode query, and this task prohibits launching
the interactive game. Actual OS-level confinement therefore remains a manual
acceptance item for Neal in both windowed and borderless fullscreen modes.

## Manual acceptance

Status: **PENDING**.

No interactive game was launched. Validate the freshly built candidate with:

```text
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build
```

Verify:

1. Windowed F4 release, cursor visibility, focus transfer, focus-return
   recapture/confinement, and normal Blaster movement.
2. Focused click recapture without shot, menu selection, or abnormal delta.
3. The same F4 sequence after F3 borderless fullscreen, with unchanged visuals.

## Git disposition

No files were staged. No commit or push was performed. Existing unrelated
tracked and untracked work, including the separate `AttractModeTests.cs`
correction, remains preserved.

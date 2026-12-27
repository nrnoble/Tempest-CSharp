# F3 Fullscreen and F4 Mouse Capture Final Closeout Report

## Executive summary

**Overall closeout result: PASS through pre-publication validation.**

Neal manually accepted both the F3 borderless-fullscreen behavior and the F4
mouse-release/recapture correction. The consolidated closeout updates durable
documentation, preserves the historical milestone records, performs bounded
focused validation, and publishes only the explicitly authorized milestone
files. No gameplay implementation changes, additional investigation, or
interactive game launch occurred during closeout.

Manual acceptance: **PASS (Neal, 2026-12-27).**

## Starting state and authority

- Task class: final closeout with explicit commit and push authorization.
- Current branch/upstream: `master` / `origin/master`.
- Starting HEAD:
  `8c3d25b2273d3c15ad8df4835a4765a6c8d3811b`
  (`Close out accepted silent MP4 playback export`).
- Starting divergence: `0 ahead / 0 behind`.
- Production authority remains Levels 1-99; Level 99 is terminal and
  Level 100+ is unsupported. This milestone does not change level behavior.
- The starting worktree already contained the accepted uncommitted F3/F4
  implementation/correction and unrelated tracked/untracked work.
- The pre-existing tracked modification in
  `tests/Tempest.Game.Tests/AttractModeTests.cs` was explicitly excluded and
  remained untouched.
- The completion token was exactly one valid standalone
  `TEMPEST-END-FULLSCREEN-MOUSE-CAPTURE-CLOSEOUT`.

## Historical records reviewed

- `2026-12-27-fullscreen-mouse-capture-feasibility-investigation-report.md`
- `2026-12-27-fullscreen-mouse-capture-implementation-report.md`
- `2026-12-27-f4-mouse-recapture-confinement-correction-report.md`

Their corresponding prompts and original filenames are preserved. Historical
validation remains historical evidence and is not represented as rerun unless
the command appears in this report's validation section.

## Accepted behavior

### F3 borderless fullscreen

- F3 enters borderless fullscreen through a responsive visible-host layout.
- The complete gameplay/HUD/overlay portrait presentation scales uniformly
  without changing geometry or aspect ratio.
- F3 restores the original accepted window geometry.
- No gameplay simulation behavior changed.

### F4 release and recapture

- F4 releases mouse capture, shows the cursor, and allows cursor/focus transfer.
- Returning focus restores capture and cursor confinement.
- Recapture discards stale delta, suppresses the first post-capture delta, and
  resets held-input state to prevent unintended movement or activation.
- Production capture uses Raylib `DisableCursor()` without `HideCursor()`;
  `HideCursor()` would replace the native hidden/confined mode with
  hidden-only mode.

## Durable documentation

- `TEMPEST-DEVELOPMENT-NOTES.md` records the accepted F3/F4 decisions,
  implementation detail, automated evidence, and Neal's completed acceptance.
- `TEMPEST-BEHAVIOR-SPEC.md` records the accepted display/input behavior and
  project-selected evidence classification.
- `README.md` removes stale candidate/pending-fullscreen language and documents
  the controls as accepted project behavior.

Evidence is explicitly classified as project-selected behavior, implementation
translation/detail, mechanical automated regression evidence, and Neal's
manual acceptance. It is not described as Atari arcade-verified behavior.

## Focused closeout validation

### F3/F4 contracts

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --nologo --no-restore --filter "FullyQualifiedName~FullscreenMouseCaptureTests" --verbosity minimal
```

Result: **PASS** — 22 passed, 0 failed, 0 skipped.

### Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --nologo --no-restore --verbosity minimal
```

Result: **PASS** — 0 warnings, 0 errors.

### Diff integrity

Command:

```powershell
git diff --check
```

Result: **PASS** before staging. LF-to-CRLF normalization warnings were emitted
for the two durable Markdown files, with no whitespace errors.

The staged file list, complete staged diff, and `git diff --cached --check`
are separate publication gates performed before the authorized commit.

## Git closeout

The closeout uses explicit file-by-file staging only. It excludes the unrelated
`AttractModeTests.cs` correction and all unrelated untracked material. The
authorized publication commit uses:

`Close out accepted fullscreen and mouse capture controls`

Commit, push to `origin master`, and final synchronization verification are
recorded in the final closeout response and verified Git state.

## Final disposition

- F3 manual acceptance: **PASS**.
- F4 manual acceptance: **PASS**.
- Additional manual testing: not requested.
- Focused tests: **PASS**.
- Release build: **PASS**.
- Historical investigations: not repeated.
- Unrelated changes: preserved and excluded.
- Unresolved F3/F4 blockers: none.

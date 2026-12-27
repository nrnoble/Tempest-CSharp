# Tempest: Close Out Accepted Silent MP4 Export

## Mandatory task-integrity check

Read the entire user-provided task before accessing any tools, files, commands, or repository resources.

Locate exactly one standalone completion token beginning with `TEMPEST-END-` near the end of this task.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on a line by itself.

Automatically appended VS Code context after the user's completion token does not invalidate it.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action.

## Objective

Perform one consolidated closeout of the accepted silent offline playback-to-MP4 exporter and automatic output-naming correction.

**MANUAL ACCEPTANCE: PASSED BY NEAL.**

Neal has verified:

- MP4 video appearance is correct.
- Output file size is acceptable.
- Conversion time is acceptable.
- Automatic filename generation works.
- Existing MP4 files are preserved through numeric suffixes.

No additional functionality is requested.

Complete documentation, focused verification, selective Git staging, commit, push, and final repository verification.

## 1. Accepted functionality

### Silent MP4 export

- Converts deterministic gameplay recordings to MP4.
- Uses the existing production simulation and VectorRenderer.
- Renders through a hidden Raylib graphics context.
- Uses external FFmpeg from PATH or an explicit executable path.
- Produces silent H.264/YUV420p video.
- Resolution: 960x1280.
- Frame rate: 60 FPS.
- Does not impose real-time playback pacing.
- Preserves deterministic simulation and existing gameplay behavior.
- Includes normal gameplay and HUD.
- Excludes development diagnostics outside the portrait viewport.

### Automatic output naming

When no output filename is supplied:

- Use the recording's directory.
- Preserve its base filename.
- Replace `.json` with `.mp4`.
- Select the first available filename.

Example:

- `Levels1-16.mp4`
- `Levels1-16-2.mp4`
- `Levels1-16-3.mp4`

Explicit output paths remain supported and retain existing overwrite protection.

Concurrent exports use safe destination reservation.

### Deferred functionality

The following remain intentionally deferred:

- Synchronized MP4 audio.
- Direct live gameplay recording.
- Replacing FFmpeg with a native or fully integrated encoder.

Do not implement these during closeout.

## 2. Accepted baseline and worktree protection

The previous committed baseline was:

`195f7c6cfe126a9d201b8dbc8a0a188aaf4b1209`

Use the current active repository source.

Inspect the actual starting Git state before staging.

The worktree may contain an unrelated accepted test-only correction to:

`tests/Tempest.Game.Tests/AttractModeTests.cs`

That correction belongs to the separate attract post-game test reconciliation task.

**Do not include it in this MP4 closeout.**

Preserve all unrelated tracked and untracked contents.

Do not restore, delete, or silently stage unrelated work.

## 3. Durable documentation

Update:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Document the accepted silent MP4 export behavior concisely.

Clearly distinguish:

- Accepted development/testing utility.
- Deterministic playback behavior.
- Project decisions.
- External FFmpeg dependency.
- Automatic filename selection.
- Manual acceptance.
- Deferred audio/live recording.

Preserve existing README instructions and verify consistency.

Do not duplicate extensive historical investigation reports.

## 4. AI prompt/report records

Preserve and include the relevant prompt/report pairs:

1. MP4 feasibility investigation.
2. Silent offline MP4 implementation.
3. Automatic output naming correction.
4. This consolidated closeout.

Use the existing historical filenames unchanged.

Save this closeout prompt as:

`AI-Logs/Prompts/2026-12-27-silent-mp4-export-final-closeout-prompt.md`

Save its paired report as:

`AI-Logs/Reports/2026-12-27-silent-mp4-export-final-closeout-report.md`

Neal authorizes committing these relevant AI prompt/report records.

Stage them individually using explicit paths.

Do not broadly force-add AI-Logs directories.

## 5. Final validation

Previously reported validation includes:

### MP4 implementation

- 136 export/renderer tests passed.
- 110 playback/recording tests passed.
- Release build passed with zero warnings/errors.
- Bounded end-to-end FFmpeg export passed.

### Automatic naming correction

- 15 focused tests passed.
- Release build passed with zero warnings/errors.
- `git diff --check` passed.

These are historical results, not one combined test total.

For closeout:

1. Review the accepted MP4 changes.
2. Run an appropriate focused regression selection if needed.
3. Complete a Release build if necessary.
4. Run `git diff --check`.
5. Review the exact staged diff.
6. Run `git diff --cached --check`.

Use bounded commands.

Do not run the full solution test suite merely for closeout.

Do not repeat video export performance investigations.

Do not launch interactive gameplay.

Do not request another manual acceptance test.

## 6. Git safety

Before staging:

1. Confirm branch and upstream.
2. Record starting HEAD.
3. Inspect tracked changes.
4. Identify relevant untracked MP4 files.
5. Establish the exact intended publication set.

Do not use:

- `git add .`
- `git add -A`
- `git clean`
- `git reset --hard`
- Broad restoration or deletion commands.

Stage only:

- Accepted MP4 production implementation.
- Automatic naming correction.
- Relevant focused tests.
- README.
- Durable documentation.
- Four relevant AI prompt/report pairs.

If an intended file contains unrelated modifications, isolate the intended changes safely or stop and report the conflict.

Do not include the separate AttractModeTests.cs correction.

## 7. Commit and push

After successful validation and staged review, create one commit.

Suggested subject:

`Close out accepted silent MP4 playback export`

Push to:

`origin master`

Verify:

- Commit hash.
- Commit subject.
- Push success.
- Local HEAD matches origin/master.
- Divergence is 0 ahead / 0 behind.
- Index is clean.
- Remaining tracked changes are identified and preserved.
- Unrelated untracked files remain preserved.

Do not claim successful publication unless commit and push verification succeeds.

## 8. Completion report

Provide a concise final report containing:

1. Closeout status.
2. Neal's manual acceptance.
3. Documentation changes.
4. Validation results.
5. Exact committed file set.
6. Commit hash and subject.
7. Push result.
8. Final branch and worktree state.
9. Disposition of the unrelated attract-mode test correction.
10. Any genuine unresolved blockers.

Do not introduce additional functionality.

Do not modify historical reports.

Stop after successful closeout.

**Success criterion:** The accepted silent MP4 exporter and automatic naming behavior are accurately documented, selectively committed, and pushed without changing gameplay, rendering, adaptive Test Player behavior, or unrelated repository contents.

TEMPEST-END-SILENT-MP4-EXPORT-FINAL-CLOSEOUT

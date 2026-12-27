# Tempest Milestone 2: Correct Failure-Replay Deserialization and Validate Visible Playback

## Objective

Correct the confirmed user-facing Milestone 2 failure in the existing
`--playback-file` workflow. The supplied failure recording serialized
`FailureReplay.PrimaryEvent`, but visible playback initialization rejected the
property because strict JSON handling could not map it to
`GameplayFailureReplayMetadata`.

## Required investigation and correction

- Reproduce the reported error with
  `C:\Users\nrnob\.copilot\session-state\7c0bbd3f-d6d1-427f-b7e1-bce35f907799\files\m2-e2e\session-20261226-183301997-seed-1235\replays\campaign-seed-1235.json`.
- Inspect `GameplayFailureReplayMetadata`, `GameplayRecordingFile`,
  `GameplayPlaybackSession`, and the `--playback-file` initialization path.
- Determine the serialization-contract mismatch precisely.
- Make the smallest maintainable correction while preserving the version-2
  format, failure metadata, ordinary recordings, and existing playback behavior.
- Do not modify adaptive-controller decisions, gameplay behavior, recording
  JSON, or add a new playback command.

## Required regression coverage

Add an actual serialized-JSON regression that loads a failure recording with
`PrimaryEvent` through the same deserialization and playback-session
initialization path used by visible `--playback-file` playback. Verify:

- deserialization succeeds;
- `PrimaryEvent` and failure metadata are preserved;
- ordinary recordings remain compatible;
- headless playback remains functional;
- repeated deterministic reproduction remains equivalent.

## Required validation

1. Run bounded focused recording/playback tests.
2. Complete a fresh Release build.
3. Run the original recording through headless playback to boundary 2761.
4. Execute the actual `--playback-file` initialization path with bounded
   noninteractive supervision; do not leave the game running unattended.
5. Distinguish JSON loading, playback initialization, headless reproduction, and
   pending Neal visual acceptance.

## Scope and completion

Preserve unrelated tracked/untracked content. Do not launch the interactive
game for manual acceptance, stage, commit, or push. Save a paired correction
report in `AI-Logs/Reports/`; do not modify historical reports. Provide the
exact manual `--playback-file` command.

TEMPEST-END-MILESTONE-TWO-PLAYBACK-DESERIALIZATION-CORRECTION

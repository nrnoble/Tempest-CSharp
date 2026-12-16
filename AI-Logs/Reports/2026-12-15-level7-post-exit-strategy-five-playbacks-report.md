# Level 7 post-exit-strategy: five visible-playback recordings

## A. Executive disposition

**COMPLETE** for recording and automated playback validation.

All five post-correction recordings were created, parsed, and replayed through
the existing headless playback implementation. Their recorded outcomes match
the supplied post-correction reference outcomes. Neal's manual visual review
remains pending.

## B. Recording inventory

| Seed | Filename | Absolute path | Size | Ticks | Scenario metadata | Outcome |
|---|---|---|---:|---:|---|---|
| 1558015003 | `level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | 2,517,159 bytes | 9556 | Level 7; 20 lives; normal mortality; invincibility false; Zapper disabled; 27.34375 Hz | GameOver; Level 8; 0 lives; score 11294 |
| 1950150346 | `level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | 2,627,570 bytes | 9977 | Level 7; 20 lives; normal mortality; invincibility false; Zapper disabled; 27.34375 Hz | GameOver; Level 8; 0 lives; score 6867 |
| 1382399979 | `level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | 2,640,349 bytes | 10025 | Level 7; 20 lives; normal mortality; invincibility false; Zapper disabled; 27.34375 Hz | GameOver; Level 8; 0 lives; score 8527 |
| 1491869523 | `level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | 2,698,464 bytes | 10246 | Level 7; 20 lives; normal mortality; invincibility false; Zapper disabled; 27.34375 Hz | GameOver; Level 8; 0 lives; score 7382 |
| 961028781 | `level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-exit-strategy.json` | 3,157,528 bytes | 12000 | Level 7; 20 lives; normal mortality; invincibility false; Zapper disabled; 27.34375 Hz | Timeout; Level 7; 19 lives; score 1417 |

The five JSON files declare the correct seed, starting level, starting lives,
and duration. The 27.34375-Hz value is represented by the existing default
cadence semantics and resolves to 27.34375 Hz when loaded.

## C. Capture method

A session-only test used the current `CompletionFocusedLevel7Policy` for every
tick of each seed. Each actual policy `PlayerInput` passed through the existing
`GameplayPlaybackSession.ApplyPlaybackInputGates` and was captured with
`PlayerInputRecorder`. The unchanged production `TempestGame.RunOneStep` then
consumed the gated input. The existing `GameplayRecordingFile.SaveNew` serialized
the complete input stream and startup metadata. No policy, gameplay, telemetry,
enemy behavior, or recording subsystem source was changed for capture.

## D. Recording passivity

**PASS:** Each generated recording was reconstructed through
`GameplayPlaybackSession` and replayed one frame at a time. The captured
production state key and replay state key matched for every tick, and final
level, lives, score, and state matched. The existing recording/playback
adaptive-regression test set also passed 108 focused tests.

The temporary capture helper was removed after capture.

## E. Playback validation

All five files:

- exist and are nonempty;
- load through `GameplayRecordingFile.LoadRecording`;
- declare unique seeds;
- contain exactly the JSON frame count declared by `DurationTicks`;
- replay successfully with `--headless-playback ... --json`;
- retain 20-life and 27.34375-Hz startup metadata;
- preserve rim movement, firing, no-input, death/reconstruction, exit, and
  timeout input frames in the existing input format.

No visual acceptance is claimed.

## F. Outcome comparison

| Seed | Supplied reference | Recorded result |
|---|---|---|
| 1558015003 | GameOver, tick 9556, Level 8, 0 lives | Matches |
| 1950150346 | GameOver, tick 9977, Level 8, 0 lives | Matches |
| 1382399979 | GameOver, tick 10025, Level 8, 0 lives | Matches |
| 1491869523 | GameOver, tick 10246, Level 8, 0 lives | Matches |
| 961028781 | Timeout, tick 12000, Level 7, 19 lives | Matches |

## G. Manual playback commands

Run from `C:\Users\nrnob\source\repos\Tempest`:

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-exit-strategy.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-exit-strategy.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-exit-strategy.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-exit-strategy.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-exit-strategy.json"
```

## H. Changes

Modified source/test files: none for this milestone.

Created:

- the substantive prompt under `AI-Logs/Prompts/`;
- this report under `AI-Logs/Reports/`;
- five ignored files under `UserData\GameplayRecordings\`.

No policy or gameplay source was modified.

## I. Limitations

The fifth recording ends at tick 12000 while Level 7 remains in `Playing`.
The existing visible playback system has no additional artificial timeout
event after the final frame; live control behavior resumes or playback remains
at the final boundary according to the current playback controller.
Automated replay validation is not manual visual acceptance.

## J. Repository status

No staging, commit, or push occurred. Existing tracked modifications and
untracked user/workspace files were preserved. The existing pre-correction
Level 7 recordings remain present under their original filenames and were not
overwritten.

Validation:

- five-recording capture test: PASS;
- 108 focused recording/playback/adaptive tests: PASS;
- Release solution build: PASS, 0 warnings and 0 errors;
- `git diff --check`: PASS.

Awaiting Neal's manual visual review.

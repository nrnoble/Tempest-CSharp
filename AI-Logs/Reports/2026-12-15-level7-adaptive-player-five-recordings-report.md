# Level 7 adaptive player: five visible-playback recordings

## A. Executive disposition

**COMPLETE** for recording and automated playback. Neal's visual review remains
pending; no visual acceptance is claimed.

The five newly executed runs match the original machine-readable outcomes, scores,
death counts, Tanker and Spiker firing totals, and complete recorded actor-history
fields. This is stronger than matching seeds, but the original did not preserve
per-tick player inputs or final state, so exact input identity with the original
cannot be independently established.

The reproduced run for seed 1382399979 ends in Level 8. This conflicts with the
earlier pilot report's claim that no run reached Level 7 completion. The original
JSON lacks final-level and final-state fields; it does not independently establish
which final level the original run reached. The reproduced run's original-recorded
outcome and detailed histories match, so the prior claim should not be relied on
without further evidence. No gameplay was altered to resolve the contradiction.

## B. Recording method

At starting HEAD `d5862255263fde304945c4befa77b03ec864318a` on `master`,
tracking `origin/master`, the original pilot script and JSON were inspected.
The original pilot ran the same five seeds through the existing adaptive harness,
using production Level 7, 20 lives, normal mortality, no invincibility, disabled
Zapper, 27.34375 Hz, and a 12,000-tick maximum. Its JSON contains actor histories,
not the complete per-tick player-input histories.

A session-only wrapper delegated every decision to the unchanged
`CompletionFocusedLevel7Policy`, captured the actual returned `PlayerInput` with
the existing `PlayerInputRecorder`, and returned it to the unchanged harness.
The harness and playback session apply the same input gates. Every tick, including
idle and death ticks, was recorded. No production or test source changes were
needed. The standard version-2 recording format restores level, lives, seed,
speed and firing cadence. The requested cadence is the existing default, so the
optional cadence field is omitted and resolves to 27.34375 Hz when loaded.

Recording destinations use the existing ignored `UserData\GameplayRecordings`
directory and were not overwritten. The accepted Levels 1-16 recording was not
opened or modified.

## C. Recording inventory

All paths below are absolute:

- `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz.json`
- `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz.json`
- `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz.json`
- `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz.json`
- `C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz.json`

## D. Original-run comparison

Original and reproduced values match for every column except the reproduced final
level/state, which were not retained in the original JSON. Firing counts are
successful Tanker/Spiker shots.

| Seed | Outcome | Ticks | Lives | Deaths | Score | Tanker / Spiker | Reproduced final level / state |
|---|---|---:|---:|---:|---:|---:|---|
| 1558015003 | GameOver | 7802 | 0 | 20 | 9063 | 46 / 82 | 7 / GameOver |
| 1950150346 | GameOver | 7867 | 0 | 20 | 4990 | 38 / 86 | 7 / GameOver |
| 1382399979 | GameOver | 10025 | 0 | 20 | 8527 | 61 / 122 | 8 / GameOver |
| 1491869523 | GameOver | 7249 | 0 | 20 | 4889 | 31 / 73 | 7 / GameOver |
| 961028781 | Timeout | 12000 | 19 | 1 | 1417 | 6 / 260 | 7 / Playing |

Original and reproduced actor-history arrays also match across all serialized
fields, including identities, exposure boundaries, eligible decisions, shot
counts, intervals, and termination reasons.

## E. Playback validation

- **PASS:** All five files load with the existing recording loader; every stored
  frame equals the captured input, in order, and startup metadata matches.
- **PASS:** Each recording was replayed twice through `GameplayPlaybackSession`,
  the same simulation session used by visible playback. At every pre-step
  boundary its complete adaptive snapshot matched the captured run; final
  state, score, level, lives and death count matched as well.
- **PASS:** Normal `PlayerDying` to `Playing` transitions occurred in playback:
  respectively 14, 12, 19, 9 and 1. Life losses also include other game flows;
  they are not all equivalent to this particular transition.
- **PASS:** The actual `--headless-playback` CLI loaded and completed all five
  recordings in separate processes, with 90-second per-process timeouts and
  expected final summaries.
- **PASS:** 138 focused xUnit VSTest recording, playback, controller and adaptive
  tests; `--blame-hang-timeout 2min`.
- **PASS:** `dotnet build TempestCSharp.slnx -c Release --no-restore`,
  zero warnings and errors.
- **PASS:** `git diff --check`; original pilot JSON SHA-256 remained
  `4E3BEE2EB7BF39BCEBBACF71F74072ED486FE27F9595E32D3DCB74ABD8680680`.
- Adaptive generation and each full replay had a three-minute execution bound,
  as well as the scenario's 12,000-tick maximum.

During validation an initial assertion expected a `PlayerReconstructed` observer
event, but that event's predicate does not capture the ordinary life-decrement
transition. A subsequent assertion wrongly assumed every life loss takes that
same transition. Both checks failed; neither was treated as a pass. Validation
was corrected to count actual state transitions and independently compare all
life losses and snapshots. Two earlier files were retained byte-for-byte, not
overwritten. A separate CLI wrapper initially failed to obtain a PowerShell
process exit code; the subsequent .NET process wrapper completed all five CLI
checks successfully. Python was unavailable and was not installed.

## F. Manual playback commands

Run from `C:\Users\nrnob\source\repos\Tempest`:

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz.json"
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz.json"
```

Playback normally resumes live controls after its last frame. If paused at the
final boundary, it remains paused until resumed. The fifth recording ends at
tick 12,000 while the game is still Playing; no artificial GameOver is inserted.

## G. Changes

Five ignored recordings and this paired AI prompt/report were created. No
production source, tests, configuration, policy, telemetry, or durable behavior
documents were changed. The capture/verification helper is session-only.

## H. Limitations

Original input-by-input identity and original final level/state cannot be
directly compared because those fields were not saved in the original data.
Automated playback validation is not visual acceptance. The experimental
timeout is not encoded as a gameplay event; live play resumes at its boundary.

## I. Repository status

The existing `.gitignore` modification and unrelated untracked files were
preserved. The index was initially empty. No staging, commit, or push occurred.
Await Neal's manual review before recommending strategy changes or experiments.

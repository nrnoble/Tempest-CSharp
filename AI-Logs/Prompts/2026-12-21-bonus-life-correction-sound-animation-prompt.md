# Tempest C#: Bonus-Life Correction, Synthesized Sound, and Arcade Animation

## Task

Implement one candidate milestone correcting starting-level bonus scoring and
adding the associated bonus-life audiovisual presentation.

Production Levels 1-99 are the frozen compatibility range; Level 99 is terminal
and Level 100+ is unsupported. Preserve the recently accepted Pulsar correction.

## Scope

1. Distinguish ordinary gameplay points from starting-level completion bonus
   points.
2. Completion bonus points increase score but award no threshold lives, do not
   award skipped thresholds retroactively, and advance the threshold baseline.
3. Exact threshold equality and ordinary events crossing multiple thresholds
   continue to award immediately.
4. Successful completion of a selected starting level above Level 1 awards one
   independent life exactly once, after Blaster exit and even when `--BonusLives 0`.
5. Starting Level 1 awards no special life; death, failed completion, later
   transitions, and re-entry must not duplicate it.
6. Generate a bonus-life sound from the existing C# audio infrastructure. Do not
   depend on `sfx/bonus.wav` at runtime.
7. Play one sound per qualifying award event, including a special completion
   life; multiple threshold lives from one score event play one sound.
8. Trigger a deterministic tube lane-color animation only for ordinary
   score-threshold awards. Preserve geometry and gameplay, restart deterministically
   on another award, then restore the normal palette.
9. Analyze only `sfx/bonus.wav` and
   `UserData/Screenshots/Bonus/MAME-Bonus-frame_9506.png` through
   `MAME-Bonus-frame_9574.png` as authorized audiovisual references.
10. Preserve recording format/content, attract behavior, `--StartingScore`, and
    legacy recording compatibility.

## Constraints

- Candidate implementation only. Do not launch the interactive game.
- Do not modify or regenerate reference WAV/images, recordings, attract
  demonstrations, or unrelated protected assets.
- Preserve unrelated tracked/untracked work.
- Do not reopen `CorrectedLevel7FiringTimingPilotTests.cs`.
- Do not stage, commit, or push.
- Stop after implementation, focused validation, and paired reporting.

## Required validation

Add focused tests for exact and crossed thresholds, multiple awards, completion
bonus exclusion, threshold-baseline advancement, disabled threshold lives,
special completion-life lifecycle, one-time sound events, valid PCM/WAV synthesis,
animation bounds/restoration/restart, unchanged geometry, and continued gameplay.

Run affected focused regressions for scoring, starting selection, level
transitions, death/re-entry, audio, recording/playback, attract mode, tube
rendering, Super Zapper, and the accepted Pulsar correction.

Run a fresh non-incremental Release build and `git diff --check`.
Do not run the full solution suite without a concrete regression reason.

## Reporting and acceptance

Create a paired date-prefixed implementation report in `AI-Logs/Reports/`.
Record implementation, reference analysis, files changed, exact validation,
remaining limitations, Git disposition, and:

`MANUAL ACCEPTANCE: PENDING`

Provide launch commands using actual repository CLI forms. Do not claim manual
acceptance or perform Git closeout.

TEMPEST-END-BONUS-LIFE-CORRECTION-SOUND-ANIMATION

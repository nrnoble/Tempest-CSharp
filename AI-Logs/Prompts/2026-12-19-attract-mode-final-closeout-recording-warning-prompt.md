# Tempest C#: Final Attract-Mode Closeout and Recording-Change Warning Policy

## Task

Perform final validation, recording-baseline maintenance, durable documentation,
Git commit, and push for the manually accepted arcade-style attract-mode
milestone.

## Accepted milestone

Attract mode is manually accepted. It records demonstrations in the order
Levels 7, 1, 2, and 5; uses natural playback endpoints; uses 15-tick black
transitions and a 700-tick leaderboard; presents ROM-informed animated
`TEMPEST`; completes the title naturally; holds the final white title for three
seconds; shows red PRESS START vector text during demonstrations; supports
Start interruption and normal gameplay isolation; remains silent during attract;
restores gameplay audio; and returns to attract after player gameplay.

Do not request further gameplay testing and do not reopen accepted visual or
gameplay behavior.

## Accepted Level 7 replacement

Neal intentionally replaced
`src/Tempest.Game/AttractMode/level-7-1.json`. It is manually accepted and
functionally compatible. Its current content must become the new accepted
baseline without rewriting or regenerating the file.

## Recording warning policy

Recording validation must distinguish:

- A missing, malformed, unsupported, incompatible, non-initializing,
  wrong-level, impossible-duration, wrong-order, or functionally failing
  recording is FAIL.
- A structurally and functionally valid recording whose content differs from
  the accepted fingerprint is WARNING, followed by continued validation.

Use a maintainable manifest with filename, expected starting level, required
starting compatibility, accepted SHA-256 fingerprint, and optional
informational seed/duration. A mismatch must identify the file and report
old/new fingerprint and available metadata. It must be visible in normal
runtime or test validation output and must not repeat for one file in a single
load. Never automatically replace accepted fingerprints.

## Required compatibility coverage

Preserve strict checks for file availability, JSON, supported format,
startup/playback compatibility, expected displayed level, initialization,
initial-state restoration, natural advancement, playback duration, exact
demonstration order, required gameplay compatibility, and natural endpoint.

Add focused automated scenarios demonstrating:

- matching accepted fingerprint: PASS;
- valid changed content: WARNING, not FAIL;
- missing, malformed, incompatible, wrong-level, wrong-order,
  non-initializing, and failing playback: FAIL;
- a fingerprint mismatch cannot conceal a real playback defect.

## Validation

Use bounded commands with explicit test time bounds. Validate the attract
coordinator, required demonstrations, warning policy, natural endpoints,
black transitions, leaderboard, title geometry/animation, final hold, PRESS
START, Start interruption, normal gameplay isolation, and neighboring
recording/presentation regressions. Run a fresh Release build and
`git diff --check`. Do not launch the interactive game. Distinguish unrelated
failures and do not repair unrelated systems.

## Durable documentation

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` with:

- completed accepted attract behavior;
- ROM-backed title geometry/animation versus C# project translations;
- project-selected recordings, order, and timing;
- the three-second final white-title hold;
- PRESS START presentation;
- recording-change warning policy;
- completed manual acceptance.

## AI logs

Preserve this substantive prompt in `AI-Logs/Prompts/` and create the paired
date-prefixed closeout report in `AI-Logs/Reports/`. Preserve historical logs
unchanged. The report must identify accepted functionality, the Level 7
baseline, warning implementation, validation/build results, manual acceptance,
unrelated issues, and Git commit/push results.

## Git closeout

Neal explicitly authorizes commit and push. Inspect branch, upstream, complete
index/worktree, and identify milestone versus unrelated files. Stage only:

- attract-mode production and tests;
- title animation, final hold, and PRESS START changes;
- recording warning implementation;
- accepted Level 7 replacement;
- relevant durable documentation;
- this prompt and paired report.

Do not stage unrelated gameplay, firing, headless-player, MAME, diagnostics, or
incidental TestResults/backup files. Preserve mixed files through safe
selective staging; if separation is unsafe, stop rather than include unrelated
changes. Review the staged diff, commit, push to the configured upstream, and
verify the exact final hash, upstream state, index, tracked worktree, and
intentionally remaining unrelated files.

Suggested commit:
`Complete arcade-style attract mode and recording validation`

Do not claim success if required validation, commit, or push is incomplete.

TEMPEST-END-ATTRACT-MODE-FINAL-CLOSEOUT-RECORDING-WARNINGS

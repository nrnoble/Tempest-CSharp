# 2026-12-13 Production Pulsar Levels 17-32 and Level 17+ CLI Final Closeout

## Scope

FINAL CLOSEOUT ONLY. Neal has manually accepted both:

1. the production Pulsar behavior promotion to Levels 17-32;
2. the Level 17+ availability of `--pulsar-cycle-ms`,
   `--pulsar-hazard-ms`, and `--pulsar-audio-rate`.

Do not reopen implementation, retune production Levels 17-32 or 33-99,
perform new ROM/MAME investigation, or launch the interactive game.

## Required work

- Update durable documentation to record both manual acceptance results as PASS.
- Preserve 120/16/104 as a manually accepted project calibration, not arcade
  exact timing.
- Preserve unique production wave identity for Levels 17-32.
- Preserve omitted-option defaults for Levels 33-99 and Level 200.
- Preserve recording/playback, silent headless audio, and SoundTouch behavior.
- Run fresh focused and full automated validation, a fresh Release build, and
  `git diff --check`.
- Review and stage only milestone files, create one closeout commit, and push
  it normally to the configured upstream.
- Preserve unrelated dirty/untracked work.
- Create a paired closeout report and record actual Git/validation outcomes.

## Manual acceptance

- Production Levels 17-32: PASS (`manual play is OK`).
- Level 17+ Pulsar diagnostic CLI: PASS (`This passes manual testing`).

TEMPEST-END-PRODUCTION-PULSAR-LEVEL17PLUS-FINAL-CLOSEOUT-COMPLETE

# Tempest: Independent Headless Runner Improvements

## Objective

Implement two improvements to the accepted independent headless campaign
runner:

1. Allow Q to request graceful termination after the current campaign.
2. Support configurable starting and ending levels with Levels 1-96 as the
   default range.

The changes support long-duration statistical testing of the existing adaptive
Test Player. Do not modify adaptive strategy or capabilities. Preserve the
accepted Option C level-entry reconstruction.

## Graceful Q termination

- Detect Q without blocking normal campaign execution.
- Acknowledge the request and finish the current campaign normally.
- Persist the complete campaign, finalize session summaries and output files,
  and exit without starting another campaign.
- Repeated Q requests must be harmless.
- Q between campaigns must stop before another campaign starts.
- Preserve Ctrl+C as separate immediate campaign cancellation behavior.
- Redirected or unavailable console input must be harmless.
- Do not create a background input task, consume Q from visible gameplay, or
  apply the handler outside the independent runner.
- Prefer an injectable stop-request mechanism for deterministic tests.

## Configurable range

- Add `--starting-level N` and `--ending-level N`.
- Default to Levels 1-96.
- Support production Levels 1-99.
- Reject starting level below 1, ending level above 99, and descending ranges.
- Allow single-level ranges and one omitted boundary with the corresponding
  default, subject to range validation.
- Preserve `--level N` as an equivalent starting-level alias where practical.
- A campaign starting at Level 17 must initialize fresh at Level 17, not
  reconstruct Levels 1-16.

## Campaign semantics and recording

Preserve seed sequencing, starting lives, adaptive controller behavior,
simulation, death/failure reporting, duration controls, seed-count controls,
timeouts, output behavior, and optional `--record-campaign-failures`.

Completing the configured ending level is a successful bounded campaign.
Normal death-free campaigns must not create unnecessary failure replays.
Failure replay metadata and playback initialization must use the configured
range.

## Results

Campaign/session metadata must identify seed, starting and ending levels,
starting lives, completed or failure level, deaths, outcome, and session
termination reason. Preserve existing JSONL and summary formats where
practical. Q termination must use a distinct normal completion reason, and all
completed results must be flushed before exit.

## Validation and scope

Add focused tests for:

- Q during a campaign, finish-before-stop, no subsequent campaign, preserved
  results, summary reason, idempotence, unavailable input, and Ctrl+C.
- Default 1-96, explicit 17-32, single-level and Level 99 ranges, invalid
  ranges, fresh initialization, ending-level completion, metadata, and lives.
- Headless sessions, failure recording, playback compatibility, visible Test
  Player behavior, and Option C reconstruction.

Do not run broad or unbounded campaign sweeps. Complete a fresh Release build
and `git diff --check`.

Do not modify adaptive targeting/strategy, enemy behavior, gameplay timing,
production level configurations, ordinary gameplay, Option C reconstruction,
visible playback controls, rendering, or audio. Preserve unrelated work and
protected files. Do not stage, commit, or push.

Update README with default/custom ranges, Q behavior, and result interpretation.
Defer durable behavior-specification and development-note updates until manual
acceptance.

## Manual acceptance

Provide PowerShell examples for default Levels 1-96 with sequential seeds and
duration, and custom Levels 17-32 with sequential seeds and optional lives.
Explain that pressing Q acknowledges the request, finishes and saves the current
campaign, writes the summary, and does not start another campaign. Do not
launch the interactive game during implementation.

Stop after automated validation. Manual acceptance remains pending.

TEMPEST-END-HEADLESS-RUNNER-RANGE-AND-GRACEFUL-STOP

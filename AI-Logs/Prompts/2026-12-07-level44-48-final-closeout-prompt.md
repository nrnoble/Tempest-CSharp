# Tempest Levels 44-48 Final Closeout Prompt

Date: 2026-12-07

Perform the final production closeout, commit, push, and remote verification
for accepted Levels 44-48. This is closeout only: do not change accepted
gameplay, add speculative fixes, tune configuration, reopen earlier levels,
or begin Level 49.

Manual acceptance authority:

- Neal has completed manual gameplay testing for Levels 44-48.
- Final manual acceptance: PASS.
- No new bugs and no regressions were observed.

Accepted configuration:

| Level | Medium supply | Hard supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Spiker raw | C# speed |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 44 | 33 | 37 | 2 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 45 | 34 | 38 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 46 | 35 | 39 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 47 | 36 | 41 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 48 | 37 | 42 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |

Levels 44-48 reuse the accepted Level 43 Spiker lifecycle and new-lane
policy, but use the existing `$D8 -> 1.5625f` project translation. Level 43
retains its accepted `$D0 -> 1.5f` path.

Starting-state verification, focused tests, complete solution tests,
protected recording/playback gates, fresh Release build, whitespace checks,
diff inspection, staged separation, commit, push, independent GitHub remote
verification, durable-document updates, AI-Log records, and report
synchronization are required. Stage only milestone files. Leave unrelated
`.gitignore`, `.cursor/`, workspace-normalization records, TestResults, TEMP,
private/reference, recording, screenshot, video, and rejected experiment
material untouched.

Neal explicitly authorizes one coherent production commit, pushing
`master` to `origin/master`, and no force-push or history rewrite.

Stop on validation failure, unsafe staged separation, discovered production
regression, repository uncertainty, security blockage, or evidence
contradiction. Do not implement fixes or start Level 49 during closeout.

The final response must report manual acceptance, validation, committed files,
commit message/SHA, push result, independent remote verification, any
report-only follow-up commit, final HEAD/upstream relationship, index/worktree
status, unrelated local material left untouched, and confirmation that Level
49 was not started.

TEMPEST-END-LEVEL44-48-FINAL-CLOSEOUT-COMPLETE

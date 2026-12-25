# Pulsar Cargo Safety-Envelope Final Closeout

## Status

**PARTIAL / BLOCKED.** Manual acceptance is recorded, but no commit or push was
performed because the authorized correction cannot be isolated safely from
pre-existing unrelated work in the modified controller and test files.

## Accepted milestone

**MANUAL ACCEPTANCE: PASSED.** Neal accepted the corrected seed 224, Level 88
encounter. The Blaster survived, the Tanker was destroyed, the released
Pulsars were destroyed immediately, and the controller retained aggressive
offensive behavior. Defensive systems protect aggressive offense; they do not
replace it.

This acceptance is limited to the reviewed seed 224 encounter and does not
imply manual review of every seed or controller scenario.

## Documentation completed

The accepted behavior and failure mechanism were added to:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

The closeout prompt was preserved at:

- `AI-Logs/Prompts/2026-12-25-pulsar-cargo-safety-envelope-final-closeout-prompt.md`

The existing investigation and correction prompt/report pairs were not
rewritten.

## Selective-staging blocker

Starting branch and HEAD were:

- Branch/upstream: `master` / `origin/master`
- HEAD: `74381e745c9011a3d39567b91a55125b62b3fa32`
- Subject: `Finalize manually accepted adaptive Test Player`

The index was initially empty, while the worktree contained many unrelated
tracked and untracked controller, firing, documentation, test, and diagnostic
changes.

The accepted correction is interwoven in:

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`

Nearby unrelated uncommitted changes add prior adaptive-survival, predictive
last-resort Super Zapper, destruction-delay, open-rim, maneuver, and test
behavior. In particular, the potential-cargo last-resort integration is in
the newer `GetLastResortThreats` model that is itself absent from HEAD. The
potential-cargo record and constructor additions are also adjacent to
unrelated positional record changes. Staging whole hunks would include
unrelated work; isolating individual lines would omit required accepted
behavior or create a staged state that no longer represents the validated
candidate.

Per the closeout scope, no mixed, uncertain, or materially different candidate
was staged. No source, test, or documentation hunk was force-added.

## Historical automated validation relied upon

The implementation report records:

- 50 focused adaptive controller tests passed.
- 8 Pulsar cargo lifecycle tests passed.
- Seed 224 completed through terminal Level 99 with zero deaths.
- Seeds 1, 85, and 93 completed through Level 99 with zero deaths.
- No controller exceptions occurred.
- Fresh Release build passed with zero warnings and errors.
- Historical `git diff --check` passed.
- Production gameplay files were unchanged by the correction.

These are historical implementation validation results. They were not rerun
during this blocked closeout because the required staged candidate could not
be isolated safely.

## Seed 93 limitation

The existing `Seed93ExecutesAndReevaluatesFirstValidatedMovement` assertion
still expects Lane 7 while active behavior observes Lane 9 at tick 102881.
The assertion was preserved unchanged and is explicitly accepted as
non-blocking. It was not investigated or rewritten.

## Git result

- Exact files committed: none.
- Commit hash/message: not created.
- Push result: not attempted.
- Remote verification: not attempted.
- Staged/index changes: none.

Unrelated tracked and untracked work remains preserved. The only closeout
changes created during this task are the two durable-documentation additions
and the paired closeout prompt/report.

## Required resolution

Neal must establish a safe closeout boundary for the accumulated uncommitted
controller corrections. A new explicit instruction should either:

1. authorize the complete accepted prerequisite controller/test set as one
   milestone; or
2. provide a separate validated baseline/commit boundary from which the
   Pulsar-only hunks can be isolated.

No controller development, interactive gameplay, further stress validation,
or unrelated staging was performed.

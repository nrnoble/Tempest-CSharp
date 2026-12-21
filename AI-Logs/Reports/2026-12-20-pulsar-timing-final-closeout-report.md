# Pulsar Timing Correction Final Closeout

Date: 2026-12-20

## A. Executive summary

**Disposition: COMPLETE; MANUAL ACCEPTANCE: PASS.**

The completed Pulsar timing correction for production Levels 33-99 was
closed out, documented, selectively staged, committed, and pushed. No new
production behavior or gameplay correction was introduced during closeout.

Levels 1-99 remain the accepted production range. Level 99 is terminal, and
Level 100+ remains unsupported.

## B. Starting state

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD:
  `3b1487766fca2b2b4a355a8b00b902a5648d4e4d`
- The index was empty.
- The tracked worktree and untracked set were already materially dirty with
  unrelated work.
- `TempestGame.cs` contained unrelated telemetry modifications mixed with the
  authorized Pulsar implementation.
- The durable documents also contained unrelated pre-existing firing-timing
  documentation.
- The untracked enemy-firing pilot and its associated unrelated work were not
  modified, staged, or used as a closeout dependency.

## C. Accepted functionality and evidence

Production Levels 33-99 now use the centralized ROM-informed Pulsar oscillator:

- signed accumulator initialized at `$FF`/`-1`;
- direction reversal at positive `$0F` and negative `$C1`;
- pulse beat `$04` for Levels 33-48;
- pulse beat `$06` for Levels 49-64;
- pulse beat `$08` for Levels 65-99;
- fixed-point 175/384 ROM-pass translation at the deterministic 60 Hz C# step;
- destructive state derived from oscillator sign; and
- no independent 39-update destructive countdown as authority for these levels.

Classification:

- **ROM-BACKED:** accumulator semantics, bounds, sign rule, and pulse-beat
  relationships.
- **PROJECT TRANSLATION:** 175/384 cadence conversion and all nominal elapsed
  durations.
- **MANUALLY ACCEPTED:** Neal accepted improved Pulsar timing and higher-level
  playability.
- **UNMEASURED:** exact effective MAME/arcade elapsed-time equivalence.

For Levels 65-99, nominal timing is approximately 731.429 ms per cycle,
109.714 ms destructive, and 621.714 ms safe, with 15% destructive duty.

## D. Preserved behavior

The closeout confirmed that the oscillator preserves:

- Levels 17-32 configured 120/16 timing;
- diagnostic Level 200 configured 120/16 timing and existing audio, overrides,
  synchronization, and death/reconstruction behavior;
- Pulsar counts, movement, collision, damage, admission, cargo, reconstruction,
  Super Zapper interaction, audio-entry semantics, and unrelated gameplay.

No game, MAME, screenshot, or video acceptance session was launched during
closeout.

## E. Documentation

Updated:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

The durable records now identify the resolved Pulsar timing defect, centralized
oscillator, level ranges, ROM-derived beat relationships, nominal cadence
translation, manual acceptance, preserved Level 17-32 and Level 200 behavior,
validation, and the remaining unmeasured exact-elapsed-time limitation.

The obsolete shared Flipper/Pulsar timing qualification was narrowed to the
still-deferred Flipper cadence concern.

## F. Validation

No production source changed after the completed implementation validation, so
the closeout reused that evidence as authorized:

- new Pulsar correction tests: **27 passed**;
- existing Pulsar/lifecycle tests: **446 passed**;
- affected production-level tests: **64 passed**;
- total focused validation: **537 passed, 0 failed**;
- fresh non-incremental Release build: **PASS, 0 warnings, 0 errors**.

Closeout checks performed:

- reviewed the complete Pulsar implementation diff;
- confirmed Levels 17-32 and Level 200 remain on configured timing;
- confirmed Levels 33-99 select the corrected oscillator;
- `git diff --check`: **PASS**, with only existing LF/CRLF conversion warnings;
- `git diff --cached --check`: **PASS**;
- reviewed the complete staged file list and staged diff.

No full solution suite was repeated.

## G. Selective staging and commit

The main commit contained only:

- the four production/test implementation paths;
- relevant Pulsar investigation prompt/report;
- relevant Pulsar implementation prompt/report;
- this milestone's closeout prompt;
- the two durable documentation updates.

The mixed `TempestGame.cs` index entry was staged with an exact Pulsar-only
patch. Unrelated telemetry changes remained unstaged. Unrelated portions of
both durable documents also remained unstaged.

Main commit:

- `57e6b23be52001515db883a9fa31ba0d300787ef`
- `Correct production Pulsar timing for Levels 33-99`

## H. Push verification

Push command:

```text
git push origin master
```

Result:

```text
To https://github.com/nrnoble/Tempest-CSharp.git
   3b14877..57e6b23  master -> master
```

The main implementation push completed successfully. The final follow-up
commit will add this closeout report and will be pushed separately with a
second synchronization verification.

## I. Deferred unrelated issue

Starting-level completion bonus points can incorrectly contribute to
score-threshold bonus-life awards. This bug is outside the Pulsar closeout.
`ScoreSystem`, bonus-life tests, accepted bonus-life specification, and
bonus-life implementation were not changed.

The development notes record the required future behavior: ordinary gameplay
points award lives immediately, completion-bonus points do not, earned lives
remain unchanged, and ordinary scoring resumes at the next threshold strictly
above the resulting score.

## J. Remaining worktree state

Unrelated tracked modifications and untracked files remained preserved,
including telemetry/firing work, headless-player work, `.cursor`, other AI
logs, the `CorrectedLevel7FiringTimingPilotTests.cs` pilot, and test-result
artifacts. None were staged in the main closeout commit.

Remaining acceptance is limited to no additional gameplay testing for this
milestone. Exact measured MAME/arcade elapsed timing remains unestablished and
does not block this accepted correction.

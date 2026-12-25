# Remaining Worktree Housekeeping

## Status

**COMPLETE CANDIDATE — bounded review and selective documentation/ignore
reconciliation complete; final commit/push verification is recorded in the
Copilot closeout response.**

## Starting state

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `b3f8b6a10a5aad739dda4b88bc4a6fbb12a2ec8a`
  (`Finalize accepted enemy-firing timing and diagnostics`).
- The starting index was empty and local/remote state reported no divergence.
- The worktree contained the previously inventoried mixed documentation,
  parser/controller/test changes, and protected untracked diagnostics.
- No reset, clean, stash, interactive launch, gameplay change, broad test, or
  stress-test operation was performed.

## Housekeeping reconciliation

### README

The remaining `--modulation` and `--sound-duration` additions accurately match
the accepted Pulsar diagnostic implementation:

- modulation is accepted from 1 through 120 Hz and defaults to
  `246.09375 / 8`, approximately 30.76 Hz;
- sound duration is accepted from 100 through 2000 ms;
- omission preserves the level-dependent safe interval;
- the audible limit is the shorter of the requested duration and remaining
  safe interval;
- recording identity and destructive lifecycle behavior are unchanged;
- interactive playback permits these audio-only overrides.

No Pulsar implementation or calibration change was made.

### Arcade reference ignore rule

`/Reference/arcade/MBUCOD.V05.txt` is a root-relative rule scoped to one exact
protected local reference file. It does not match unrelated project files,
and `git ls-files` confirmed the file is not already tracked. The existing
rule is safe and is included in the housekeeping commit.

### Headless Test Player design plan

Only the accepted-documentation portion is included:

- the earlier 10%-15% repeat-fire figure is classified as rough subjective
  observation, not a MAME statistic or target;
- Neal's accepted comparison favors 20 Hz over 27.34375 Hz, while 24 Hz remains
  manually untested;
- multi-seed aggregation requires complete composite physical identities,
  and lifetime identity adds `LifetimeId`;
- raw actor-ID and lifetime-ID collisions across independent runs must remain
  distinct.

These statements agree with the corrected enemy-firing analysis reports and
do not promote new production behavior.

### Existing closeout report

The tracked change to
`2026-12-25-comprehensive-enemy-firing-timing-closeout-report.md` accurately
replaces its prior pending-push text with the verified `b3f8b6a...` push and
remote-equality results. It is included as concise closeout maintenance.

## Generated test artifacts

`tests/Tempest.Game.Tests/TestResults/` contains 14 test-host XML/dump outputs
totaling about 1,103,081,738 bytes. The dumps and sequence XML are reproducible
test-host/hang diagnostics, and none is tracked. The directory is **not
currently ignored** by repository or standard Git rules, despite appearing in
historical investigation reports.

Current source/tests do not reference the files as runtime inputs. Historical
reports reference the individual artifacts, so they may retain diagnostic
value. No deletion was authorized or performed. Recommended disposition:
retain pending explicit archival/deletion authorization, and consider a
separate narrowly scoped ignore-rule decision only after that retention
decision.

## Deliberately preserved

Preserved outside the housekeeping commit:

- mixed parser, `Program`, and controller changes, including `--ScoreSize`,
  campaign comment, and bounded-campaign work;
- Headless Player milestone tests and related historical harness experiments;
- `CorrectedLevel7FiringTimingPilotTests.cs`,
  `CrossLevelFiringTimingValidationTests.cs`, and historical firing CSVs;
- MAME configuration and proof-of-concept plan;
- local audio, ROM/reference, recording, UserData, TEMP, and user assets;
- all unrelated historical AI-Logs material;
- the unignored generated `TestResults/` directory.

No protected or uncertain file was deleted, moved, or normalized.

## Validation and selective staging

- Exact candidate diffs reviewed.
- README claims checked against `DebugController`, `TempestAudioPrograms`, and
  `AudioSystem`.
- Ignore behavior checked with `git check-ignore` and `git ls-files`.
- No Release build or broad test run was required or run.
- No interactive gameplay or headless campaign stress test was launched.
- Staged-file review and `git diff --cached --check` are part of the final Git
  gate.

## Git result

The exact maintenance commit hash, push command result, post-push fetch,
branch/upstream comparison, remote equality, final index, and remaining worktree
state are recorded in the final Copilot response. The report itself participates
in the verified commit, so its own resulting hash cannot be embedded in its
pre-commit contents without changing that hash.

Any non-documentation source/test changes remain unstaged and uncommitted.

# Final Closeout: Production Pulsar Levels 17-32 and Level 17+ Diagnostic CLI

## Executive summary

Neal has manually accepted both the Levels 17-32 production Pulsar promotion
and the Level 17+ extension of the three Pulsar diagnostic CLI options.
Automated validation and Git closeout results are recorded below.

## Starting state

- Branch: `master`
- HEAD: `153f362fc46d66b072dd5ee564416c482fd39eb9`
- Upstream: `origin/master`
- The accepted Level 200 closeout ancestor
  `10a220519361921a2326276a04324bdd2770c4a3` remains in HEAD ancestry.
- Existing milestone and unrelated dirty/untracked content was not reset or
  discarded.

## Manual acceptance

- **Production Levels 17-32:** PASS - Neal reported `manual play is OK`.
- **Level 17+ Pulsar diagnostic CLI:** PASS - Neal reported
  `This passes manual testing`.

## Production promotion

Levels 17-32 use the accepted shared 120/16/104 Pulsar behavior family through
a typed production policy. The 120-update cycle and 16-update hazard remain a
manual/project calibration rather than an arcade-exact claim. Per-level enemy
supply, composition, maxima, Tanker cargo, Spiker policy, geometry, palette,
movement, and progression identity remain unchanged.

## Diagnostic correction

`--pulsar-cycle-ms`, `--pulsar-hazard-ms`, and `--pulsar-audio-rate` are
development-only and available on production direct starts at Levels 17-99
and on diagnostic Level 200. Omitted options preserve Levels 17-32's promoted
typed behavior, Levels 33-99's existing defaults, and Level 200's diagnostic
behavior. Recording serialization/playback restoration remains intact.

## Fresh validation

- **Focused Pulsar/CLI/recording gate:** PASS - 249/249 tests.
- **Complete automated suite:** PASS - 2711/2711 tests.
- **Fresh non-incremental Release build:** PASS - 0 warnings, 0 errors.
- **`git diff --check`:** PASS.

## Git closeout

- **Commit subject:** `Promote Pulsar behavior and diagnostics to production`
- **Commit scope:** 24 milestone files, including production implementation,
  focused tests, durable documentation, and paired implementation/closeout
  AI-Logs.
- **Push:** normal push to the configured `origin/master` upstream.

### Retrospective Git closeout verification

- **Verification type:** retrospective repair performed 2026-12-13; these facts
  were not recorded contemporaneously in the original closeout report.
- **Closeout commit:** `c85ef7a330bdb52cb666e223abbb4c619375607e`.
- **Commit subject:** `Promote Pulsar behavior and diagnostics to production`.
- **Closeout ancestry:** this commit is the amended final closeout commit whose
  parent is the starting closeout-base commit recorded in the original report
  `153f362fc46d66b072dd5ee564416c482fd39eb9`.
- **Pushed branch/upstream:** `master` / `origin/master`.
- **Present remote relationship:** after a bounded normal fetch,
  `HEAD == origin/master == c85ef7a330bdb52cb666e223abbb4c619375607e`.
- **Original push evidence:** the repository previously recorded a normal push
  in this report, but no contemporaneous push command transcript or final
  post-push status was preserved in the report. The present remote relationship
  is retrospective local remote-tracking evidence, not proof that the original
  post-push commands were executed.
- **Final Git status:** `## master...origin/master`.
- **Index/staged state:** no staged changes.
- **Tracked-worktree state:** `.gitignore` is locally modified.
- **Remaining unrelated/untracked content:** `.cursor/`; historical
  2026-12-04/2026-12-08 AI-Log prompt/report files; five root screenshots
  `screenshot000.png` through `screenshot004.png`; and test hang/dump/XML
  artifacts under `tests/Tempest.Game.Tests/TestResults/`. These files remain
  intentionally unrelated and outside this closeout repair.

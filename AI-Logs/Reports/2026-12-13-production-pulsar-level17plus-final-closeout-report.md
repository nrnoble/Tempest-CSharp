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

# Full Attract-Mode Formal Closeout Report

## Disposition

**PARTIAL:** Accepted attract functionality is preserved and documented;
selective Git publication and remote verification are pending at report
creation.

## Starting state and scope

- Branch: `master`.
- Configured upstream: `origin/master`.
- Starting HEAD:
  `82bad701937dcc160acc2fdadbe6044105e22ebf`
  (`Record leaderboard closeout verification`).
- Task token verified:
  `TEMPEST-END-FULL-ATTRACT-MODE-FORMAL-CLOSEOUT`.
- Task class: final closeout, documentation, selective commit/push, and remote
  publication verification.
- The starting worktree already contained substantial unrelated tracked and
  untracked firing, telemetry, playback, documentation, test, and local-tooling
  changes. No unrelated work was reset, cleaned, staged, or modified.
- No production behavior was changed during this closeout.
- No interactive game, screenshot/frame inspection, MAME, or MAME MCP was used.

## Accepted functionality

Neal manually accepted the complete attract-mode functionality:

- Automatic attract startup, including ordinary gameplay options.
- Demonstrations in exact repeating order: Level 7, Level 1, Level 2, Level 5.
- Exact cycle: 15 black ticks, recording to natural endpoint, 15 black ticks,
  700 leaderboard ticks, 15 black ticks, and 500 title ticks.
- R/P Start interruption from attract presentations and permitted post-game
  display.
- Accepted leaderboard display and qualifying-player initials entry after real
  gameplay.
- Demonstration and attract-presentation audio suppression with pending output
  cleared.
- Normal player-game audio restoration after Start and renewed suppression
  after return to attract.
- Ordinary command-line gameplay configuration retained while specialized
  immediate-execution workflows keep their established paths.
- Demo isolation from score qualification, persistent leaderboard mutation,
  real-game input, random state, and audio.
- Return to the first Level 7 attract cycle after completed real gameplay.

Representative manual command-line checks included recording, playback, speed,
and invincibility. Neal observed no new bugs and no gameplay regressions. This
does not claim exhaustive option or combination testing.

## Deferred title

The accepted 500-tick title phase displays
`src/Tempest.Game/AttractMode/AttractMode-Title.png` as a temporary static
placeholder. The rendered title animation remains unfinished and is a separate
milestone. Future title work will reuse the existing title-rendering boundary
and Neal's existing MAME timing measurements. The attract coordinator and
presentation sequence do not require redesign.

## Documentation

Updated:

- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `AI-Logs/Copilot.txt`

The durable records distinguish ROM-backed attract context, the accepted C#
recording-based project translation, accepted audio/CLI behavior, temporary
PNG-title status, and deferred rendered-title work.

## Automated validation

Historical validation was reused as directed:

- Initial attract focused tests: **18 passed**.
- Initial focused integration/regression tests: **247 passed**.
- Initial fresh Release build: **PASS**.
- Initial full Release suite: **2,902 passed, 23 failed**. The failures were
  outside the attract tests, in areas with pre-existing unrelated changes;
  no claim was made that they were resolved or harmless.
- Audio/CLI focused attract tests: **27 passed**.
- Audio/CLI neighboring regressions: **263 passed**.
- Audio/CLI fresh Release build: **PASS, 0 warnings, 0 errors**.
- Audio/CLI diff-integrity check: **PASS**.

The full suite was intentionally not rerun. Closeout-only documentation and
Git integrity checks will be recorded below after completion.

## Git closeout

Publication actions are pending while the authorized milestone files are
selected and reviewed. The final report revision will record:

- authorized files committed;
- milestone commit identifier and subject;
- exact push result;
- fetch and remote-tracking verification;
- final branch/upstream and worktree/index state;
- preserved unrelated tracked and untracked changes.

## Final disposition

At report creation: **PARTIAL** — the accepted implementation and documentation
are complete, but selective publication and remote verification remain.

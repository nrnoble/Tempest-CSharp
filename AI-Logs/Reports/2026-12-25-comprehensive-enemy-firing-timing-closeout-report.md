# Comprehensive Enemy-Firing Timing Closeout

## Status

**COMPLETE** — the accepted implementation passed staged-tree validation, was
committed, pushed, and verified at the upstream tracking ref.

## Accepted milestone

The accepted shared production firing timing remains a **PROJECT TRANSLATION**:
the Flipper/Tanker/Spiker opportunity default is 20 Hz across Levels 1-99.
Neal manually accepted the gameplay improvement; 20 Hz is not claimed as a
measured Atari/MAME routine cadence. Explicit `--enemy-firing-hz` overrides
remain available.

Required support includes explicit cadence metadata in new recordings, the
legacy 27.34375 Hz fallback for recordings that omit cadence, playback CLI
precedence, and passive firing telemetry for displayed level, actor and
projectile state/location, cadence, and lifecycle outcomes.

## Historical profile blocker

The former `lvl1-16.json` / `lvl1-16-profile.json` campaign gate was already
retired in commit `8f99fdb5a8d3a32e5944f98d284b7e5e72a5dc7c`. Its fixed
trajectory predates accepted firing-timing changes and is no longer an active
regression oracle. Both historical files remain unchanged. Generic profile
validation remains active, while focused firing, lifecycle, recording, and
playback invariants protect the meaningful current behavior.

## Dependency boundary

Included production support:

- `EnemyFiringGovernor`: accepted 20 Hz production default.
- `GameplayRecordingFile` and `Program`: explicit recording cadence, legacy
  playback fallback, and explicit CLI override precedence.
- `DebugController`: `--enemy-firing-hz` validation and gameplay-file
  composition.
- `EnemyActorTelemetry` and `TempestGame`: richer passive firing diagnostics.

Included focused protection:

- `EnemyFiringGovernorTests`
- `GameplayRecordingTests`
- new synthetic `EnemyFiringCliTests`

Durable documentation records the accepted calibration and evidence boundary
in `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md`.

Excluded as unrelated or protected:

- `.gitignore`, `README.md`, and Test Player design-plan work;
- `--lives`, `--ScoreSize`, `boundedCampaign`, and presentation-adjacent hunks;
- mixed Headless Player experiments;
- `CorrectedLevel7FiringTimingPilotTests.cs` and both associated pilot edits;
- firing CSVs, protected recordings, MAME plans/configuration, test-result
  dumps, user data, ROM/reference material, and local audio assets.

Relevant 20 Hz promotion, playback-CLI correction, arcade/C# decision, MAME
measurement, and this closeout's prompt/report records are included without
staging the per-tick diagnostic datasets.

## Validation

- **PASS** — dirty-worktree focused run: 245 passed, 0 failed.
- **PASS** — fresh staged-index Release export build: 0 warnings, 0 errors.
- **PASS** — staged-index focused firing/CLI/recording run: 152 passed,
  0 failed, 0 skipped.
- **PASS** — `git diff --cached --check`.
- **PASS** — exact staged diff reviewed; unrelated mixed hunks remain unstaged.
- **NOT RUN** — broad solution suite, campaign stress, MAME, and interactive
  gameplay, as prohibited by this closeout scope.

The historical campaign comparison itself was not executed. A separate
retirement commit removed it from active automated validation.

## Git result

Starting state was `master` tracking `origin/master` at
`a1c2fd7666c541f731383801aa93df8f2c7b02f9`, with an empty index and the
pre-existing mixed worktree preserved.

The closeout commit is
`b3f8b6a10a5aad739dda4b88bc4a6fbb12a2ec8a`
(`Finalize accepted enemy-firing timing and diagnostics`).

- Push command: `git push origin master`
- Push result: **PASS**
  - `a1c2fd7..b3f8b6a master -> master`
- Post-push fetch: **PASS**
- Branch/upstream: `master` / `origin/master`
- Local HEAD and `origin/master`: equal at the commit above
- Local/upstream comparison: `0 0`
- The committed file list matches the staged 21-file closeout candidate.
- Index after commit: empty.

Preserved tracked worktree changes remain in `.gitignore`, `README.md`, the
Headless Test Player design plan, mixed parser/Program/test hunks, and
Headless Player milestone tests. Pre-existing untracked AI diagnostics, MAME
planning/configuration, firing pilot tests, CSVs, results, and local audio
assets remain outside the commit.

## Final disposition

Automated closeout candidate: **PASS**. Commit, push, remote equality, exact
committed contents, empty index, and preserved unrelated worktree state were
verified. Final milestone status: **COMPLETE**.

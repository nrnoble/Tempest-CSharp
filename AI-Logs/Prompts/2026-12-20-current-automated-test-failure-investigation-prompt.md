# Tempest C#: Investigate Current Automated Test Failures

## Task class

Focused, read-only investigation and diagnosis.

## Objective

Establish the current automated-test failure baseline from a fresh Release run,
identify the causes of every currently failing test, group shared causes, and
recommend the smallest justified corrections. Do not implement source or test
fixes.

## Current accepted baseline

Production Levels 1-99, attract mode, leaderboard/initials, starting-level
selection and completion bonuses, global F9/F10, score rendering, and related
diagnostics are accepted production behavior. The shared production enemy-firing
opportunity default is the accepted 20 Hz provisional project translation.
Level 99 is terminal and Levels 100+ remain unsupported except for explicit
development diagnostics.

## Integrity and starting-state requirements

- Verify the standalone completion token before repository action.
- Record branch, HEAD, upstream, index, tracked worktree, untracked state, and
  relevant build/test artifacts.
- Preserve all existing tracked and untracked work.
- Do not reset, clean, change branches, create worktrees, stash, stage, commit,
  or push.
- Do not modify or overwrite production recordings, ROM/reference assets,
  screenshots, video, or `UserData`/`TEMP` material.

## Test baseline

Run `TempestCSharp.slnx` once in Release configuration. Apply an explicit VSTest
hang timeout and a bounded whole-process duration. Prefer concise
failure-focused output and record:

- passed, failed, skipped, and total counts;
- every failing test;
- relevant failure messages and stack locations;
- test-host, build, security, timeout, or other environmental limitations.

Do not repeat the full solution suite after obtaining the baseline. Run only
narrow reproduction filters if a specific shared cause still requires proof.

## Diagnosis requirements

Group related failures and classify each group as:

- genuine production defect;
- obsolete test expectation;
- test fixture/harness defect;
- environmental failure; or
- unresolved.

For each group, read the failing assertion, inspect only the production code
needed to understand it, compare with current accepted behavior and durable
documentation, identify the likely shared cause, state whether production or
tests appear incorrect, and recommend the smallest bounded correction.

Do not recommend reverting accepted production behavior merely to make stale
tests pass. Do not perform new ROM investigation unless an actual conflict
cannot otherwise be resolved; if ROM evidence becomes necessary, identify the
question and stop.

## Investigation boundaries

Read-only except for the required paired prompt/report under AI-Logs. Do not:

- modify production or tests;
- update expected values or deterministic seeds;
- regenerate or overwrite recordings/profiles;
- alter timing, enemy behavior, levels, score behavior, Test Player, or M365;
- modify durable behavior documentation;
- launch the interactive game or MAME;
- analyze screenshots/video;
- stage, commit, or push.

## Required report

Create one date-prefixed report under `AI-Logs/Reports` containing:

1. exact command, configuration, bounds, result counts, and limitations;
2. a complete grouped failure inventory;
3. root-cause classification and evidence for every group;
4. smallest production/test correction recommendations and regression risk;
5. practical prioritization;
6. material remaining uncertainty;
7. final repository disposition and manual-acceptance status.

## Completion criteria

The baseline and every current failure are identified, all related failures are
grouped, each group is classified or explicitly unresolved, likely correction
locations are stated, accepted production behavior remains unchanged, and no
unrelated worktree changes occur.

TEMPEST-END-CURRENT-TEST-FAILURE-INVESTIGATION

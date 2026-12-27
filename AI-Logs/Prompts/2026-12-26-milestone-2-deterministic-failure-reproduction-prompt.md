# Tempest Milestone 2: Deterministic Failure Recording and Visible Reproduction

## Objective

Implement Milestone 2 of the independent headless campaign testing system:
deterministic failure recording and visible reproduction. The adaptive Test
Player must remain unchanged.

Use Milestone 1 at commit
`3c90bd92999990469ae0d0cc3aed6de561cfa0c6` as the accepted baseline. Establish
the existing headless runner, result reporting, deterministic input recording,
visible playback, seed initialization, and regression-test behavior before
making changes.

## Failure recording

Extend the independent runner so failures can produce reproducible gameplay
artifacts containing campaign seed and startup configuration, relevant level
and simulation information, deterministic input history or a verified
equivalent, failure classification/location, reproduction metadata, and
references to campaign results.

Record Blaster deaths, campaign timeouts, unexpected exceptions or simulation
failures, and other existing meaningful failure classifications. Preserve
enough information to reproduce a death even if the adaptive player later
completes the campaign. Avoid output for successful campaigns and preserve
unique session directories.

Prefer the existing gameplay recording infrastructure. A technically justified
replay from the campaign beginning is acceptable when inherited state prevents
direct higher-level startup.

## Visible playback

Use normal gameplay rendering, geometry, presentation, audio, and behavior.
Retain playback controls, clearly identify the recorded failure, and provide a
practical visible launch command. Do not launch the interactive game during
agent execution.

## Scope restrictions

Do not modify adaptive strategy, enemy behavior, gameplay timing or difficulty,
level configuration, accepted runner behavior, normal controls, or unrelated
presentation. Do not introduce snapshots, machine learning, new strategies, or
a competing recording format without demonstrated need. Preserve unrelated
tracked and untracked files.

## Validation

Add focused deterministic tests for death recording, campaign-result
association, deterministic replay, multiple deaths, timeout/exception
termination, successful-campaign behavior, existing recording/playback
compatibility, and the adaptive controller. Include a bounded end-to-end
recording/replay demonstration and verify runtime consumption, focused tests,
and a Release build. Do not repeat the unrelated historical full-suite run.

## Records and closeout

Update README instructions for enabling failure recording, locating artifacts,
and visible replay limitations. Preserve this prompt and a paired report under
the date-prefixed AI-Logs paths. Defer durable behavior documentation until
manual acceptance. Stop after implementation and focused automated validation.
Do not commit or push and do not expand the milestone.

TEMPEST-END-MILESTONE-2-DETERMINISTIC-FAILURE-REPRODUCTION

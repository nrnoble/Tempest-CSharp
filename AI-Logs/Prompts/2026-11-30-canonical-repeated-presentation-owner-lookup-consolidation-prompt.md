# Canonical Repeated-Presentation Owner Lookup Consolidation

## Scope

Perform one bounded production architecture consolidation for canonical
repeated-tube presentation metadata/model-frame owner resolution and support
bounds. Do not implement Levels 25-27, change gameplay or actor behavior, or
alter accepted Level 1-24 geometry, calibration, placement, scale, perspective,
projection, or endpoints. Level 24 remains terminal.

Read and follow these reports as immediate authority:

- `2026-11-30-shared-gameplay-level-branch-architecture-inventory-report.md`
- `2026-11-30-levels25-27-rom-configuration-batch-assessment-report.md`
- `2026-11-29-level21-production-tube-regression-report.md`

The second report is not authorization to implement Levels 25-27.

## Required behavior

- Resolve every positive displayed level to its canonical first-cycle owner
  using the existing 16-shape cycle; do not add a separate repeated-owner
  table.
- Resolve metadata through owner identity, including owner records Levels
  10-16 already stored separately. Preserve all metadata values and existing
  Level 1-24 behavior.
- Resolve model-frame availability and retrieval through the same owner.
  Repeated owners 9-16 must use existing mappings where present; do not invent
  a mapping for any owner that lacks one.
- Verify calibration, projection dispatch, and local offsets use canonical
  owners, without changing values.
- Keep presentation lookup separate from playable campaign support. Do not
  add Level 25 configuration, direct start, progression, or gameplay support.
- Do not fake unsupported production configurations. Use the existing
  production-output safeguard for supported repeated pairs, and focused
  lookup tests for future owner pairs 25-32.
- Do not inspect screenshots, launch the game, tune visuals, modify durable
  accepted-level/specification documents, stage, commit, or push.

## Required validation

1. Focused canonical-owner lookup tests.
2. Metadata, model-frame, and calibration tests.
3. Actual production-renderer repeated-shape tests for Levels 1-24 and exact
   endpoint invariance for pairs 1/17 through 8/24.
4. Accepted presentation tests for Levels 1-24.
5. Levels 1-16 campaign profile.
6. Level 17-origin recording playback.
7. Full solution test suite.
8. Fresh non-incremental Release build.
9. `git diff --check`.

Confirm Level 24 remains the terminal level, Level 25 remains unsupported, and
campaign/profile expectations are unchanged. Report each canceled, timed-out,
stalled, blocked, or failed gate accurately; incomplete validation is not a
pass. If owner resolution requires changing accepted geometry, mappings,
calibration, or production endpoints, stop and report
`CANONICAL OWNER CONSOLIDATION NOT SAFE`. Otherwise report
`CANONICAL OWNER CONSOLIDATION PASSED` after all required validation.

Automated validation does not replace manual acceptance. Do not launch the
game; leave manual gameplay/presentation acceptance to Neal only if applicable.

TEMPEST-END-CANONICAL-REPEATED-PRESENTATION-OWNER-LOOKUP-CONSOLIDATION-COMPLETE

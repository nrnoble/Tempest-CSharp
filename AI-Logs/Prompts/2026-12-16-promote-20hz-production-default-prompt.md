# Tempest: Promote 20 Hz Enemy-Firing Cadence to Production Default

## Mandatory task-completeness check

Read this entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or modifying the repository, locate the unique completion token near the end of this user-provided task.

Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.

Automatically appended VS Code context, attachment metadata, tagged-file information, or agent-generated reminders after the token do not invalidate it.

If the token is missing, incomplete, or duplicated, stop before any repository action and explain why.

## 1. Objective

Promote **20 Hz to the production default shared enemy-firing-opportunity cadence across all Tempest production levels, 1–99**.

Neal has completed manual gameplay comparisons with MAME and explicitly selected 20 Hz.

This is an accepted provisional PROJECT TRANSLATION based on manual arcade-fidelity assessment.

It is not a ROM-verified or objectively measured MAME firing cadence.

The value may be reconsidered if the original arcade game's actual timing can be established.

**This milestone implements the accepted decision. It does not reopen the firing-rate investigation.**

## 2. Required implementation

Identify the existing shared default firing-opportunity cadence and its initialization paths.

Change the production default from 27.34375 Hz to 20 Hz.

Ensure the default applies consistently to:

- Tankers.
- Ordinary Flippers.
- Tanker-cargo Flippers.
- Spikers.
- All production levels where these species are eligible to fire.

Use the established shared firing mechanism.

Do not introduce per-species or per-level default values unless existing architecture already requires them.

The production levels must inherit the same 20 Hz default rather than receiving duplicated configuration changes.

Preserve the existing command-line diagnostic:

`--enemy-firing-hz`

Explicitly supplied values must continue to override the production default.

The 24 Hz and 27.34375 Hz candidates must remain available through this diagnostic.

Preserve deterministic simulation behavior and existing firing-opportunity scheduling semantics.

## 3. Scope restrictions

This is a narrow default-value promotion.

Do not change:

- Enemy firing eligibility.
- Firing probabilities.
- Shot holdoff or recharge timing.
- Projectile speeds.
- Projectile capacity limits.
- Enemy movement or lifecycle behavior.
- Enemy population or spawning.
- Test Player strategies.
- Gameplay difficulty through unrelated mechanisms.
- Rendering, presentation, or audio.
- Level-specific ROM-backed behavior.
- Existing Level 14 firing diagnostics.

Do not change the underlying firing algorithm merely because 20 Hz is now the default.

Do not impose a maximum of two shots per enemy.

Preserve development-only diagnostic functionality, including Level 200, without introducing new gameplay behavior.

Do not conduct additional MAME or ROM research.

## 4. Initialization and configuration consistency

Inspect only the relevant configuration and initialization paths.

Ensure 20 Hz is used when no explicit firing-cadence override is supplied.

Check the relevant paths for:

- Normal interactive gameplay.
- Direct-level startup.
- Production level transitions.
- Headless gameplay initialization.
- Test Player initialization.
- Gameplay recording startup.
- Deterministic playback configuration.

Preserve explicitly recorded or supplied cadence values when restoring deterministic scenarios.

Do not silently replace an explicit recording configuration with the new default.

Avoid duplicating default-value declarations where a shared authoritative constant or configuration already exists.

## 5. Focused validation

Perform bounded validation appropriate to this small production change.

Verify:

1. Normal startup uses 20 Hz.
2. Direct production-level startup uses 20 Hz.
3. The default remains consistent during progression between levels.
4. Explicit 24 Hz overrides remain functional.
5. Explicit 27.34375 Hz overrides remain functional.
6. Tankers, Flippers, and Spikers continue using the established shared firing mechanism.
7. Existing deterministic recording and playback behavior is preserved.

Update tests that explicitly assert the old production default.

Do not update tests whose purpose is to verify an explicitly selected 27.34375 Hz configuration.

Where appropriate, distinguish tests of the default value from tests of the firing algorithm.

Run focused tests and a Release build.

Do not rerun the 72-game statistical investigation.

Do not run the full gameplay campaign or broad regression suite unless a directly relevant failure demonstrates that additional coverage is necessary.

All tests and commands must have explicit execution bounds.

If Windows Application Control or another environmental restriction prevents validation, follow the established project self-stop policy. Do not weaken security or substitute stale binaries.

Do not launch interactive gameplay.

Neal will perform manual gameplay acceptance separately.

## 6. Documentation

Update the relevant durable project documentation:

- TEMPEST-DEVELOPMENT-NOTES.md
- TEMPEST-BEHAVIOR-SPEC.md

Record the following decision:

**Shared enemy-firing cadence: 20 Hz**

Evidence classification: PROJECT TRANSLATION / manually accepted provisional fidelity setting.

Rationale:

Neal manually compared candidate firing cadences against MAME and selected 20 Hz as the closest acceptable current approximation.

The exact Atari arcade firing cadence has not been objectively established.

Future revision is permitted when stronger arcade timing evidence becomes available.

Preserve the distinction between manual acceptance and ROM-backed behavior.

Update command-line help or other directly affected documentation that still identifies 27.34375 Hz as the production default.

Do not rewrite historical investigation reports or CSV datasets.

Save the substantive prompt and a concise implementation report using the established AI-Logs conventions.

## 7. Repository protection

Inspect starting Git status, branch, HEAD, upstream, and existing worktree changes before editing.

Preserve all unrelated modifications and untracked files.

Keep changes limited to the shared default, directly dependent tests, and necessary documentation.

Do not perform broad refactoring.

Do not stage, commit, or push.

Manual acceptance is required before final closeout.

## 8. Completion criteria

The milestone is complete when:

- 20 Hz is the production default across Levels 1–99.
- Explicit diagnostic cadence overrides still work.
- Existing enemy-firing behavior is otherwise unchanged.
- Focused automated validation passes.
- Durable documentation reflects the accepted decision.
- No unrelated changes or regressions are introduced.

Stop once these requirements are satisfied.

Do not expand the task into additional timing calibration or statistical analysis.

## 9. Final report

Provide a concise report containing:

1. Status: PASS, PARTIAL, or BLOCKED.
2. Files changed.
3. Where the shared 20 Hz default is defined.
4. Confirmation that explicit cadence overrides remain available.
5. Focused test and build results.
6. Any outstanding validation limitations.
7. Exact command for Neal to launch normal interactive gameplay at the new default.

Do not claim manual acceptance.

Do not recommend additional firing-data analysis as part of this milestone.

TEMPEST-END-PROMOTE-20HZ-PRODUCTION-DEFAULT

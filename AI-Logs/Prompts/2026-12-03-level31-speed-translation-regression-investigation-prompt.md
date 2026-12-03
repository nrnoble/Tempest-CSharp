# Level 31 Flipper/Tanker Speed-Translation Regression Investigation

Date: 2026-12-03

## Task

Perform a bounded, read-only investigation of Level 31's Flipper/Tanker host
climb speed. Level 31 currently maps raw speed `$60` to 5.0 host units/update;
Neal reports arcade/MAME enemy climb speeds appear practically stable across
Levels 17-32. Determine why 5.0 is used and whether an already accepted
Levels 17-30 practical translation should be reused.

Read the current Level 31 selector-correction and bounded Level 31
implementation reports, then the relevant Level 29/30 speed sections of the
behavior spec and development notes. Compare Levels 29, 30, and 31 only;
inspect a few earlier accepted speed constants only if needed to identify a
repeated translation model.

## Constraints

- Read-only for production and tests; no implementation or permanent test edits.
- Do not reopen selector/admission behavior, Flipper movement patterns,
  projectile speed, or arcade speed research.
- Do not run MAME, a runtime debugger, the interactive game, or new recordings.
- Preserve the accepted projectile speed of 5 for effective Levels 21-32.
- Do not modify Level 31 caps (Pulsars 4 / Fuseballs 1 / Spikers 1), Level 15
  Flipper behavior, or Levels 1-30.
- Identify raw speed input, effective parameter level, host translation,
  production consumers, and any conversion policy. Distinguish ROM/raw data
  from project host translation.
- Calculate `5 - TankerSpeed` for considered translations. Do not optimize for
  exactly +2; a positive, clearly visible lead is required.
- If an existing accepted practical translation supports a bounded
  correction, state the precise constant/configuration seam; do not implement.
- Record starting Git state, validation, unresolved issues, and manual
  acceptance status. Do not stage, commit, or push.

## Required artifacts

Create the matching prompt and report under `AI-Logs/Prompts/` and
`AI-Logs/Reports/`, plus a concise Process Audit under
`AI-Logs/Process Audits/`, all dated 2026-12-03 and using
`level31-speed-translation-regression-investigation`.

The report must include the Level 29/30/31 comparison, root cause, raw-versus-
host analysis, projectile lead, affected Flipper/Tanker consumers, correction
readiness, and confirmation that selector/caps/behavior remained untouched.
Run the narrow comparison needed for diagnosis and `git diff --check`; verify
no production/test edits remain. Manual acceptance remains Neal's responsibility.

TEMPEST-END-LEVEL31-SPEED-TRANSLATION-REGRESSION-INVESTIGATION-COMPLETE

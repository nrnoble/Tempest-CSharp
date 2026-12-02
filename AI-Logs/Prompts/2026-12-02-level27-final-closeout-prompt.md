# Level 27 Final Closeout Prompt

Date: 2026-12-02

## Scope

Perform final closeout of manually accepted Level 27. Record manual acceptance,
update durable project documentation, run the standard closeout validation
ladder, stage only coherent Level 27 closeout work, commit, push normally to
`master -> origin/master`, independently verify GitHub, and stop at the new
Level 27 checkpoint.

## Constraints

- Current authority is the Level 27 implementation report, the Level 26 final
  closeout report, current production source, and the relevant durable
  documentation.
- Levels 1-27 become accepted production. Level 27 is terminal. Level 28+
  remains unsupported.
- Level 27 reuses the accepted Level 11 canonical presentation and Flipper
  semantics.
- No ROM extraction, MAME debugging, new gameplay investigation, Level 28
  implementation, or rendering correction is authorized.
- Preserve the stable effective-Level-21-through-32 projectile translation of
  5 host units/update.
- Preserve the global development-only `--invincible` path.
- The shared Level 11/27 rim-Flipper/Pulsar appearance discrepancy is deferred
  and non-blocking. Broader Pulsar behavior remains deferred.
- Protected recordings/profile inputs, screenshots, videos, TEMP/private files,
  MAME artifacts, Process Audits, Session Thoughts, and unrelated `.github`
  changes must not be staged.
- Commit and push are explicitly authorized. One coherent closeout commit is
  preferred. Do not force-push or rewrite history.

## Completion token

TEMPEST-END-LEVEL27-FINAL-CLOSEOUT-COMPLETE

# Tempest Level 31 Final Closeout and Push

## Scope

Complete the final closeout of manually accepted Level 31. Neal reports
`LEVEL 31 MANUAL ACCEPTANCE — PASS` after the selector-dispatch and
Flipper/Tanker speed corrections. Record acceptance durably and establish
accepted production Levels 1–31, Level 31 terminal, and Level 32+ unsupported.
Do not implement Level 32, investigate gameplay, retune speed, launch the
interactive game, or launch MAME.

The current Level 31 production must use `Level31WaveSelection` ahead of the
Level 11 parameter-development baseline branch. Preserve the Level 11 baseline
for its other consumers. Preserve production-path coexistence and selector
ownership regressions for Levels 11, 15, and 30.

Record Level 31's practical Flipper/Tanker host speed as `3.09375`, retaining
raw Flipper speed `$60`; this is an accepted PROJECT TRANSLATION, not literal
raw-speed equality. Preserve enemy projectile speed `5`, sustained positive
Tanker projectile lead, and explicit Pulsar deep-side speed `5.0`. Record
manually verified maximums Pulsars/Fuseballs/Spikers = 4/1/1; ordinary supply
31, seven physical slots, Flippers 0–5 with ordinary selection disabled,
Tankers 1–3, Spikers 1–1, Pulsars 1–4, Fuseballs 1–1, and Tanker cargo of two
Flipper identities.

Preserve accepted Level 15 Flipper behavior and canonical presentation reuse
for Level 31. Preserve the Levels 27–32 working assumption that fundamental
enemy behavior is stable unless Neal observes a concrete discrepancy, and
defer broader Pulsar behavior until after Level 32. Do not investigate the
deferred Level 11/27 rim-entity visual issue.

## Authority and preservation

Read the current Level 31 selector-dispatch and speed-translation correction
reports, the current Level 30 closeout, and relevant durable documentation.
Use current source and superseding evidence; do not revive stale candidate
assumptions or redo ROM extraction. Inspect branch, HEAD, tracking, index,
tracked changes, and relevant untracked files. Preserve all unrelated existing
work. Do not modify protected recordings, MAME material, screenshots, videos,
TEMP/private/user files, or unrelated AI artifacts.

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` with the
accepted checkpoint, Level 31 configuration and evidence classifications,
manual acceptance, corrected selector and speed translations, preserved
Pulsar speed, Level 15 reuse, projectile lead, Level 31 terminal boundary,
Level 32 unsupported boundary, and deferred Pulsar investigation.

## Validation and Git authorization

Run Level 31 focused production/configuration, selector/admission and
Level 11/15/30 ownership, caps, Tanker cargo, projectile lead, Level 29/30
speed, Level 15 Flipper/presentation reuse, Level 30→31 progression,
Level 31 terminal/Level 32 unsupported, and global `--invincible` checks.
Run accepted Levels 1–30 contracts, the immutable Levels 1–16 campaign
profile, protected Level 17-origin recording, full solution tests with a
bounded hang timeout, fresh non-incremental Release build, and
`git diff --check`. Never regenerate or modify protected profile/recording
assets. If an accepted gameplay gate fails, stop without gameplay edits.

This task explicitly authorizes staging, one coherent production closeout
commit, pushing `master` to `origin/master`, read-only independent GitHub
verification, and closeout-report synchronization. Stage only Level 31
production, directly related Level 30→31 boundary changes, tests, durable
documentation, and legitimate related Level 31 prompt/report records under
the current closeout policy. Exclude unrelated `.github/copilot-instructions.md`,
Process Audits unless policy requires them, Session Thoughts, MAME and user
assets, private material, and unrelated AI records. Review staged paths and
diff before committing; do not force-push or rewrite history.

Create and maintain
`AI-Logs/Reports/2026-12-03-level31-final-closeout-report.md`. Record actual
validation, staged inventory/exclusions, production commit SHA/message, push,
independent GitHub verification, final local state, and any report-sync commit.
Update it immediately after commit, push, remote verification, and final local
state capture. Do not leave completed actions marked pending or create an
infinite report-sync loop. Do not create a Process Audit or Session Thoughts.

## Completion token

TEMPEST-END-LEVEL31-FINAL-CLOSEOUT-COMPLETE

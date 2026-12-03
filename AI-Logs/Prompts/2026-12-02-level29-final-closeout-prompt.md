# Tempest Level 29 Final Closeout and Push

## Scope and authority

Perform final closeout of manually accepted Level 29. Neal reports
`LEVEL 29 MANUAL ACCEPTANCE — PASS`; no gameplay correction, investigation,
MAME launch, or interactive game launch is authorized. Do not implement Level
30. Read the complete bounded Level 29 implementation report, the Level 28
final closeout, and current Level 28 sections of both durable behavior
documents. Use current validated or superseding evidence and do not reopen
accepted behavior.

Final checkpoint:

- Accepted production: Levels 1-29.
- Current candidate: none.
- Level 29 is terminal.
- Level 30+ is unsupported.

## Accepted Level 29 behavior and configuration

Record the current implementation configuration without re-extracting it:

- Displayed/effective Level 29; progression index 28; canonical presentation
  owner Level 13.
- Ordinary original supply 27; seven physical enemy slots.
- Flippers 0-5, with ordinary selection disabled; Tankers 1-1; Spikers 1-2;
  Pulsars 2-2; Fuseballs 1-1.
- Tanker cargo raw types `$01`, `$01`; starting Spike raw `$A0`, translated
  to approximately 142.857 host units.
- Flipper/Tanker speed 3.375; Spiker speed 1.5.
- Pulsar threshold `$A0`, pulse beat `$04`, flip rate `$14`, firing disabled.
- Fuseball movement inputs `$00` / `$C0`.
- Shot holdoff 20 ticks; enemy-shot capacity 3; shared enemy-projectile
  movement 5 host units/update.

Accept Level 29 Pulsar bounds as 2/2. Do not reconcile the older prose summary
or the accepted Level 28 translation, and preserve the broader deferred
Pulsar behavior issue until after Level 32. Reuse accepted Level 13 Flipper
semantics (`BelowRimFlipperProgram.Level9SpikeSensitive`) and canonical
presentation. Do not add Level-29-specific geometry, projection, calibration,
placement, or ExitZoom correction. Preserve the Levels 27-32 reuse policy,
the shared Levels 21-32 projectile translation, and global DEVELOPMENT-ONLY
`--invincible` support. Keep the shared Level 11/27 rim-entity rendering issue
deferred/non-blocking.

Natural progression is Level 28 -> ExitZoom -> Level 29 Approach -> Level 29
Playing. Level 29 is terminal; Level 30+ remains unsupported.

## Documentation and validation

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md`
concisely, preserving evidence classifications and avoiding implementation
chronology. Record the manual acceptance, configuration, Pulsar 2/2
disposition, Level 13 Flipper/presentation reuse, stable projectile
translation, progression/terminal boundary, Levels 27-32 reuse policy, and
deferred issues.

Run the closeout ladder: Level 29 focused production/composition/selector
tests; Level 13-to-29 Flipper reuse and Level 13/29 presentation equivalence;
Level 28-to-29 progression and Level 29 terminal/Level 30 unsupported;
shared Tanker/projectile translation; global `--invincible`; actor,
completion, and reconstruction regressions; frozen Levels 1-28 accepted
contracts; the immutable Levels 1-16 campaign profile; protected Level
17-origin recording; the full solution suite with a bounded hang timeout;
a fresh non-incremental Release build; and `git diff --check`. Do not
regenerate profiles or recordings, patch gameplay on an accepted-gate failure,
or launch MAME/the game.

## Repository and Git boundaries

Inspect branch, HEAD, upstream, worktree, index, and untracked artifacts before
staging. Confirm accepted Level 28 as the production baseline. Preserve and
exclude the pre-existing `.github/copilot-instructions.md` modification and
all unrelated user, Process Audit, Session Thoughts, MAME, reference, TEMP,
recording, screenshot, video, and rejected/stale material.

Stage only coherent accepted Level 29 source/tests, necessary progression and
terminal-boundary updates, durable documentation, and relevant Level 29
prompt/report records. Review the staged inventory and diff. Commit one
coherent closeout using `Complete accepted Level 29 production`; push
`master` to `origin/master` without force. Independently verify the pushed
commit and remote Level 29 source, tests, configuration, presentation/Flipper
reuse, projectile translation, and Levels 1-29 / Level 29 terminal / Level 30
unsupported checkpoint.

Synchronize the closeout report immediately after commit, push, GitHub
verification, and final status capture. Do not leave completed actions marked
pending. Final state must verify `master`, matching local/remote commit, clean
staging, and explicitly identify any remaining tracked worktree changes.

## Manual acceptance and completion

Manual acceptance is already reported PASS; do not launch the game. Preserve
the candidate-specific handoff commands in the report:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 28 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10 --invincible
```

Completion token:

`TEMPEST-END-LEVEL29-FINAL-CLOSEOUT-COMPLETE`

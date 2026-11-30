# Tempest Level 20 Rejected Spiker Lifecycle Rollback

Date: 2026-11-29

## Task

Surgically roll back only the rejected generic Spiker maximum-height/lifecycle
candidate while retaining the earlier valid Level 20 speed, destroyability,
presentation, mapping, wave, and progression work.

## Scope

- Restore `Spiker.cs` to the successful speed-correction lifecycle semantics.
- Preserve positive finite Level 20 Spiker speed `$D0` / `$FE80` / `1.5f`.
- Preserve ordinary-shot destroyability and projectile lead.
- Remove `SpikerRomBoundaryMapper`, `NearRimHop`, shortest-lane hop behavior,
  and global shared-lifecycle policy changes introduced solely by the rejected
  candidate.
- Restore earlier test expectations across Levels 4-16 and Level 15.
- Preserve Levels 17-19 Spiker ineligibility and Level 20 production work.
- Do not attempt another maximum-height fix.
- Do not stage, commit, push, or launch the interactive game.

## Authority

Read the 2026-11-28 generic correction, maximum-height correction, maximum-height
root-cause investigation, speed/destroyability root-cause investigation, and
bounded/ROM Level 20 reports. Preserve the historical rejected prompt/report.

## Validation

- Focused Level 20, Level 15/16, Level 7/9, 17-19, Super Zapper tests.
- Unmodified `lvl1-16.json`: exact Level 17 Playing result.
- Unmodified `lvl-17-test.json`: exact Level 18 PlayerDying result.
- Full suite.
- Fresh non-incremental Release build.
- `git diff --check`.

## Completion token

TEMPEST-END-LEVEL20-REJECTED-SPIKER-LIFECYCLE-ROLLBACK-COMPLETE

# Development-Only Global Invincible Blaster Diagnostic Report

Date: 2026-11-30

## Scope

Implemented the `--invincible` development-only runtime diagnostic for the
current production simulation. It has no level-specific eligibility logic and
does not extend the implemented-level boundary.

## Pre-edit findings

- CLI parsing is centralized in `DebugController`; interactive startup is wired
  from `Program` into `TempestGame`.
- Recording/startup metadata is represented by `GameplayStartupConfiguration`,
  while live invincibility is a runtime property and is not persisted there.
- Ordinary enemy contact and projectile contact converge on `KillPlayer()`.
- Spike contact is an independent reverse-zoom destruction seam and enters
  `ReverseZoom` plus a separate life decrement.
- `PlayerDying`, life decrement and re-entry are entered by the shared death
  lifecycle after `KillPlayer()` starts them.
- The Pulsar and Fuseball collision methods change their accepted enemy states
  before calling the shared destruction seam; their normal threat detection
  remains intact while invincibility suppresses only the Blaster consequence.

## Implementation

- Added `DebugController.TryParseInvincible` for `--invincible`, omitted=false,
  duplicate rejection and no-value rejection.
- Added `--invincible` compatibility to gameplay file option parsing.
- Added `TempestGame.Invincible` and a final optional constructor parameter.
- Gated `KillPlayer()` at the authoritative shared state transition.
- Gated Spike contact before `ReverseZoom` state and its death timer.
- Propagated invincibility through live startup and visible/file playback
  sessions. It is not added to recording startup metadata.
- Updated CLI help/README documentation.

## Preserved behavior

- With the flag absent, constructor and collision behavior default to
  `invincible=false`.
- Enemy movement, firing, projectiles, collision detection and wave obligations
  are unchanged.
- Firing and Super Zapper remain usable; no invincibility presentation or HUD
  behavior was added.
- Unsupported direct-start levels still fail existing level-validation logic.
- Pulsar production behavior was not modified or investigated.

## Validation

PASS — focused parser, invincibility, default death and audio tests:
104 tests passed.

PASS — full test project:
2180 tests passed.

PASS — clean non-incremental Release solution build:
zero errors and zero warnings in the final build summary.

PASS — `git diff --check`.

Covered:

- valueless flag parsing, duplicate and malformed/near-match rejection;
- compatibility with direct supported Levels 1, 7, 16 and 24;
- omitted flag regression against the existing enemy-bullet death seam;
- invincible enemy-bullet contact at representative campaign levels;
- repeated destroy-capable threats with no delayed death or life change;
- Spike reverse-zoom contact bypass coverage;
- unsupported direct-start Level 25 remains rejected;
- fire and Super Zapper remain callable while the Blaster remains in Playing;
- existing default player-death and audio suites remain unchanged.

Enemy movement and firing are preserved because invincibility only gates
destruction transitions; no enemy update or eligibility logic was changed.
Existing full-suite completion, scoring and progression coverage passed.

## Manual acceptance

Manual acceptance remains pending. Use:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 24 --lives 10 --invincible
```

Normal comparison:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 24 --lives 10
```

## Completion disposition

No files were staged, committed or pushed.

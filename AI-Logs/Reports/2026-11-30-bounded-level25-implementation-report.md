# Bounded Level 25 Implementation Report

Date: 2026-11-30

Prompt: [2026-11-30-bounded-level25-implementation-prompt.md](../Prompts/2026-11-30-bounded-level25-implementation-prompt.md)

## Disposition

**LEVEL 25 STABLE FOR MANUAL TESTING**

Displayed Level 25 is implemented as a bounded production candidate. Level 26+
remains unsupported, Levels 1-24 remain preserved, and no commit or push was
performed.

## Starting worktree provenance

The starting branch was `master` at
`2e2a7d8d383fe6ef9e8c8cc961a7273590178e60`, tracking `origin/master`.
Pre-existing tracked edits for canonical presentation-owner consolidation,
the global `--invincible` diagnostic, and associated tests/documentation were
preserved. Pre-existing untracked AI artifacts, protected reference material,
TEMP material, and user assets were left untouched.

The rejected generic actor-limits/speed/ammunition routing consolidation is not
present in the implementation source or tests.

## Implemented configuration

- Displayed/effective level: 25 / 25
- Progression index: 24
- Canonical shape: Shape 14, canonical owner Level 9
- Board index: 13
- Palette: cycle 1
- Ordinary enemy supply: 28
- Starting Spike: raw `$C0`, translated to 85.714 host units
- Egg/admission: 4 initial/max active, 2 approaching, 50-tick release/hatch,
  lanes 0-15, directions `+1,-1`
- Flippers: minimum 0, maximum 4; ordinary selection disabled
- Tanker: minimum/maximum 1/1
- Spiker: minimum/maximum 1/2
- Pulsar: minimum/maximum 2/2
- Fuseball: minimum/maximum 1/1
- Physical enemy slots: 7
- Flipper/Tanker speed: 3.28125
- Spiker speed: 1.5
- Pulsar threshold: `$A0`, pulse `$04`, flip rate `$14`, fixed speed 1.375
- Fuseball movement flag/probability: `$00/$C0`
- Firing: 20-tick holdoff, 3 active enemy-shot slots, `$C0` shot speed,
  medium Pulsar firing disabled

## Movement and cargo

Ordinary Level 25 `$53` Flippers use the existing
`BelowRimFlipperProgram.Level9SpikeSensitive` semantic route. The implementation
does not alter the existing Level 5, 9, 13, or 21 mappings.

Tanker cargo uses the separate straight `$07` route through
`TankerCargoMovementProgram.Straight07`. It does not inherit the ordinary `$53`
Spike-sensitive route.

## Presentation and progression

Level 25 reuses Level 9 production geometry and presentation calibration through
the canonical-owner lookup. Level 24 now advances to Level 25, and Level 25 is
terminal. Direct Level 25 startup is accepted. Level 26 and above are rejected
by existing direct-start validation.

The development-only global `--invincible` diagnostic also accepts the
supported Level 25 path and remains level-independent.

## Files changed

- `src/Tempest.Game/Levels/Level25WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level25ProductionTests.cs`
- Existing progression, CLI, invincibility, and terminal-boundary tests updated
  for the 25-level terminal boundary
- This prompt/report pair

## Validation

| Gate | Result |
|---|---|
| Focused Level 24/25, presentation, and invincibility tests | PASS - 34/34 |
| Campaign/profile plus Level 24/25 integration | PASS - 39/39 |
| Full solution suite | PASS - 2185/2185 |
| Fresh non-incremental Release build | PASS - 0 warnings, 0 errors |
| Immutable Level 17 headless recording | PASS - 2609/2609, `RecordingCompleted`, final Level 18 |
| `git diff --check` | PASS |

## Technical debt

- Level 25 uses a semantically named ROM-wave-policy seam, consistent with the
  existing per-level accepted architecture.
- No rejected broad routing consolidation was introduced.
- Manual arcade gameplay acceptance remains pending.

TEMPEST-END-BOUNDED-LEVEL25-IMPLEMENTATION-COMPLETE

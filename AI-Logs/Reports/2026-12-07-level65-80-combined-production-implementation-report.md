# Levels 65-80 Combined Production Implementation Report

## Executive summary

**CANDIDATE IMPLEMENTATION COMPLETE; MANUAL ACCEPTANCE PENDING.**

Levels 65-80 are implemented together as one production-candidate range.
The implementation adds range-based supply, alternating speed families,
Pulsar/timing configuration, invisible ordinary tube-wireframe rendering,
cycle-five first-cycle palette translation, direct startup, and natural
progression through Level 80. Level 81 remains unsupported. No interactive
game was launched.

## Starting repository state

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `b2bed7e81c20a9ffbf1c5dd983a50e966fca5b14`.
- Pre-existing local state included a modified `.gitignore`, untracked
  `.cursor/`, existing workspace-normalization AI-Logs, the paired Levels
  65-80 investigation prompt/report, and `TestResults/` diagnostics.
- No reset, restore, stash, clean, rebase, commit, or push was performed.
- Pre-existing local state was preserved and not staged.

## Authority inspected

The implementation used:

- `AI-Logs/Reports/2026-12-07-level65-80-rom-configuration-speed-investigation-report.md`
- its paired investigation prompt;
- the Levels 49-64 final closeout and implementation records;
- applicable project instructions and durable behavior documents;
- current production configuration, progression, speed, Pulsar, projectile,
  cargo, palette, repeated-shape, and renderer architecture.

No ROM analysis was repeated and no raw ROM copy or protected visual asset
was opened or modified.

## Implementation architecture

### Range configuration

Added `Level65Through80WaveSelection` with:

- Medium/base supplies 35-50 and ROM-equivalent Hard supplies;
- maxima 3 Tankers, 5 Flippers, 3 Pulsars, 3 Fuseballs, 1 Spiker;
- minima/admission values 1 Tanker, 0 Flippers, 1 Pulsar, 1 Fuseball,
  1 Spiker;
- aggregate physical enemy admission remains 6;
- raw `$D0 -> 1.5f` Spiker reuse;
- odd/even Tanker/Flipper and Fuseball movement families;
- four-slot Medium enemy-shot capacity and 10-tick holdoff.

### Movement and firing

Odd Levels 65-79 use Flipper/Tanker `5.0f`, Fuseball `10.0f`, and enemy-shot
`7.0f`. Even Levels 66-80 use Flipper/Tanker `5.96875f`, Fuseball
`11.9375f`, and enemy-shot `7.96875f`. This preserves the accepted positive
Tanker-shot lead.

Pulsar configuration uses fixed `1.375f`, the level-selected Flipper/Tanker
speed for the other leg, the existing raw-threshold mapping for `$C0`,
`$08` pulse accumulation, and 10/20-tick odd/even lane-flip intervals.

### Rendering and palette

Added a rendering-only `SuppressOrdinaryTubeWireframe` policy for Levels
65-80. The tube model, geometry, lane topology, projection, player
movement, enemy paths, Spike data, and shot paths remain intact. Ordinary
rails/rims are suppressed while special lane/player/Zapper and independent
Pulsar rendering paths remain available.

Cycle-five Levels 65-80 translate through the established first-cycle
color-role palette as a PROJECT TRANSLATION. This is not represented as
ROM-backed palette recovery.

### Repeating shapes and progression

Levels 65-80 reuse canonical Levels 1-16 definitions, shape identity,
lane/player setup, spawn lanes, Flipper pivot metadata, and below-rim
programs. Level 64 progresses naturally to Level 65, every subsequent range
transition is connected through Level 80, direct startup supports Levels
65-80, Level 80 is terminal, and Level 81 is unsupported.

## Composition and accounting

The implementation reuses the existing typed Tanker-cargo architecture,
identity accounting, homogeneous cargo handling, species caps, aggregate
admission behavior, and re-entry/lifecycle safeguards. It does not invent
fixed whole-wave species totals or cargo probabilities.

The investigation's `PARTIALLY VERIFIED` composition caveat remains
non-blocking and unresolved as a whole-wave/cargo equivalence question.

## Changed files

Primary production changes:

- `src/Tempest.Game/Levels/Level65Through80WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `src/Tempest.Game/Levels/Level39Through43WaveSelection.cs`
- `src/Tempest.Game/Gameplay/Pulsar.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Rendering/CyclePaletteResolver.cs`
- `src/Tempest.Game/Rendering/AtariHudVector.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`

Focused tests:

- `tests/Tempest.Game.Tests/Level65Through80ProductionTests.cs`

The implementation also updated directly affected terminal-boundary,
direct-start, palette, repeated-shape, and policy tests.

## Validation

- Focused Levels 65-80/boundary/policy suite: **PASS**, 87 passed.
- Complete automated solution suite: **PASS**, 2,532 passed.
- Campaign/profile and protected playback tests included in the complete suite:
  **PASS**.
- Clean Release solution build: **PASS**, 0 warnings, 0 errors.
- `git diff --check`: **PASS**.
- Interactive gameplay was not launched.

## Manual acceptance

Manual gameplay and presentation acceptance remain pending. Neal can test
individual direct starts with:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 65
dotnet run --project src\Tempest.Game -- --start-level 66
dotnet run --project src\Tempest.Game -- --start-level 67
dotnet run --project src\Tempest.Game -- --start-level 68
dotnet run --project src\Tempest.Game -- --start-level 69
dotnet run --project src\Tempest.Game -- --start-level 70
dotnet run --project src\Tempest.Game -- --start-level 71
dotnet run --project src\Tempest.Game -- --start-level 72
dotnet run --project src\Tempest.Game -- --start-level 73
dotnet run --project src\Tempest.Game -- --start-level 74
dotnet run --project src\Tempest.Game -- --start-level 75
dotnet run --project src\Tempest.Game -- --start-level 76
dotnet run --project src\Tempest.Game -- --start-level 77
dotnet run --project src\Tempest.Game -- --start-level 78
dotnet run --project src\Tempest.Game -- --start-level 79
dotnet run --project src\Tempest.Game -- --start-level 80
```

Manual testing should cover alternating difficulty/speed, Tanker-shot lead,
Pulsar timing/movement, Fuseball speed, Spiker behavior, invisible-tube
presentation, remaining special vectors, and cycle-five palette roles.

## Git disposition

- No files were staged.
- No commit or push was created.
- Pre-existing `.gitignore`, `.cursor/`, normalization AI-Logs, and
  `TestResults/` remain untouched/unrelated.
- The implementation candidate remains in the worktree.
- Level 81 remains unsupported.

TEMPEST-END-LEVEL65-80-COMBINED-PRODUCTION-IMPLEMENTATION-COMPLETE

# Levels 39-43 Bounded Production Implementation Report

Date: 2026-12-06

## Executive summary

Task classification: bounded five-level candidate production implementation.
Levels 39-43 now have production identities, distinct configuration sheets,
explicit wave-policy ownership, direct startup, and natural progression through
Level 43. Level 43 is terminal and Level 44+ remains unsupported. Automated
validation passed. Neal's level-by-level manual gameplay acceptance remains
pending.

## Starting state and authority

- Workspace: `C:\Users\nrnob\source\repos\Tempest`
- Starting branch: `master`
- Starting HEAD: `bcccb4efacff43b0be4ed750d4702220dcd8b2c7`
- Tracking: `origin/master`; ahead/behind was 0/0
- Starting index: empty
- Starting production checkpoint: Levels 1-38 accepted
- Pre-existing unrelated state: `.gitignore` modification, `.cursor/`, and
  workspace-normalization AI records remained untouched
- Primary authorities: `.github/copilot-instructions.md`, durable Tempest
  documents, current Level 33-38 production source, local public Atari
  disassembly, and Neal's supplied Level 39-43 maxima
- No MAME launch, interactive game launch, protected recording modification,
  screenshot/video inspection, or ROM-copy inspection was performed

## Neal's settled observations

Neal supplied the following maxima and Spike behavior:

- Level 39: Tankers 2, Spikers 0, Pulsars 3, Fuseballs 5
- Level 40: Tankers 2, Spikers 0, Pulsars 5, Fuseballs 3
- Level 41: Tankers 2, Spikers 0, Pulsars 5, Fuseballs 3
- Level 42: Tankers 2, Spikers 0, Pulsars 5, Fuseballs 3
- Level 43: Tankers 2, Spikers 1, Pulsars 5, Fuseballs 3
- Levels 39-43 use the established normal/default starting-Spike
  representation

These values are `ARCADE-OBSERVED / SUPPLIED BY NEAL`.

## Independent configuration sheets

### Level 39

| Field | Value | Evidence / C# representation |
|---|---|---|
| Displayed / progression / effective | 39 / 38 / 39 (`$27`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary supply | 31 | ROM-BACKED; `OrdinaryEnemySupply(39)` |
| Physical/project envelope | 7 | PROJECT TRANSLATION; accepted high-level envelope |
| Presentation / shape / board | Level 7 / row 6 / board 6 | ACCEPTED REPEATED BEHAVIOR |
| Palette | cycle 2 | PROJECT TRANSLATION |
| Starting Spikes | 20 host units | PROJECT TRANSLATION / existing default representation |
| Flippers / Tankers / Spikers | 0-5 / 1-2 / 0-0 | ROM bounds plus Neal no-Spiker observation |
| Pulsars / Fuseballs | 1-3 / 1-5 | Neal supplied maxima |
| Cargo vector | `[01,01,03,03]` | ROM-BACKED boundary: Flipper/Fuseball pair types |
| Flipper owner | Level 7 / `Straight07` | ACCEPTED REPEATED BEHAVIOR |
| Speed/projectile | 3.09375 / 5 / holdoff 20 / 3 shots | PROJECT TRANSLATION / shared high-level policy |

### Level 40

| Field | Value | Evidence / C# representation |
|---|---|---|
| Displayed / progression / effective | 40 / 39 / 40 (`$28`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary supply | 31 | ROM-BACKED; `OrdinaryEnemySupply(40)` |
| Physical/project envelope | 7 | PROJECT TRANSLATION |
| Presentation / shape / board | Level 8 / row 7 / board 7 | ACCEPTED REPEATED BEHAVIOR |
| Palette | cycle 2 | PROJECT TRANSLATION |
| Starting Spikes | 20 host units | PROJECT TRANSLATION / existing default representation |
| Flippers / Tankers / Spikers | 0-5 / 1-2 / 0-0 | ROM bounds plus Neal no-Spiker observation |
| Pulsars / Fuseballs | 1-5 / 1-3 | Neal supplied maxima |
| Cargo vector | `[01,01,02,03]` | ROM-BACKED; Flipper/Pulsar/Fuseball homogeneous pairs |
| Flipper owner | Level 8 / `Level8ConstantFlip` | ACCEPTED REPEATED BEHAVIOR |
| Speed/projectile | 3.09375 / 5 / holdoff 20 / 3 shots | PROJECT TRANSLATION / shared high-level policy |

### Level 41

| Field | Value | Evidence / C# representation |
|---|---|---|
| Displayed / progression / effective | 41 / 40 / 41 (`$29`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary supply | 35 | ROM-BACKED; `OrdinaryEnemySupply(41)` |
| Physical/project envelope | 7 | PROJECT TRANSLATION |
| Presentation / shape / board | Level 9 / row 13 / board 8 | ACCEPTED REPEATED BEHAVIOR |
| Palette | cycle 2 | PROJECT TRANSLATION |
| Starting Spikes | 20 host units | PROJECT TRANSLATION / existing default representation |
| Flippers / Tankers / Spikers | 0-5 / 1-2 / 0-0 | ROM bounds plus Neal no-Spiker observation |
| Pulsars / Fuseballs | 1-5 / 1-3 | Neal supplied maxima |
| Cargo vector | `[01,01,02,03]` | ROM-BACKED |
| Flipper owner | Level 9 / `Level9SpikeSensitive` | ACCEPTED REPEATED BEHAVIOR |
| Speed/projectile | 3.09375 / 5 / holdoff 20 / 3 shots | PROJECT TRANSLATION / shared high-level policy |

### Level 42

| Field | Value | Evidence / C# representation |
|---|---|---|
| Displayed / progression / effective | 42 / 41 / 42 (`$2A`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary supply | 35 | ROM-BACKED; `OrdinaryEnemySupply(42)` |
| Physical/project envelope | 7 | PROJECT TRANSLATION |
| Presentation / shape / board | Level 10 / row 9 / board 9 | ACCEPTED REPEATED BEHAVIOR |
| Palette | cycle 2 | PROJECT TRANSLATION |
| Starting Spikes | 20 host units | PROJECT TRANSLATION / existing default representation |
| Flippers / Tankers / Spikers | 0-5 / 1-2 / 0-0 | ROM bounds plus Neal no-Spiker observation |
| Pulsars / Fuseballs | 1-5 / 1-3 | Neal supplied maxima |
| Cargo vector | `[01,01,02,03]` | ROM-BACKED |
| Flipper owner | Level 10/26 / player-relative flip-away | ACCEPTED REPEATED BEHAVIOR |
| Speed/projectile | 3.09375 / 5 / holdoff 20 / 3 shots | PROJECT TRANSLATION / shared high-level policy |

### Level 43

| Field | Value | Evidence / C# representation |
|---|---|---|
| Displayed / progression / effective | 43 / 42 / 43 (`$2B`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary supply | 35 | ROM-BACKED; `OrdinaryEnemySupply(43)` |
| Physical/project envelope | 7 | PROJECT TRANSLATION |
| Presentation / shape / board | Level 11 / row 8 / board 10 | ACCEPTED REPEATED BEHAVIOR |
| Palette | cycle 2 | PROJECT TRANSLATION |
| Starting Spikes | 20 host units | PROJECT TRANSLATION / existing default representation |
| Flippers / Tankers / Spikers | 0-5 / 1-2 / 1-1 | ROM bounds plus Neal supplied maximum |
| Pulsars / Fuseballs | 1-5 / 1-3 | Neal supplied maxima |
| Cargo vector | `[01,01,02,03]` | ROM-BACKED |
| Flipper owner | Level 11/27 / repeating-$24 | ACCEPTED REPEATED BEHAVIOR |
| Speed/projectile | 3.09375 / 5 / holdoff 20 / 3 shots | PROJECT TRANSLATION / shared high-level policy |

## Default Spikes and Spikers

All five configurations use `StartingSpikeHeight = 20`, matching the existing
accepted host-height default representation used by Levels 36-38. Levels
39-42 set their policy maximum to zero Spikers and cannot admit normal
Spikers. Level 43 sets its maximum to one and reuses the existing accepted
Spiker actor, firing, growth, and relative-projectile behavior. No new Spike
height, static-Spike, growth, or per-level Spiker strategy was created.

## Production implementation

Production changes include:

- Five separate `Level39Production` through `Level43Production` configurations
- Explicit 39-43 policy properties and selectors
- `38 -> 39 -> 40 -> 41 -> 42 -> 43` progression
- Level 43 terminal and Level 44 unsupported
- Level 39-43 Egg/admission dispatch
- Typed Tanker cargo vectors and species maxima
- Level 39's distinct Fuseball cargo vector
- Level 40-43 Pulsar/Fuseball cargo support
- Canonical 7-11 presentation reuse and cycle-2 palette ownership
- Corresponding repeated Flipper/cargo movement ownership
- Validator 43-level inventory and terminal/unsupported checks

## Enemy Composition Verification

**PARTIALLY VERIFIED - NON-BLOCKING.** Ordinary supply, physical envelope,
Neal-supplied maxima, no-Spiker/Spiker eligibility, cargo vectors, and fixed
maximum accounting are established by the bounded source and existing
architecture. Exact variable whole-wave final totals and cargo rarity remain
outside this milestone. The implementation uses deterministic fixed-seed
selector tests and the existing variable production RNG model; it does not
invent a rarity or fixed whole-wave tuple.

## Changed paths

Production:

- `src/Tempest.Game/Levels/Level39Through43WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`

Tests:

- `tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`
- Updated direct-start, validator, terminal-boundary, invincible, and earlier
  production tests for the immediate campaign boundary through Level 43

Continuity:

- This report
- `AI-Logs/Prompts/2026-12-06-level39-43-bounded-production-implementation-prompt.md`

## Validation

- **PASS** — build: 0 warnings, 0 errors
- **PASS** — focused 39-43/boundary/direct-start: 63/63
- **PASS** — protected Levels 1-16 campaign/profile: 1/1
- **PASS** — protected Level 17-origin playback: 2609/2609;
  `RecordingCompleted`; final accepted telemetry remained Level 18
  `PlayerDying`, score 8175, lives 8
- **PASS** — complete solution suite: 2371 passed, 0 failed, 0 skipped
- **PASS** — fresh non-incremental Release build: 0 warnings, 0 errors
- **PASS** — `git diff --check`
- No protected asset was modified

## Manual handoff

Direct starts:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 39 --lives 10
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 40 --lives 10
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 41 --lives 10
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 42 --lives 10
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10
```

Observation variants:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 39 --lives 10 --invincible
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 40 --lives 10 --invincible
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 41 --lives 10 --invincible
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 42 --lives 10 --invincible
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10 --invincible
```

Natural sequence:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 38 --lives 10
```

Neal should evaluate presentation, default Spikes, Spiker presence/absence,
Tanker/Pulsar/Fuseball caps, repeated Flipper behavior, enemy/projectile
speeds, cargo/death/re-entry, Super Zapper, completion, progression through
Level 43, and terminal behavior.

## Unresolved issues

- Exact variable whole-wave species totals beyond the established minima,
  maxima, cargo vectors, and supply remain non-blocking unanswered.
- Pulsar cargo rarity remains unknown and is not encoded.
- Level 43 relative Spiker/projectile behavior reuses the existing accepted
  shared mechanics rather than a new Level 43-specific tuning investigation.

## Final Git state

- Branch: `master`
- HEAD: `bcccb4efacff43b0be4ed750d4702220dcd8b2c7`
- Tracking: `origin/master`
- Index: empty
- Pre-existing `.gitignore` modification preserved
- `.cursor/` and unrelated workspace-normalization records preserved
- Candidate source/test/report/prompt files unstaged
- No staging, commit, or push performed

Manual acceptance: **PENDING — LEVEL-BY-LEVEL**

LEVELS 39–43 STABLE FOR MANUAL TESTING

# Cycle-2 Blaster-shot color architecture check

## Executive summary

**Classification B: shared global role unrelated to palette cycle.** In the
Level 33 candidate, two static project-translated colors are attached to the
player-shot vector point groups. The renderer draws those colors directly;
it never resolves a cycle-specific shot role. This is a presentation
architecture issue, not merely an independently configurable cycle-2 value.
The actual correct cycle-2 colors were not investigated.

Neal reports Level 33 gameplay passed manual testing. This finding does not
revoke or question that gameplay acceptance. Review of the presentation
architecture is appropriate before closeout, as requested; no color correction
was made.

## Authority, baseline and scope

The initial workspace was `C:\Users\nrnob\source\repos\Tempest`, branch
`experiment/architecture-redesign`, HEAD
`50c6e9b5772657b71b2268719dcae55500f11bb3`, tracking
`origin/experiment/architecture-redesign` at 0 ahead/0 behind. Its current
production source ends at Level 32. After this discrepancy was reported, Neal
identified the actual candidate worktree:
`C:\Users\nrnob\source\repos\Tempest-Level33`.

The candidate is detached HEAD
`8df8ded499074418b9658d54eb56020ae3b784c6` ("Record architecture production
adoption"), with no upstream and an empty index. It contains substantial
pre-existing tracked and untracked Level 33 candidate changes, including
presentation and test changes. These were examined only where relevant and
preserved. The paired task logs are in the initial workspace's requested
AI-Logs paths. Existing other changes in both worktrees are unrelated and
were not modified.

Current candidate source is the authority for this check; the user's manual
acceptance statement is current user-provided information. No historical
reports, ROM, visual assets, or gameplay behavior were used as authority.

## Current shot-color resolution path

- `LevelConfiguration.Level33Production` records displayed level 33 and palette
  index 2 (`Tempest-Level33/src/Tempest.Game/Levels/LevelConfiguration.cs:1412`).
- For cycle-aware roles, `CyclePaletteResolver.ResolvePaletteIndex` calculates
  `(displayedLevel - 1) / 16` and currently bounds inputs to 1-33
  (`Tempest-Level33/src/Tempest.Game/Rendering/CyclePaletteResolver.cs:10`).
  Other role resolvers use that result; for example, the cycle-2 Blaster lane
  color is blue. That lane role is separate from the player-shot color.
- The shot path does **not** go through cycle selection or color-role
  resolution. `PlayerShotVectorProgram` creates two static groups using
  `RomColor8ProjectTranslation` and `RomColor1ProjectTranslation`
  (`Tempest-Level33/src/Tempest.Game/Rendering/PlayerShotVectorProgram.cs:5`).
  The colors are RGBA `(255, 176, 0, 255)` and `(255, 64, 0, 255)`.
  The source labels them PROJECT TRANSLATION / MANUALLY ACCEPTED PRESENTATION;
  that does not establish correct cycle-2 values.
- `VectorRenderer.DrawPlayerShots` iterates the groups and passes each
  `group.ProjectColor` directly to `drawPoint`
  (`Tempest-Level33/src/Tempest.Game/Rendering/VectorRenderer.cs:1461`).
  Geometry and projection vary independently, but color selection has no
  level or palette input.

## Hardcoding and future-cycle sharing

**Is Blaster-shot color individually hardcoded by displayed level? NO.**
The actual shared owner is the static `PlayerShotVectorProgram` group data,
not `CyclePaletteResolver` and not the Blaster lane role.

Levels 34-48 are unsupported and the current resolver rejects them. If later
supported while retaining this rendering path, their shots would all share the
same two *global* values as Level 33 and earlier levels. They would not resolve
to a cycle-2-specific player-shot role. This global sharing does not require
duplicated per-level shot-color configuration, but changing the current global
values would also affect earlier cycles. The intended cycle grouping formula
alone does not supply a shot-color cycle mapping.

## Evidence and validation

`PlayerShotRenderingTests` checks both static translations and renderer color
submission (`Tempest-Level33/tests/Tempest.Game.Tests/PlayerShotRenderingTests.cs:15`).
The Level 33 palette test checks other cycle-2 roles, including the lane, but
not the shot colors (`Tempest-Level33/tests/Tempest.Game.Tests/Level33ProductionTests.cs:220`).
Tests were inspected, not run: this was a read-only architecture check and no
source or tests were changed. No MAME, ROM bytes, screenshots, videos, or
gameplay frames were inspected. No interactive game was launched.

## Smallest follow-up milestone

Separately investigate and, if authorized, introduce shared cycle-specific
resolution for the two shot point-group colors at the presentation seam,
while preserving accepted earlier-cycle output and testing both groups. The
correct cycle-2 color data and its acceptance remain unresolved. No Level 34-48
configuration is needed for this check or proposed now.

## Final worktree and Git state

The paired prompt and report were created only in the initial workspace's
`AI-Logs/Prompts/` and `AI-Logs/Reports/` directories. No production source,
tests, configuration, palettes, renderer, durable documentation, or project
instructions were changed by this task in either worktree. Pre-existing
candidate and initial-workspace changes remain untouched. Both indexes were
empty; nothing was staged, committed, or pushed.

## PRESENTATION ARCHITECTURE DEFECT — REVIEW BEFORE LEVEL 33 CLOSEOUT

The player-shot color has no coherent cycle-level owner; a cycle-2-only
correction cannot be made through existing shot-role data without affecting
the other cycles.

# Tempest C#: Atari Title Animation Investigation Using ROM Evidence and Sampled MAME Frames

## Objective

Perform a focused, read-only investigation of the original Atari TEMPEST title animation and produce enough evidence to implement a recognizable, arcade-faithful vector renderer through the existing C# title interface.

Use these authorities:

1. `Reference/arcade/Tempest Rom Source code.md`
2. A bounded 12-20 frame sample from `UserData/Video/TitleSequence/`
3. Current accepted C# rendering architecture
4. `AI-Logs/Reports/2026-12-18-arcade-attract-mode-investigation-report.md`

## Required investigation

- Reconstruct the seven-letter TEMPEST vector geometry, rectangle geometry, transforms, layer generation, animation state, palette behavior, and copyright placement/color from ROM control flow.
- Reconcile the ROM model with a representative sample of the captured MAME title frames. Do not inspect all frames or unrelated visual assets.
- Identify the smallest C# integration path using the existing title-renderer interface, portrait viewport, vector primitives, and `AttractFlowCoordinator`.
- Recommend a maintainable self-contained renderer that receives elapsed title ticks and emits finite vector segments.
- Explain a practical use of the existing 500-tick title phase without treating 500 ticks as exact arcade timing.
- Recommend focused automated validation and a bounded subsequent implementation milestone; do not implement it.

## Scope and preservation

- Read-only investigation: do not modify production code, tests, assets, attract sequencing, gameplay, leaderboard, firing cadence, or MAME tooling.
- Do not launch MAME, the interactive game, or recorded gameplay.
- Do not use MAME MCP or internet disassembly sources.
- Preserve all pre-existing worktree and index changes.
- Do not commit or push.
- Do not reopen accepted attract, leaderboard, HUD, Game Over, or firing behavior.
- The next milestone must replace the temporary PNG with generated vector geometry and stop for Neal's manual acceptance.

## Deliverables

Create a date-prefixed paired report under `AI-Logs/Reports` containing:

- ROM-backed rendering model with symbols and addresses.
- Sampled-frame observations and major stages.
- ROM-to-frame reconciliation with confirmed behavior distinguished from interpretation.
- Smallest maintainable C# renderer/integration design.
- Timing approach.
- Material uncertainties.
- One bounded implementation milestone, validation plan, manual acceptance command, and exclusions.

Completion requires paired prompt/report records. Automated tests are unnecessary for this read-only investigation. Manual visual acceptance remains pending for the later implementation.

TEMPEST-END-ATARI-TITLE-ANIMATION-ROM-FRAME-INVESTIGATION

# Tempest C#: ROM-Backed Between-Level Transition Rendering

## Objective

Implement one integrated, ROM-backed candidate replacement for the approximate
between-level transition renderer. Cover the four ROM star-cloud programs, eight
depth slots, deterministic recycling/expiration, approaching-tube depth,
Blaster attachment and spinner movement, shared timing, 16-shape reuse, and
destination-level palette selection.

## Authority and constraints

- Use the investigation in
  `2026-12-25-comprehensive-arcade-transition-rendering-investigation-report.md`
  and verify implementation details against the project-local ROM disassembly.
- Do not repeat the broad investigation, use Internet disassemblies, develop MAME
  tooling, or inspect image/video/frame assets.
- Preserve production gameplay, enemy behavior, collision geometry, firing,
  recording formats, ordinary tube projection/HUD, accepted geometry, and
  terminal Level 99 behavior.
- Keep transition projection isolated from ordinary gameplay projection.
- Extract the ROM point coordinates; do not invent random screen-space stars.
- Translate the 54 ROM `$18` approach updates into the existing fixed-step
  presentation clock while preserving approximately four-second perceived timing.
- Do not commit, push, stage, launch the interactive game, capture screenshots,
  or modify unrelated historical artifacts.
- Start from baseline `cd6add904f85806f5670e85c6a3895d024327581`; preserve
  pre-existing untracked material and any unrelated worktree state.

## Validation

Protect:

- exact ROM cloud counts/data, slot pattern and initial depths;
- seven-unit decrement, propagation, recycling, recycling disable, and expiration;
- deterministic replay and no gameplay RNG consumption;
- 54 logical approach updates, monotonic growth, final alignment, and no ordinary
  projection changes;
- Blaster lane attachment, spinner input, and firing/Zapper restrictions;
- all 16 shapes, repeated geometry, later palette cycles, and Level 99 terminal
  behavior;
- normal progression, recording/playback, and existing presentation options.

Run focused automated tests and a fresh non-incremental Release build. Do not run
the full broad suite, 50-death stress test, or large seed sweeps.

## Manual acceptance boundary

After automated validation, provide verified launch instructions for Level 1->2,
Level 4->5, Level 5->6, representative open and enclosed approaches, and the
Level 16->17 cycle boundary. Do not launch the interactive game. Neal evaluates
star appearance/motion/colors/disappearance, tube growth/perspective,
Blaster scale/alignment/input response, message composition, duration, and
arrival continuity. Manual visual acceptance remains pending.

## Completion

Create a matching concise implementation report under
`AI-Logs/Reports`, stop before Git closeout, and leave the candidate uncommitted
and unstaged.

TEMPEST-END-ROM-BACKED-ARCADE-TRANSITION-RENDERING-IMPLEMENTATION

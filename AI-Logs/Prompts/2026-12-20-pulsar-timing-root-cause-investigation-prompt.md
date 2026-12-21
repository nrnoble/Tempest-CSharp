# Tempest C#: Pulsar Timing Root-Cause Investigation

Date: 2026-12-20

## Task

Perform a focused, read-only investigation of excessive Pulsar pulse frequency
in production gameplay. Determine why Pulsars pulse substantially faster in the
C# implementation than in the original Atari arcade game, identify the
underlying cause if evidence permits, and recommend the smallest justified
correction. Do not implement a correction.

## Required scope and constraints

- The project implements production Levels 1-99.
- Neal reports that Pulsars pulse much too rapidly on higher levels, that
  Levels 65-99 are effectively impossible without invincibility, and that the
  same discrepancy may affect Level 17 onward.
- This is direct manual observation, not a measured arcade timing target.
- Inspect current C# production and test code, durable documentation, and the
  project-local Atari ROM disassembly/reference material.
- Trace Pulsar initialization, cycle progression, safe and destructive phases,
  activation/deactivation, level-dependent configuration, the 60 Hz fixed-step
  clock, and presentation/audio timing.
- Compare representative Levels 17, 33, 49, 65, and 81. Report cycle,
  destructive, and safe durations in milliseconds and frequency in Hz.
- Explain Level 200's 120-update/2,000 ms cycle and 16-update/266.667 ms hazard
  relationship without treating those accepted diagnostic values as automatic
  arcade authority.
- Investigate ROM `pulse_beat`, `pulsing`, update order, bounds, level ranges,
  and the relationship to `state_04`.
- Do not assume the enemy-firing timing correction applies to Pulsars.
- MAME measurement is optional and must remain bounded. Do not create a Test
  Player, modify MAME/MCP, use long interactive gameplay sessions, or perform
  extensive troubleshooting.
- Evaluate incorrect counter conversion, shared timebase, level scaling,
  phase progression, duplicate updates, and misinterpreted ROM data.
- Recommend the smallest centralized correction while preserving identity,
  lifecycle, damage, supply, concurrency, lane movement, Blaster movement,
  enemy admission, audio, and unrelated enemy timing.
- Do not modify production, tests, level data, recordings, ROMs, or MAME MCP.
- Do not launch the interactive game.
- Preserve all pre-existing worktree and index contents.
- Do not stage, commit, or push.
- Create this paired prompt and one corresponding investigation report only.

## Required report

Include:

1. executive conclusion and shared-level scope;
2. current C# source locations, calculations, and representative timing;
3. relevant ROM evidence, counter/update relationships, and uncertainty;
4. MAME evidence and limitations, or a clear statement that none was gathered;
5. smallest justified correction and risks;
6. focused automated validation and existing tests to reuse;
7. manual acceptance criteria for Levels 17, 33, 49, 65, and 81, emphasizing
   normal lane changes at Levels 65+;
8. repository status and confirmation that no production or test files changed.

## Completion criteria

- Understand the production Pulsar timing path.
- Document representative production timing.
- Examine the relevant ROM timing evidence.
- Explain Level 200's relationship to production timing.
- Establish the root cause or tightly bound remaining uncertainty.
- Recommend an evidence-based correction without implementing it.
- Propose deterministic regression coverage and manual acceptance.
- Preserve gameplay and repository contents.
- Stop after producing the report; do not begin implementation.

TEMPEST-END-PULSAR-TIMING-ROOT-CAUSE-INVESTIGATION

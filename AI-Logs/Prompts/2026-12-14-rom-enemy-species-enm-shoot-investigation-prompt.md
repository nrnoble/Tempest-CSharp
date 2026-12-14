# 2026-12-14 ROM Enemy-Species enm_shoot Investigation Prompt

Task class: small read-only investigation.

Scope:
- Trace normal gameplay entry into the ROM `enm_shoot` path.
- Determine participation and eligibility of Flippers, Tankers, and Spikers.
- Establish the shared common-governor behavior and any species-specific exceptions.
- Compare ROM findings narrowly with current C# Tanker, generic Spiker,
  Level 7/9/16 Spiker, and Flipper firing paths.
- Do not implement or modify source, tests, configuration, documentation, or Git state.
- Do not launch the game or broad MAME runtime investigation.
- Create a paired report under `AI-Logs/Reports/`.

Authority and output:
- Use the project-local Atari ROM disassembly first, direct arcade/MAME observations
  for observable behavior second, and C#/Incitti only for comparison.
- Mark unsupported or unresolved conclusions as UNKNOWN, with no
  speculative amplification.
- Return an evidence-based implementation boundary, not implementation constants.

Completion token:

TEMPEST-ROM-ENEMY-SPECIES-FIRING-TRACE-COMPLETE

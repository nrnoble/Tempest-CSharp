# 2026-12-14 Enemy-Firing and Core-Timing Investigation Prompt

Task class: read-only investigation.

Scope:
- Trace C# enemy-firing selection, probability, holdoff, active-shot occupancy,
  projectile creation, and repeat-shot opportunities.
- Reconcile the C# 60-fixed-update model with project-local ROM and existing
  Atari-cadence evidence.
- Compare Tanker and Spiker behavior through the current C# implementation.
- Audit existing automated firing tests for behavior, timing, and realistic-wave
  coverage.
- Do not implement a fix, modify production code or tests, change configuration,
  launch the interactive game, stage, commit, or push.
- Create a paired investigation report under `AI-Logs/Reports/`.

Evidence and reporting requirements:
- Separate ROM-backed facts, arcade/MAME observations, C# implementation facts,
  project translations, hypotheses, and remaining uncertainty.
- State the exact common and species-specific code paths.
- Provide evidence for the Tanker repeat-shot and Spiker rarity/suppression
  findings.
- Quantify timing only where evidence supports the calculation.
- Recommend the smallest evidence-supported subsequent implementation milestone
  and the minimum regression coverage.

Completion token:

TEMPEST-END-ENEMY-FIRING-CORE-TIMING-INVESTIGATION-COMPLETE

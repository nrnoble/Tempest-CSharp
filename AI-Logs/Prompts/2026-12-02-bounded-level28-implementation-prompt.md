# Bounded Level 28 Implementation Prompt

Date: 2026-12-02

## Scope

Implement displayed Level 28 only. Preserve Levels 1-27 as accepted/frozen.
Advance the terminal supported level from Level 27 to Level 28 and leave Level
29+ unsupported. Reuse the accepted Level 12 canonical presentation and
constant-flip Flipper semantics. Use existing actor behavior and shared
configuration seams; do not implement fundamental behavior changes or MAME
debugging.

## Authority

- Starting checkpoint: Levels 1-27 accepted, Level 27 terminal.
- Immediate authority: `AI-Logs/Reports/2026-12-02-level27-final-closeout-report.md`.
- Project strategy: Levels 27-32 reuse accepted enemy fundamentals and
  corresponding Levels 11-16 Flipper patterns. Manual gameplay remains final.
- Presentation: displayed Level 28 reuses canonical first-cycle Level 12.
- Projectiles: effective Levels 21-32 retain 5 host units/update.

## Required artifacts

- `AI-Logs/Prompts/2026-12-02-bounded-level28-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-02-bounded-level28-implementation-report.md`
- `AI-Logs/Process Audits/2026-12-02-level28-implementation-process-audit.md`

Do not stage, commit, or push. Manual acceptance remains pending.

TEMPEST-END-BOUNDED-LEVEL28-IMPLEMENTATION-COMPLETE

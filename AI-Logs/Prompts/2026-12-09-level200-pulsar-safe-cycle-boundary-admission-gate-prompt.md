# Level 200 Pulsar Safe-Cycle-Boundary Admission Gate Prompt

Date: 2026-12-09

Task class: tiny Level-200-only gameplay-safety/admission change.

Neal requires a new Level 200 Pulsar to enter/materialize only on the destructive-pulse to safe-cycle transition. A ready identity or Egg must wait through the destructive interval and every other safe-cycle update. MaximumPulsars remains 3, Egg and ledger identity state must be preserved, and existing active Pulsars remain unaffected.

Scope:
- Change only Level 200 diagnostic Pulsar admission.
- Do not modify production Levels 1-99 or Level 17.
- Do not add invulnerability, lane exclusions, or a second timing clock.
- Preserve 72/16 timing, rendering, audio, identity, death/reconstruction, Super Zapper, completion, and recording behavior.
- The first Pulsar must join the initial safe cycle and receive its complete safe interval.
- Post-death obligations must follow the same boundary.

Implementation boundary:
- Gate the earliest live tube transition in ordinary Egg hatching.
- Leave ready Eggs and unresolved ledger identities untouched while waiting.
- Use the existing shared Level 200 pulse cycle state.
- Admit only according to existing hatch and maximum-concurrency rules.
- Capacity removal during a boundary update is not to be assumed to precede the admission gate; absent a prior removal, the obligation waits to the next boundary.

Required validation:
- deterministic mid-safe pre-fix reproduction;
- exact boundary, hazard, final-safe-update, capacity, multiple-ready, first-Pulsar, and death/re-entry tests;
- identity conservation and completion accounting;
- Level 200 focused suite;
- recording/playback regression;
- bounded runtime observation;
- Level 17 regression;
- frozen Levels 1-99 selection;
- full solution suite;
- fresh non-incremental Release build;
- git diff check.

Required records:
- `AI-Logs/Prompts/2026-12-09-level200-pulsar-safe-cycle-boundary-admission-gate-prompt.md`
- `AI-Logs/Reports/2026-12-09-level200-pulsar-safe-cycle-boundary-admission-gate-report.md`

Git scope: no staging, commit, or push.

Manual acceptance remains PENDING. After automated validation, Neal should run:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

TEMPEST-END-LEVEL200-PULSAR-SAFE-CYCLE-BOUNDARY-ADMISSION-GATE-COMPLETE

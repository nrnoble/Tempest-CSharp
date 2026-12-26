# Tempest C# - All 16 Tube Exit Perspective Investigation

## Objective

Perform a read-only investigation of the Blaster's tube-exit perspective
across all 16 unique Tempest tube shapes represented by Levels 1-16.

Compare:

1. original Atari Tempest behavior established by the local ROM disassembly
   and bounded MAME measurements;
2. the current active Tempest C# implementation;
3. the mathematical and geometric relationships responsible for exit
   presentation.

Determine whether other tube exits have discrepancies beyond the exit Neal
has observed and identify evidence-based improvements. Do not implement
corrections.

## Scope and constraints

- Inspect open and closed shapes, Blaster position/orientation, tube geometry,
  depth/interpolation, projection/scaling, focal behavior, rim relationship,
  shape-specific handling, and the outgoing-to-incoming transition.
- Use project-local Atari evidence first. Do not search the Internet for a
  disassembly or inspect raw ROM files unless bounded verification is
  genuinely necessary.
- Use existing MAME capabilities only for bounded nonvisual measurements where
  practical. Do not develop MCP infrastructure or perform substantial MAME
  troubleshooting. Do not claim static ROM analysis establishes exact MAME
  appearance.
- Do not inspect, enumerate, generate, or compare screenshots, videos,
  contact sheets, or other images.
- Inspect all 16 exits individually and use only these disposition labels:
  `SUPPORTED MATCH`, `SUPPORTED DISCREPANCY`, `POSSIBLE DISCREPANCY`, or
  `UNDETERMINED`.
- Preserve accepted presentation decisions, the 16-shape reuse model, and
  frozen gameplay behavior. Do not recommend per-level constants unless
  evidence proves they are required.
- Investigation only: no production/test edits, commits, pushes, or unrelated
  cleanup.

## Deliverable

Create a technically substantive paired report under `AI-Logs/Reports/`.
The report must contain:

- executive summary and the number of supported discrepancies;
- ROM/MAME behavior with evidence boundaries;
- C# architecture and responsible source locations;
- one compact assessment for every Level 1-16 shape;
- shared versus shape-specific root-cause analysis;
- prioritized implementation recommendations;
- exact future manual verification requirements;
- materially relevant unresolved questions.

Completion criteria:

1. all 16 exits are assessed;
2. relevant ROM/MAME and C# calculations are traced;
3. demonstrated discrepancies are separated from hypotheses;
4. shared versus shape-specific causes are evaluated;
5. no production code, test code, configuration, or durable behavior document
   is modified;
6. no commit or push occurs.

Stop after the investigation and report findings for Neal's review.

TEMPEST-END-ALL-SIXTEEN-TUBE-EXIT-PERSPECTIVE-INVESTIGATION

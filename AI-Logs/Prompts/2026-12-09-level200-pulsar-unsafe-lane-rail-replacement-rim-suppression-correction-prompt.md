# Level 200 Pulsar Unsafe-Lane Rail Replacement and Rim-Suppression Correction

Task class: SMALL Level-200-only rendering regression correction.

Scope:
- Correct the actual Level 200 tube primitive resolution for settled destructive Pulsar lanes.
- Resolve each longitudinal boundary and outer rim segment before ordinary tube primitives are submitted.
- Replace eligible longitudinal boundaries with solid white and suppress only their outer rim connectors.
- Keep mid-flip Pulsars and all unrelated lanes ordinary.
- Remove the Level 200 dependency on `DrawPulsingLaneBoundaries`; preserve production Levels 1-99.
- Add headless resolved-primitive tests, a pre-fix reproduction, runtime smoke, playback coverage, and focused regressions.
- Preserve timing, deformation, audio, glyph, collision, recording schema, and playback behavior.
- Do not restore white/green alternation, launch interactive Tempest/MAME, stage, commit, or push.

Authority:
- Neal's manual result overrides prior automated evidence: no visible unsafe-lane change occurred.
- The supplied MAME Level 17 destructive-pulse frame establishes two white full-depth boundaries and suppression of the affected outer rim connector.
- The attached frame is `lvl17-frame_1409.png`; unrelated protected visual assets are out of scope.

Required records:
- Prompt: `AI-Logs/Prompts/2026-12-09-level200-pulsar-unsafe-lane-rail-replacement-rim-suppression-correction-prompt.md`
- Report: `AI-Logs/Reports/2026-12-09-level200-pulsar-unsafe-lane-rail-replacement-rim-suppression-correction-report.md`

Validation:
- focused primitive, adjacency, rim identity, restoration, and mid-flip tests;
- deformation/timing preservation;
- Level 200 runtime smoke;
- recording and playback regression;
- production Levels 1-99 selection;
- full solution suite;
- fresh non-incremental Release build;
- `git diff --check`.

Manual acceptance remains pending. The task has exactly one completion token:

TEMPEST-END-LEVEL200-PULSAR-UNSAFE-LANE-RAIL-REPLACEMENT-RIM-SUPPRESSION-CORRECTION-COMPLETE

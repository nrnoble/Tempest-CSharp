# Level 20 Spiker Movement-Envelope Investigation Under Frozen Levels 1-19

Date: 2026-11-29

Task: Perform a bounded read-only investigation of Level 20 Spiker movement-envelope behavior under the hardened authority/freshness/regression rules. Do not implement a correction.

Objective: determine which Level 20 ROM inputs and existing shared Spiker semantics should produce the correct Level 20 climb, maximum-height, reversal/retreat, Spike-growth, and repeated lifecycle behavior without changing any accepted behavior in Levels 1-19.

Scope:
- Accepted foundation: Levels 1-19 frozen compatibility zone.
- Level 20: candidate investigation scope.
- Levels 21+: unsupported and untouched.
- No commit or push is authorized.
- Manual gameplay acceptance is not authorized.
- Protected recordings, TEMP material, UserData, Videos, ROM/reference material, and personal scratchpads are not to be modified or inspected without explicit authorization.

Authority and checkpoint requirements:
- Read `.github/copilot-instructions.md`, `TEMPEST-BEHAVIOR-SPEC.md`, and `TEMPEST-DEVELOPMENT-NOTES.md`.
- Start from the `CURRENT PROJECT CHECKPOINT`.
- Treat Level 20 as unresolved for maximum-height/retreat only.
- Preserve Level 20 `$D0`, cracked `1.5`, and host `1.5f`; preserve ordinary destroyability and projectile lead.
- Preserve the rollback of the broad generic maximum-height lifecycle.
- Preserve the exact Levels 1-16 recording result.

Authority/freshness reports:
- CURRENT: `2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`
- CURRENT/SUPERSEDED evidence: `2026-11-28-level20-generic-spiker-correction-report.md`
- CURRENT: `2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`
- HISTORICAL ONLY: `2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`
- REJECTED: `2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`

Required investigations:
1. Establish fundamental shared Spiker actions.
2. Inventory every Level 20-specific active ROM input.
3. Compare accepted earlier Spiker levels 4-16 as controls.
4. Use Level 15 as control, not template.
5. Reassess `$20`, `$F0`, `$F1`, and `$F2` semantically.
6. Explain the rejected candidate's first Level 4 regression.
7. Trace restored `Spiker.cs` and the Level 20-only divergence seam.
8. Determine whether existing configuration is sufficient or a new reusable strategy is required.
9. Separate starting Spike `$E0`, speed, firing, pending supply, lane selection, and terminal conversion.
10. Inventory immutable accepted-contract tests and the `lvl1-16.json` early recording gate.
11. Design future tests and a narrow implementation recommendation without changing earlier levels.

Read-only completion requirements:
- No production, test, recording, durable-document, or protected-material changes.
- AI-Logs prompt/report artifacts are required and are the only repository files added.
- No staging, commit, or push.
- Levels 21+ remain unsupported.
- Stop with `FROZEN-LEVEL COMPATIBILITY CONFLICT` if an otherwise-correct implementation necessarily changes Levels 1-19.

Required report sections:
Executive summary; prompt preflight; starting Git state; checkpoint; authority/freshness; supersession; frozen scope; MAME target; active-input inventory; Levels 4-16 matrix; Level 15 control; ROM boundary reassessment; rejected regression; restored C# behavior; fundamental versus configured behavior; Level 20 seam; strategy determination; `$E0` interaction; speed/firing/pending independence; representation; test and recording inventory; candidate test design; frozen protection; implementation recommendation; evidence classifications; historical freshness; unresolved issues; exact readiness result; blockers; resources; calculations; and change/stage/commit results.

TEMPEST-END-LEVEL20-SPIKER-ENVELOPE-FROZEN-CONTROLS-INVESTIGATION-COMPLETE

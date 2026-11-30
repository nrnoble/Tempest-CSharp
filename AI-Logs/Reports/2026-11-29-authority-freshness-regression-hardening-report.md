# Authority, Freshness, and Regression-Prevention Hardening

Date: 2026-11-29

Status: PASS - documentation/process hardening completed; no production or test
source changed

## 1. Executive summary

Added durable rules separating arcade/ROM behavior from C# architecture,
freezing accepted earlier-level behavior, constraining historical AI-Log
authority, and strengthening prompt, test, recording, and shared-code safety.
The current Level 20 rollback checkpoint is recorded without claiming
Level 20 maximum-height acceptance.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- Existing tracked and untracked Level 20 candidate work was present.
- Protected TEMP, recordings, UserData, Videos, ROM/reference material, and
  private scratchpad material were preserved.

## 3. Motivation/recent regression

The 2026-11-28 broad Spiker maximum-height/lifecycle candidate altered
earlier-level behavior, reached the wrong recording result, and was rejected
and rolled back. The rollback restored exact Levels 1-16 playback while
preserving the narrower `$D0` / `1.5f` Level 20 correction.

## 4. Fundamental project objective

The three durable documents now state that the objective is meaningful
observable arcade gameplay and presentation fidelity to Neal's accepted
standard, not imitation of 6502 internal structure.

## 5. ROM semantic authority clarification

The instructions distinguish ROM-backed behavior and semantics from required
C# architecture. ROM evidence may establish eligibility, movement, thresholds,
state transitions, firing, palette, projection, or completion; C# need not
copy hardware organization or storage layout.

## 6. Modern C# architecture clarification

The authority files favor typed configuration, semantic properties, explicit
states, reusable strategies/helpers, maintainable collections, and behavior
tests over literal 6502 transliteration.

## 7. Behavior-versus-storage rule

ROM tables are evidence, not C# schemas. Before translation, active and dormant
entries, consumers, semantic fields, and behavior eligibility must be traced.

## 8. Eligibility-before-parameters strengthening

The notes explicitly establish eligibility before parameter use and identify
inactive/zero parameters as dormant evidence. The Level 17-19 to Level 20
Spiker-speed mistake is retained as a warning rather than historical revision.

## 9. Shared fundamentals versus level-specific configuration

The documents distinguish shared species identity/actions from level-selected
quantities, speeds, firing, timing, routes, movement envelopes, and boundaries.
This prevents shared actor code from being mistaken for globally identical
effective behavior.

## 10. ROM reuse versus effective behavior

Reusable ROM routines do not prove identical effective behavior. Future work
must identify all routine inputs and accepted levels, predict effective output,
and stop on frozen-level compatibility conflicts.

## 11. Accepted-behavior compatibility firewall

The repository instructions, notes, and behavior spec now freeze manually
accepted Levels 1 through N-1 for a Level N task unless an earlier behavior is
explicitly reopened. Proposed shared changes must preserve observable and
deterministic behavior in the frozen zone.

## 12. ROM conflict handling

New ROM evidence may identify a possible earlier defect, but it does not grant
permission to rewrite manually accepted earlier C# behavior during a later
level milestone. The discrepancy must be reported, preserved, and separately
authorized if reopening is needed.

## 13. Authority hierarchy

The instructions and development notes reconcile current task authorization,
current source/worktree, current instructions, durable behavior/specification
documents, latest closeouts, later corrective reports, historical AI-Logs,
secondary references, and existing C# behavior. Directly accepted arcade
observation remains strongest for arcade behavior, with ROM/disassembly second
for establishing otherwise unknown behavior.

## 14. Historical AI-Logs policy

AI-Logs are provenance, not automatic authority. Reuse requires milestone,
artifact disposition, later-correction review, source/spec review, and explicit
classification.

## 15. Rejected candidate rule

Rejected reports remain evidence of failed approaches, but rejected constants,
lifecycles, policies, tests, token conventions, and assumptions cannot become
future authority.

## 16. Supersedes metadata convention

Repository instructions now define prospective corrective-report metadata:
specific superseded findings, and findings that remain valid. Historical reports
were not retroactively rewritten.

## 17. Current project checkpoint

The development notes now start with a short maintained checkpoint: Levels
1-19 accepted; Level 20 candidate; corrected eligibility and `$D0` / `1.5f`;
destroyability corrected; maximum-height/retreat unresolved; broad lifecycle
rolled back; Levels 1-16 recording restored; Level 20 acceptance pending;
Level 21+ unsupported; canonical token prefix `TEMPEST-END-`.

## 18. Accepted-contract test concept

Accepted-contract tests protecting manually accepted earlier behavior are
frozen by default. ROM-mechanics tests may evolve with evidence, while
candidate tests may evolve within unaccepted milestone scope.

## 19. ROM-mechanics/candidate test distinction

The instructions distinguish mechanics evidence from authorization for
production behavior. Passing mechanics or candidate tests does not itself
reopen accepted earlier behavior.

## 20. Test-rewrite safety rule

Earlier-level test failures are evidence of possible regression. Tests must
not be rewritten to fit implementation until independent evidence and explicit
scope authorization establish that the behavior contract is stale.

## 21. Early regression gates

Shared changes now require focused tests, earlier-level probes, and appropriate
accepted recording gates before broad implementation/full-suite work.

## 22. Recording authority

Recordings are independent deterministic oracles for exercised behavior.
An accepted earlier-level recording change during later-level work is a
STOP condition unless explicitly authorized.

## 23. Fundamental-cause regression rule

Corrections must address the first unsafe assumption or mechanism while
preserving frozen behavior and adding mechanism coverage. Generic defects do
not imply generic constants or behavior across all levels.

## 24. Contradiction-is-signal rule

ROM, implementation, manual behavior, tests, and recordings are compared as
independent evidence. Contradictions trigger classification and investigation;
they do not trigger silent test or code cleanup.

## 25. Prompt mechanical preflight

The instructions add substantial-prompt preflight covering standalone tokens,
milestone and scope boundaries, manual acceptance, commit/push authorization,
frozen levels, AI-Log paths, and appended-context conflicts.

## 26. Scratchpad/context protection

The repository instructions now explicitly ignore personal scratchpads and
equivalent editor selections unless the current user task authorizes them.
The existing `TEMP/myNotes.md` rule remains strengthened and cross-linked.

## 27. Freshness preflight

The development notes require starting-state, instruction, checkpoint, behavior
spec, closeout, corrective-report, source, frozen-level, and authority
preflight before substantial implementation.

## 28. Shared-code blast-radius preflight

Before shared actor/lifecycle changes, supported-level consumers,
accepted-contract tests, recordings, level-specific inputs, and frozen-level
effective behavior must be identified. Effective frozen-level change is a
STOP condition.

## 29. Level N frozen-zone rule

The durable documents consistently define Level N candidate scope, Levels
1 through N-1 frozen compatibility, and Level N+1+ unsupported unless
explicitly included.

## 30. Validation philosophy

The documents retain separate roles for automated tests, ROM analysis,
recordings, and Neal's manual gameplay. None substitutes for the others.

## 31. Modern C# maintainability guidance

Modern C# abstractions are preferred when behavior remains equivalent:
semantic configuration, typed values, explicit state, strategies, helpers,
meaningful names, centralized validation, and maintainable collections.

## 32. Files changed

- `.github/copilot-instructions.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `AI-Logs/Prompts/2026-11-29-authority-freshness-regression-hardening-prompt.md`
- `AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

## 33. Consistency review result

The three authority surfaces contain reconciled behavioral fidelity, ROM
semantics, frozen-level, AI-Log, test, recording, prompt, and scratchpad rules.
No rule claims Level 20 maximum-height acceptance or Level 21 implementation.

## 34. git diff --check

PASS - no whitespace errors.

## 35. Production source changed

No.

## 36. Tests changed

No.

## 37. Project configuration changed

No.

## 38. Recordings changed

No.

## 39. Stage/commit/push

None.

## 40. Current Level 20 acceptance status

Level 20 remains candidate-only. Eligibility and positive `$D0` / `1.5f`
movement/destroyability are retained from the rollback; maximum-height/retreat
behavior remains unresolved and manual acceptance remains pending.

## 41. Recommended next step

Neal should review the three durable-document changes and the prompt/report
pair. After approval, a later explicitly authorized milestone may resume
narrow Level 20 maximum-height work from the rolled-back candidate, and may
only proceed if it preserves frozen Levels 1-19 and exact recording behavior.

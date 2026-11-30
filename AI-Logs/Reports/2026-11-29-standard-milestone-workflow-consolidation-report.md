# Standard Milestone Workflow Consolidation

Date: 2026-11-29

Status: **PASS - documentation/process consolidation completed; no production or test
behavior changed**

## Executive summary

Consolidated stable recurring milestone-process requirements into a new
`Standard milestone workflow` section in `.github/copilot-instructions.md`.
The section references existing authority, frozen-level, composition,
recording, AI-Log, Git, and manual-acceptance rules rather than restating
their full detail.

No production source, test source, recording/profile, or campaign checkpoint
was changed.

## Starting state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Tracking: `origin/master`
- Pre-existing tracked and untracked work remained present.
- Protected TEMP, UserData, Videos, ROM/reference material, and private
  scratchpad material were not modified.

## Authority and scope

The task authorized documentation/process consolidation only. It preserved:

- Accepted production Levels 1-19.
- Level 19 terminal status.
- Level 20 unsupported/unimplemented pending future reconstruction.
- Levels 21+ unsupported.
- No production behavior or test behavior change.
- No recording/profile modification.
- No staging, commit, or push.

The required instruction, behavior, development, and four process-authority
reports were inspected before editing.

## Workflow consolidation

The new section establishes concise defaults for:

- substantial-prompt preflight and milestone classification;
- read-only investigation, candidate implementation, correction, rollback,
  and final-closeout task classes;
- future production-level ROM/configuration investigation;
- Level N implementation and frozen Levels 1-(N-1) boundaries;
- canonical repeated-shape effective-output reuse;
- the explicit-new-behavior rule;
- candidate-to-manual-acceptance lifecycle;
- focused, contract, profile, recording, regression, suite, build, and diff
  validation;
- campaign-profile and accepted-good versus negative-fixture semantics;
- fundamental behavioral-contract coverage;
- standard investigation and implementation report minima;
- paired AI prompt/report naming;
- opt-in visual analysis;
- existing Git/worktree-safety reuse;
- SDK/toolchain discipline;
- future-prompt size discipline.

The composition policy in section 10 remains the singular detailed
Enemy Composition Verification authority. The completion-token policy remains
singular in section 9. Frozen-level, authority/freshness, recording, manual
acceptance, Git safety, and AI-Log rules remain in their existing specific
sections and are referenced by the standard workflow.

## Files changed

- `.github/copilot-instructions.md` - added the consolidated Standard milestone
  workflow section.
- `AI-Logs/Prompts/2026-11-29-standard-milestone-workflow-consolidation-prompt.md`
  - substantive task prompt preserved.
- `AI-Logs/Reports/2026-11-29-standard-milestone-workflow-consolidation-report.md`
  - this historical report.

No supporting edit was made to
`TEMPEST-DEVELOPMENT-NOTES.md` or `TEMPEST-BEHAVIOR-SPEC.md`.

## Duplication and size assessment

The existing detailed sections remain authoritative and the workflow section
uses conceptual cross-references instead of copying composition, Git, evidence,
AI-Log, or validation checklists. Final textual duplicate/conflict searches
remain to be completed.

## Validation

PASS:

- `git diff --check`
- post-edit complete reread of `.github/copilot-instructions.md`
- targeted searches for the completion-token term, composition-policy scope,
  repeated-shape policy, current-level boundary, and rejected Level 20 semantics
- paired prompt/report artifact existence
- no production source, test source, recording/profile, or campaign checkpoint
  modification

No gameplay build, test suite, or interactive game launch is appropriate for
this documentation-only task.

## Git and repository disposition

- No staging.
- No commit.
- No push.
- Production, tests, and recordings remain unchanged.
- Pre-existing work remains preserved.

## Manual acceptance

No gameplay manual acceptance is required for this process/documentation task.

## Remaining next step

Neal should review the concise workflow section and duplicate/conflict
assessment. No gameplay launch, staging, commit, or push is required or
authorized for this milestone.

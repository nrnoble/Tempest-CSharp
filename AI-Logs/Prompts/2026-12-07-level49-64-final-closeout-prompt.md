# Tempest Levels 49-64 Final Closeout

## Objective and authority

Complete the final production closeout for the manually accepted Levels 49-64
milestone: update durable behavior/current-checkpoint documentation, perform
fresh validation, selectively stage and review only milestone files, create
one production commit, push `master` to `origin/master`, and independently
verify GitHub's remote state. Do not implement gameplay changes, investigate
ROM/MAME behavior, tune presentation, or begin Level 65.

Neal has manually tested all 16 levels and reports no new bugs or regressions;
the cycle-four colors match perfectly. Treat this as final gameplay acceptance.
Detailed level-by-level MAME comparisons have not been performed. Record that
as **DEFERRED NON-BLOCKING FIDELITY FINE-TUNING**, not as a bug, regression,
blocker, or per-level arcade verification.

Use the completed Levels 49-64 ROM investigation as the configuration authority.
Preserve its ROM-backed supplies/parameters, `$D0 -> 1.5f` PROJECT TRANSLATION,
accepted Spiker policies, and partially verified composition qualification.
Preserve accepted Levels 1-48 and the existing typed cargo/identity safeguards.
Levels 49-64 reuse the full 16-shape/Flipper cycle. Colors are Neal-supplied
screenshot evidence / PROJECT TRANSLATION, not ROM-backed palette evidence.

## Required closeout

Update `TEMPEST-BEHAVIOR-SPEC.md`, `TEMPEST-DEVELOPMENT-NOTES.md`,
`.github/copilot-instructions.md`, and `AI-Logs/Copilot.txt` to make Levels
1-64 accepted production, Level 64 terminal, and Level 65+ unsupported.
Keep historical reports unchanged. Create this prompt and its paired report
under `AI-Logs/Prompts/` and `AI-Logs/Reports/`.

Run fresh focused Level 49-64, repeated-shape/Flipper, Levels 44-48,
Level 43, progression/direct-start, policy/configuration, composition/identity/
cargo, and frozen-level tests; run the protected campaign-profile/playback/
headless gates and complete solution suite; perform a fresh non-incremental
Release build and `git diff --check`. Never launch interactive Tempest.

Stage only demonstrable Levels 49-64 milestone source/tests, necessary frozen
boundary test updates, durable documentation, `AI-Logs/Copilot.txt`, the
Levels 49-64 investigation/implementation prompt-report pairs, and this
closeout pair. Leave `.gitignore`, `.cursor/`, workspace-normalization records,
`TestResults/`, ROM/reference assets, TEMP/private material, screenshots, and
recordings untouched and unstaged.

Neal explicitly authorizes one coherent production commit and a normal push
of `master` to `origin/master`; do not amend, force-push, or rewrite history.
Use independent GitHub verification for the pushed SHA and milestone files.
If the report cannot include its own resulting production SHA/remote
verification before that commit, use only the narrowly scoped report-sync
follow-up permitted by project policy.

Stop before commit/push if required validation fails or is incomplete, a real
production defect is found, the milestone cannot be safely separated, or
staged files contain unexplained material. Do not fix defects within closeout.
Report Level 65 as not started.

TEMPEST-END-LEVEL49-64-FINAL-CLOSEOUT-COMPLETE

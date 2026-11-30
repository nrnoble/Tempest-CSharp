# 2026-11-29 New-Level Enemy-Composition Verification Policy

Perform a small documentation/process maintenance milestone only.

Add a permanent requirement that every future new-level ROM/configuration
investigation independently verifies enemy composition before implementation.
The rule must cover ROM consumer semantics, not only raw min/max parameters,
and must preserve all existing eligibility, authority, frozen-level, and
manual-acceptance rules.

Scope constraints:

- Documentation/process only.
- Do not change production source.
- Do not change tests.
- Do not change recordings or campaign profiles.
- Do not alter the Level 20 candidate.
- Do not implement Level 21+.
- Do not stage, commit, or push.

Required current authorities:

- `.github/copilot-instructions.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`
- `AI-Logs/Reports/2026-11-29-level20-enemy-composition-rom-audit-report.md`
- `AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-creation-path-investigation-report.md`
- `AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-selection-correction-report.md`

Required durable changes:

- Add the recurring policy to `.github/copilot-instructions.md`.
- Add a concise corresponding rule to `TEMPEST-DEVELOPMENT-NOTES.md`.
- Add only the behavioral/evidence principle to `TEMPEST-BEHAVIOR-SPEC.md`.
- Preserve modern C# translation, independent neighboring-level verification,
  fixed/variable composition, RNG, confidence, blocking/non-blocking,
  implementation handoff, test-plan, and identity-source requirements.
- Use the Level 20 ordinary-Flipper finding as a motivating example, not a
  Level 20-specific rule.

Required validation:

- `git diff --check`
- targeted textual consistency searches
- reread changed durable documents
- no production/test/recording/profile changes

Required AI artifacts:

- `AI-Logs/Prompts/2026-11-29-new-level-enemy-composition-verification-policy-prompt.md`
- `AI-Logs/Reports/2026-11-29-new-level-enemy-composition-verification-policy-report.md`

Completion criteria include consistent no-fixed-composition and
partial-verification behavior, retained ROM authority, frozen Level 1-19
and candidate Level 20 state, and unsupported Level 21+ state.

TEMPEST-END-NEW-LEVEL-ENEMY-COMPOSITION-VERIFICATION-POLICY-COMPLETE

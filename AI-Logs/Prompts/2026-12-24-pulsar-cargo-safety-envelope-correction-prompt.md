# Tempest C#: Pulsar Cargo Safety-Envelope Correction

## Task

Implement the approved correction from the seed 224, Level 88 avoidable-death
investigation.

Correct the adaptive Test Player's prediction of potentially dangerous Pulsar
cargo when a Tanker's release capacity can increase before production
materializes its cargo. Use a separate potential-latent-cargo safety envelope
while preserving the existing exact current-capacity `CargoReleaseLanes`.

## Authority and scope

- Base the implementation on
  `AI-Logs/Reports/2026-12-24-seed-224-level-88-avoidable-death-investigation-report.md`.
- Use the current active source, including existing uncommitted work.
- Preserve production cargo admission, enemy behavior, collision handling, RNG,
  offensive target priorities, Super Zapper policy, and general controller
  architecture.
- Do not invent cargo or placement rules.
- Populate potential release lanes only from actual latent Tanker cargo and
  production release geometry.
- Consult the potential envelope only for relevant shot-driven release
  opportunities during destructive Pulsar phases.
- Reuse ordinary survival movement, maneuver cancellation, and Fire
  preservation.

## Required coverage

1. Keep exact current-capacity release lanes separate from the potential safety
   envelope.
2. Cover a full-capacity case where one unrelated removal expands production
   cargo capacity from one to two.
3. Cover the Level 88-shaped case: Pulsar-cargo Tanker in Lane 3, fatal lane 4,
   existing Spiker maneuver, and ordinary safe movement with Fire preservation.
4. Cover safe pulse/no-imminent-release conditions and aggressive safe Tanker
   offense.
5. Run focused cargo, survival, Pulsar, maneuver, Fire, proactive-escape, and
   last-resort regressions.
6. Run seed 224 naturally from Level 1 and a small previously successful seed
   sample.
7. Run a fresh Release build and `git diff --check`.
8. Do not run broad solution tests.

## Repository protection

Preserve unrelated tracked and untracked work. Do not reset, clean, stash,
delete unrelated material, stage, commit, or push. Do not launch the interactive
game.

## Reporting and completion

Create a paired implementation report with changed files, root cause, design,
validation, seed results, limitations, and:

`MANUAL ACCEPTANCE: PENDING.`

Provide a verified visible Test Player command for Neal's manual verification.
Stop before Git closeout.

TEMPEST-END-PULSAR-CARGO-SAFETY-ENVELOPE-CORRECTION

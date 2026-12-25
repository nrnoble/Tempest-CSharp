# Tempest C#: Pulsar Cargo Safety-Envelope Final Closeout

## Objective

Complete the durable-documentation, selective staging, Git commit, push, and
post-push verification for the manually accepted Pulsar cargo safety-envelope
correction. This is a closeout only: do not implement controller changes,
repeat the 50-death stress test, launch the interactive game, investigate the
seed 93 historical exact-lane assertion, or reopen gameplay development.

## Manual acceptance

**MANUAL ACCEPTANCE: PASSED.** Neal reviewed the corrected seed 224, Level 88
encounter. The Blaster survived, the Tanker was destroyed, the released
Pulsars were destroyed immediately, and the controller behaved offensively
rather than merely retreating. Defensive systems protect aggressive offense;
they do not replace it. This acceptance does not claim that every seed or
controller scenario was manually tested.

## Evidence and validated scope

Use the paired investigation and correction reports:

- `AI-Logs/Reports/2026-12-24-seed-224-level-88-avoidable-death-investigation-report.md`
- `AI-Logs/Reports/2026-12-24-pulsar-cargo-safety-envelope-correction-report.md`

The controller keeps exact `CargoReleaseLanes` separate from the potential
`PotentialCargoReleaseLanes` defensive envelope. Potential-only lanes apply
only to relevant imminent release/destructive-pulse conditions through
ordinary survivability movement, maneuver cancellation, and Fire-preservation
behavior. No production cargo admission, collision, or gameplay behavior
changed.

Historical automated validation already passed 50 focused controller tests,
8 Pulsar cargo lifecycle tests, seed 224 and seeds 1/85/93 through terminal
Level 99 with zero deaths and exceptions, a fresh Release build, and
`git diff --check`. Do not claim those commands were rerun unless they are.
Do not repeat the campaign sample.

## Closeout requirements

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` concisely,
preserving correct evidence classifications and recording the accepted seed
93 assertion as non-blocking. Preserve the investigation/correction AI
prompt/report pairs without rewriting them. Create a concise closeout report.

Inspect and preserve unrelated tracked/untracked work. Stage only the accepted
controller correction, its focused tests, durable documentation, and selected
milestone AI records using explicit file paths and selective patch staging.
Do not stage production gameplay changes or unrelated diagnostic data. If
selective staging cannot safely isolate the milestone, stop and report the
blocker.

Before commit, inspect the exact staged file list and diff, run
`git diff --cached --check`, and confirm the staged code matches the accepted
candidate. Commit once with a descriptive message and push normally to the
established upstream; do not force-push, rebase, merge, or amend. If the remote
has diverged or rejects the push, stop.

After push verify the full hash and subject, branch/upstream, exact push
result, remote-tracking inclusion, committed file list, staged/worktree state,
and intentionally remaining unrelated changes. Report `PARTIAL` or `BLOCKED`
if any required Git action or verification is unavailable.

Do not stage unrelated AI logs. Do not modify controller functionality.

TEMPEST-END-PULSAR-CARGO-SAFETY-ENVELOPE-FINAL-CLOSEOUT

# Level 28 Maximum Fuseballs Correction

Correct only Level 28's accepted maximum simultaneous Fuseballs from 3 to 1.
Neal manually verified the value against MAME and manually tested the C#
candidate. Keep `MinimumFuseballs = 1`; change only the authoritative Level 28
maximum and directly dependent test expectations/coverage. Do not investigate
ROM tables, selectors in ROM, MAME state, or any other enemy parameter.

Read `AI-Logs/Reports/2026-12-02-bounded-level28-implementation-report.md`
and current Level 28 production source/tests first. Preserve Level 28's
Level-12 Flipper and presentation reuse, Level 27-to-28 progression, terminal
Level 28/unsupported Level 29 boundary, shared projectile translation, global
invincibility, and all other enemy fundamentals/configuration.

Run the specified Level 28, wave/composition, adjacent progression/boundary,
Fuseball regression, frozen Levels 1-27, Levels 1-16 campaign/profile,
Level-17-origin recording, full-solution, fresh non-incremental Release, and
`git diff --check` validations. Never regenerate protected recordings or
profiles; do not launch the game or MAME. Stop if a failure is unrelated to
the corrected maximum. Do not stage, commit, or push.

Record a concise paired report and process audit. Include the prior candidate
maximum (3), corrected accepted maximum (1), changed source/test files,
validation outcomes, unchanged protected recording/profile status, Release
and diff-check results, bounded-scope audit, and manual acceptance disposition.
Manual acceptance of value 1 is already satisfied by Neal; do not ask for a
repeat test. Nothing else should change.

TEMPEST-END-LEVEL28-FUSEBALL-MAXIMUM-CORRECTION-COMPLETE

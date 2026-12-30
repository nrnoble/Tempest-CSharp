TEMPEST C# — SPIKER PROJECTILE AND LANE REENTRY
FINAL CLOSEOUT

MANDATORY PREFLIGHT

Read the entire user-provided task before using tools,
opening files, running commands, or taking repository actions.

Before any project action, locate exactly one complete
standalone completion token beginning with TEMPEST-END-
near the end of the user-provided task.

The token must contain only uppercase ASCII letters,
digits, and hyphens after that prefix.

Automatically appended VS Code context, reminders,
tagged-file information, or attachment metadata after
the user's token must not invalidate it.

This check detects incomplete or truncated user tasks,
not automatically appended agent context.

If exactly one valid standalone completion token cannot
be found, STOP before any project or repository action
and explain why.

1. PROJECT

Writable C# repository:

C:\Users\nrnob\source\repos\Tempest

Verify the repository location, branch, HEAD,
worktree state, and upstream remote.

Read and follow:

.github/copilot-instructions.md

This is a C# closeout task.

Do not modify the separate Tempest-CPP repository.

Preserve all unrelated tracked and untracked material.

2. ACCEPTED IMPLEMENTATION

Implementation report:

AI-Logs/Reports/2026-12-30-CSHARP-Spiker-Projectile-Reentry-Correction.md

Implementation prompt:

AI-Logs/Prompts/2026-12-30-CSHARP-Spiker-Projectile-Reentry-Correction.md

The implementation corrected two demonstrated defects.

A. Spiker projectile relative speed

The previous shared projectile speed could be
slower than or equal to the firing Spiker.

The accepted correction preserves an already-faster
projectile rate.

Otherwise, it uses the firing Spiker's speed plus
one host unit per update.

This is a PROJECT TRANSLATION, not a measured
arcade projectile-speed value.

B. Spiker lane reentry

Affected lower-level Spikers previously retained
their existing lane after returning to the bottom.

The correction performs a fresh random lane
selection on eligible reentry.

The same lane remains a valid random outcome.

Existing higher-level lane-cycle behavior remains
unchanged.

3. MANUAL ACCEPTANCE

Neal has explicitly accepted this milestone.

His statement:

"I am going to pass this. The core problem has
been resolved. Now all spiker shots travel faster
than the spiker."

Record manual acceptance of the correction.

The lane-reentry correction passed automated
validation and is included in Neal's overall
milestone acceptance.

Do not claim Neal independently verified every
lane-reentry scenario through manual gameplay.

No additional implementation changes are requested.

4. ACCEPTED KNOWN LIMITATION

Neal continues to observe a rare projectile that
appears near the bottom of a lane without a
visibly firing Spiker or other enemy.

The observation is:

- Rare.
- Not materially disruptive to gameplay.
- Not conclusively explained.
- Explicitly accepted as nonblocking.

The implementation investigation established
that projectiles can legitimately survive after
their firing Spiker disappears.

However, this does not conclusively explain
every instance Neal observed.

Do not classify the remaining observation as
definitively resolved.

Do not investigate it during closeout.

Do not modify projectile spawning or ownership
to suppress the observation.

Neal may optionally investigate it in the future
using an approximately 30-minute unattended
invincible gameplay recording.

This is a deferred possibility, not a scheduled
task or closeout dependency.

5. CLOSEOUT OBJECTIVE

Formally close the accepted C# Spiker correction.

Authorized:

- Verify current Git state.
- Reconcile the implementation report and changes.
- Update durable development documentation.
- Record manual acceptance.
- Record the accepted known limitation.
- Preserve the implementation prompt and report.
- Create the closeout prompt and report.
- Perform low-cost Git validation.
- Selectively stage authorized changes.
- Commit and push.
- Verify local and remote synchronization.

Not authorized:

- Additional gameplay implementation.
- New tests or features.
- Refactoring.
- Projectile-origin investigation.
- New Spiker or Spike investigations.
- Timer implementation.
- C++ changes.

6. IMPLEMENTATION RECONCILIATION

The implementation report identifies:

src/Tempest.Game/Gameplay/Spiker.cs
src/Tempest.Game/TempestGame.cs

tests/Tempest.Game.Tests/SpikerProjectileReentryCorrectionTests.cs
tests/Tempest.Game.Tests/Level7SpikerFiringTests.cs
tests/Tempest.Game.Tests/SimulationTests.cs

Verify actual source and test changes.

Confirm that the accepted implementation:

- Enforces faster-than-Spiker projectile movement.
- Preserves already-faster projectile rates.
- Preserves projectile origin and ownership.
- Preserves legitimate projectile persistence.
- Performs fresh random lane selection on eligible
  lower-level Spiker reentry.
- Permits same-lane random selection.
- Preserves accepted higher-level lane behavior.
- Preserves Spike growth and destruction.
- Preserves existing firing cadence.
- Preserves unrelated gameplay systems.

Do not modify production code during closeout.

If authorized changes cannot be safely separated
from unrelated work, STOP and report the conflict.

7. WORKTREE PROTECTION

Inspect:

- Branch and HEAD.
- Staged changes.
- Unstaged changes.
- Untracked files.
- Upstream synchronization.

The implementation report identifies an unrelated
pre-existing modification:

tests/Tempest.Game.Tests/AttractModeTests.cs

Preserve it exactly.

Preserve all unrelated untracked material,
including existing AI logs, .cursor/, TEMP/local,
and test results.

Do not stage unrelated work.

Do not use:

git add -A
git add .
git reset --hard
git clean
git stash

Do not overwrite or delete existing files.

Use explicit file paths and selective hunks
where necessary.

8. DURABLE DOCUMENTATION

Update:

TEMPEST-DEVELOPMENT-NOTES.md
TEMPEST-BEHAVIOR-SPEC.md

Record:

- Confirmed projectile relative-speed defect.
- Accepted speed-resolution rule.
- One-host-unit lead as PROJECT TRANSLATION.
- Confirmed lower-level lane-reentry defect.
- Fresh random lane selection on eligible reentry.
- Same-lane outcomes remain permitted.
- Higher-level behavior preserved.
- Neal's manual acceptance.
- Historical automated validation.
- Rare unexplained projectile-origin observation.
- Neal's decision not to investigate it further now.
- Formal milestone closeout.

Distinguish:

- Source-derived findings.
- Automated validation.
- Manual observations.
- Project translation decisions.
- Accepted unresolved limitations.

Do not claim exact arcade timing equivalence.

Do not claim the rare projectile observation
has been fully explained or corrected.

Keep documentation concise and maintainable.

Do not rewrite historical reports.

9. HISTORICAL VALIDATION

The implementation report records:

- Pre-correction defects reproduced.
- Focused correction tests: 49/49 passed.
- Direct firing/reentry tests: 43/43 passed.
- Shared regression tests: 434/434 passed.
- Levels 30–38 comparisons: 51/51 passed.
- Fresh Debug solution build: passed.
- git diff --check: passed.

The complete solution test suite was not run.

An earlier broader probe encountered two unrelated
Level 4 Spike-exit floating-point test failures.

Those tests were excluded from the final shared
regression run.

Do not describe excluded tests as passed.

Do not rerun the complete solution suite solely
for closeout.

Do not investigate unrelated Level 4 failures.

Record historical results accurately.

10. CLOSEOUT VALIDATION

Perform only necessary low-cost checks:

- git diff --check.
- Documentation consistency.
- Staged-file inventory.
- Complete staged-diff review.
- Verification that unrelated changes remain unstaged.
- Verification that implementation code is unchanged.

Do not rebuild or launch the game.

Do not repeat automated test suites without a
concrete technical reason.

Do not inspect screenshots, images, or video frames.

Follow repository security and bounded-command
self-stop instructions.

Report any encountered failures accurately.

11. PROMPT AND REPORT PRESERVATION

Save this substantive closeout prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Spiker-Projectile-Reentry-Closeout.md

Save the closeout report under:

AI-Logs/Reports/2026-12-30-CSHARP-Spiker-Projectile-Reentry-Closeout.md

Preserve the standalone completion token in
the saved prompt.

Exclude automatically appended agent context.

Include the relevant implementation prompt and
report in the authorized closeout commit.

Do not modify historical reports.

The closeout report must include:

- Starting branch, HEAD, and worktree status.
- Accepted implementation summary.
- Neal's manual acceptance.
- Accepted unresolved projectile observation.
- Historical validation.
- Documentation updated.
- Exact staged and committed files.
- Commit hashes and messages.
- Push and synchronization results.
- Preserved unrelated work.
- Any tool failures.
- Final Git status.
- Final milestone disposition.

Keep the report concise.

12. SELECTIVE COMMIT AND PUSH

Neal explicitly authorizes formal closeout.

Stage only:

- Accepted Spiker implementation changes.
- Relevant focused regression tests.
- Appropriate durable documentation.
- Implementation prompt and report.
- Closeout prompt and report.

Review the complete staged diff.

Suggested implementation commit message:

Correct Spiker projectile speed and lane reentry

Commit only after confirming the staged changes
belong to the accepted correction.

Push to the established C# GitHub remote using
the existing branch workflow.

Do not assume the branch is main.

Do not force-push or rewrite history.

Verify local and remote tracking branches match.

If a separate closeout-report commit is needed,
keep it minimal.

Do not place a future commit's own hash inside
the report committed by that same commit.

Report actual hashes from Git output.

13. DEFERRED WORK

Do not begin:

- Rare projectile-origin investigation.
- Total Game Time timer.
- Total Level Time timer.
- C++ Spiker translation.
- C++ Flipper correction.
- Other gameplay milestones.

These remain separate future tasks.

14. COMPLETION CONDITIONS

Report PASS only when:

- Manual acceptance is documented.
- Accepted implementation remains unchanged.
- Known limitation is recorded accurately.
- Durable documentation is updated.
- Relevant prompts and reports are preserved.
- Only authorized changes are committed.
- Push succeeds.
- Local and remote branches are synchronized.
- Unrelated work remains preserved.
- Tempest-CPP remains untouched.
- No deferred milestone was started.

Otherwise report PARTIAL or BLOCKED with the
specific remaining issue and required handoff.

Do not begin another milestone.

TEMPEST-END-CSHARP-SPIKER-PROJECTILE-REENTRY-CLOSEOUT